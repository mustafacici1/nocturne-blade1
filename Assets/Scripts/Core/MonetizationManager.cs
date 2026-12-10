using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Purchasing;
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

namespace AkaneGame
{
    // Production-Ready App Store & Google Play Monetization Manager:
    // - Real Unity In-App Purchasing v5 (com.unity.purchasing 5.5.1) for all 4 Gold Packs + Apple/Google Restore Purchases!
    // - Native iOS App Tracking Transparency (ATT) prompt BEFORE AdMob initialization (Apple Guideline 5.1.2)
    // - iOS Keychain persistence for Ad-Free unlock across reinstalls (Apple Guideline 3.1.1 Restore Purchases)
    // - Fullscreen ad audio muting + iOS background pause (Apple Guideline 2.5.4 & AdMob policy)
    // - Anti-fatigue AdMob pacing (ZERO banners, ZERO ads on first 3 runs, max 1 interstitial / 4 deaths + 3-min cooldown!)
    public class MonetizationManager : MonoBehaviour
    {
        public static MonetizationManager Instance { get; private set; }

        public static readonly bool IapEnabled = true;

        // Official Nolva Games legal URLs (required in-app by Google Play User Data Policy & Apple Guideline 5.1.1)
        public const string PrivacyPolicyUrl = "https://nolvagames.com/privacy-nocturne-blade.html";
        public const string TermsOfUseUrl    = "https://nolvagames.com/terms.html";

        // LIVE Android & iOS AdMob Ad Unit IDs (bound to publisher pub-5403781710080824)
        public const string AndroidRewardedId     = "ca-app-pub-5403781710080824/4378251676";
        public const string IosRewardedId         = "ca-app-pub-5403781710080824/2044119419";
        public const string AndroidInterstitialId = "ca-app-pub-5403781710080824/2235691103";
        public const string IosInterstitialId     = "ca-app-pub-5403781710080824/5791792739";

        public const int RewardedShopGold = 75;
        private const int OnboardingProtectedRuns = 3;
        private const int RunsPerInterstitial = 4;
        private const float InterstitialCooldownSec = 180f;

        private float _lastInterstitialTime = -999f;
        private float _lastShopAdTime = -999f;
        private bool _fullscreenAdShowing;
        private bool _adsInitialized;

        // Unity IAP v5 state
        private StoreController _storeController;
        private bool _iapReady;
        private bool _iapConnecting;
        private Action<IapPackDef> _pendingPurchaseCallback;
        private Action<string> _pendingErrorCallback;
        private readonly HashSet<string> _grantedTransactionIds = new HashSet<string>();

#if GOOGLE_MOBILE_ADS
        private RewardedAd _rewardedAd;
        private InterstitialAd _interstitialAd;
#endif

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int Nocturne_GetAttStatus();
        [DllImport("__Internal")] private static extern int Nocturne_IsAttPending();
        [DllImport("__Internal")] private static extern void Nocturne_RequestAtt();
        [DllImport("__Internal")] private static extern int Nocturne_GetKeychainAdFree();
        [DllImport("__Internal")] private static extern void Nocturne_SetKeychainAdFree(int unlocked);
#endif

        public bool IsAdFree => AkaneSave.Data.AdFreeUnlocked;
        public bool IsIapReady => _iapReady;
        public bool CanWatchShopGoldAd => (Time.realtimeSinceStartup - _lastShopAdTime) >= 45f;

        public void Initialize()
        {
            Instance = this;
            SyncKeychainAdFreeOnBoot();
            InitializeIapAsync();
            StartCoroutine(InitializeAttAndAdsRoutine());
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            // Safety net: ensure audio is unpaused whenever returning to the game outside a fullscreen ad
            if (hasFocus && !_fullscreenAdShowing && AudioListener.pause)
                AudioListener.pause = false;
        }

        private void OnDestroy()
        {
            if (AudioListener.pause) AudioListener.pause = false;
            if (_storeController != null)
            {
                _storeController.OnProductsFetched -= HandleProductsFetched;
                _storeController.OnProductsFetchFailed -= HandleProductsFetchFailed;
                _storeController.OnPurchasePending -= HandlePurchasePending;
                _storeController.OnPurchaseConfirmed -= HandlePurchaseConfirmed;
                _storeController.OnPurchaseFailed -= HandlePurchaseFailed;
                _storeController.OnPurchasesFetched -= HandlePurchasesFetched;
                _storeController.OnStoreDisconnected -= HandleStoreDisconnected;
            }
        }

        private static void SyncKeychainAdFreeOnBoot()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try
            {
                if (AkaneSave.Data.AdFreeUnlocked)
                {
                    Nocturne_SetKeychainAdFree(1);
                }
                else if (Nocturne_GetKeychainAdFree() == 1)
                {
                    AkaneSave.Data.AdFreeUnlocked = true;
                    AkaneSave.Save();
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[NocturneBlade Keychain] Sync warning: {ex.Message}");
            }
#endif
        }

        private static void PersistKeychainAdFree()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { Nocturne_SetKeychainAdFree(1); }
            catch { }
#endif
        }

        private static bool CheckKeychainAdFree()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return Nocturne_GetKeychainAdFree() == 1; }
            catch { return false; }
#else
            return false;
#endif
        }

        private IEnumerator InitializeAttAndAdsRoutine()
        {
#if UNITY_IOS && !UNITY_EDITOR
            // Wait briefly for opening scene & UIApplicationStateActive so iOS 15-18 never drops the ATT prompt
            yield return new WaitForSecondsRealtime(0.70f);
            float focusWait = 0f;
            while (!Application.isFocused && focusWait < 5f)
            {
                focusWait += Time.unscaledDeltaTime;
                yield return null;
            }

            int status = 0;
            try { status = Nocturne_GetAttStatus(); }
            catch { status = 3; }

            if (status == 0) // ATTrackingManagerAuthorizationStatusNotDetermined
            {
                try { Nocturne_RequestAtt(); }
                catch { }

                float attTimeout = 0f;
                while (attTimeout < 60f)
                {
                    int pending = 0;
                    try { pending = Nocturne_IsAttPending(); }
                    catch { pending = 0; }
                    if (pending == 0) break;
                    attTimeout += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
#else
            yield return null;
#endif
            InitializeAdMobSdk();
        }

        private void InitializeAdMobSdk()
        {
            if (_adsInitialized) return;
            _adsInitialized = true;

#if GOOGLE_MOBILE_ADS
            MobileAds.SetiOSAppPauseOnBackground(true);
            MobileAds.Initialize(_ =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    LoadRewardedAd();
                    LoadInterstitialAd();
                });
            });
#endif
        }

        // =========================================================================
        // UNITY IN-APP PURCHASING v5 (GOOGLE PLAY BILLING + APPLE STOREKIT)
        // =========================================================================
        private async void InitializeIapAsync()
        {
            if (_iapConnecting || _iapReady) return;
            _iapConnecting = true;

            try
            {
                _storeController = UnityIAPServices.StoreController();
                _storeController.OnProductsFetched += HandleProductsFetched;
                _storeController.OnProductsFetchFailed += HandleProductsFetchFailed;
                _storeController.OnPurchasePending += HandlePurchasePending;
                _storeController.OnPurchaseConfirmed += HandlePurchaseConfirmed;
                _storeController.OnPurchaseFailed += HandlePurchaseFailed;
                _storeController.OnPurchasesFetched += HandlePurchasesFetched;
                _storeController.OnStoreDisconnected += HandleStoreDisconnected;

                await _storeController.Connect();

                var definitions = new List<ProductDefinition>(AkaneConfig.GoldPacks.Length);
                for (int i = 0; i < AkaneConfig.GoldPacks.Length; i++)
                {
                    string pid = AkaneConfig.GoldPacks[i].ProductId;
                    definitions.Add(new ProductDefinition(pid, pid, ProductType.Consumable));
                }

                _storeController.FetchProducts(definitions);
                _storeController.FetchPurchases();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[NocturneBlade IAP] Init warning: {ex.Message}");
            }
            finally
            {
                _iapConnecting = false;
            }
        }

        private void HandleProductsFetched(List<Product> products)
        {
            _iapReady = products != null && products.Count > 0;
            Debug.Log($"[NocturneBlade IAP] Connected! Loaded {products?.Count ?? 0} store products.");
        }

        private void HandleProductsFetchFailed(ProductFetchFailed failure)
        {
            _iapReady = false;
            Debug.LogWarning($"[NocturneBlade IAP] Product fetch failed: {failure?.FailureReason}");
        }

        private void HandleStoreDisconnected(StoreConnectionFailureDescription desc)
        {
            _iapReady = false;
            Debug.LogWarning($"[NocturneBlade IAP] Store disconnected: {desc?.Message}");
        }

        private void HandlePurchasesFetched(Orders orders)
        {
            if (orders == null) return;

            // Process any unfinished pending purchases (e.g. crash/disconnect right after payment!)
            if (orders.PendingOrders != null)
            {
                for (int i = 0; i < orders.PendingOrders.Count; i++)
                    HandlePurchasePending(orders.PendingOrders[i]);
            }

            // If store or iOS Keychain reports a previous purchase on this account/device, ensure AdFreeUnlocked stays active
            bool storeHasConfirmed = orders.ConfirmedOrders != null && orders.ConfirmedOrders.Count > 0;
            if ((storeHasConfirmed || CheckKeychainAdFree()) && !AkaneSave.Data.AdFreeUnlocked)
            {
                AkaneSave.Data.AdFreeUnlocked = true;
                PersistKeychainAdFree();
                AkaneSave.Save();
            }
        }

        private void HandlePurchasePending(PendingOrder order)
        {
            if (order == null) return;

            string txId = order.Info?.TransactionID;
            if (!string.IsNullOrEmpty(txId) && !_grantedTransactionIds.Add(txId))
            {
                // Already granted this exact transaction; just confirm with store
                _storeController?.ConfirmPurchase(order);
                return;
            }

            bool grantedAny = false;
            var infos = order.Info?.PurchasedProductInfo;
            if (infos != null)
            {
                for (int i = 0; i < infos.Count; i++)
                {
                    if (TryFindPack(infos[i].productId, out IapPackDef pack))
                    {
                        GrantPack(pack);
                        grantedAny = true;
                    }
                }
            }

            // Fallback lookup via CartOrdered if PurchasedProductInfo was empty
            if (!grantedAny && order.CartOrdered != null)
            {
                var items = order.CartOrdered.Items();
                if (items != null)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        string pid = items[i]?.Product?.definition?.id;
                        if (TryFindPack(pid, out IapPackDef pack))
                        {
                            GrantPack(pack);
                            grantedAny = true;
                        }
                    }
                }
            }

            // CRITICAL: Always confirm/acknowledge with Google Play & Apple App Store so payment isn't auto-refunded!
            _storeController?.ConfirmPurchase(order);
        }

        private void HandlePurchaseConfirmed(Order order)
        {
            Debug.Log("[NocturneBlade IAP] Purchase confirmed by store.");
        }

        private void HandlePurchaseFailed(FailedOrder order)
        {
            string reason = order != null ? $"{order.FailureReason}: {order.Details}" : "Unknown";
            Debug.LogWarning($"[NocturneBlade IAP] Purchase failed/cancelled: {reason}");
            var errCb = _pendingErrorCallback;
            _pendingPurchaseCallback = null;
            _pendingErrorCallback = null;
            errCb?.Invoke(reason);
        }

        private bool TryFindPack(string productId, out IapPackDef pack)
        {
            if (!string.IsNullOrEmpty(productId))
            {
                for (int i = 0; i < AkaneConfig.GoldPacks.Length; i++)
                {
                    if (string.Equals(AkaneConfig.GoldPacks[i].ProductId, productId, StringComparison.OrdinalIgnoreCase))
                    {
                        pack = AkaneConfig.GoldPacks[i];
                        return true;
                    }
                }
            }
            pack = default;
            return false;
        }

        private void GrantPack(IapPackDef pack)
        {
            AkaneSave.AddGold(pack.GoldAmount);
            if (pack.RemovesAds)
            {
                AkaneSave.Data.AdFreeUnlocked = true;
                PersistKeychainAdFree();
                AkaneSave.Save();
            }
            AkaneAudio.Instance?.PlayUpgradeBuy();

            var cb = _pendingPurchaseCallback;
            _pendingPurchaseCallback = null;
            _pendingErrorCallback = null;
            cb?.Invoke(pack);
        }

        public string GetLocalizedPrice(IapPackDef pack, string fallbackLabel)
        {
            if (_iapReady && _storeController != null)
            {
                Product p = _storeController.GetProductById(pack.ProductId);
                if (p != null && p.metadata != null && !string.IsNullOrEmpty(p.metadata.localizedPriceString))
                    return p.metadata.localizedPriceString;
            }
            return fallbackLabel;
        }

        public void PurchaseGoldPack(IapPackDef pack, Action<IapPackDef> onSuccess, Action<string> onError = null)
        {
            if (_iapReady && _storeController != null)
            {
                Product p = _storeController.GetProductById(pack.ProductId);
                if (p != null && p.availableToPurchase)
                {
                    _pendingPurchaseCallback = onSuccess;
                    _pendingErrorCallback = onError;
                    _storeController.PurchaseProduct(p);
                    return;
                }
            }

            // Editor test simulation only (on real Android/iOS builds, never grant free gold if store isn't ready!)
            if (Application.isEditor)
            {
                _pendingPurchaseCallback = onSuccess;
                GrantPack(pack);
            }
            else
            {
                InitializeIapAsync();
                onError?.Invoke(Loc.Get("iap_connecting"));
            }
        }

        // Apple App Store Guideline 3.1.1 Mandatory Restore Purchases Handler (Store + iOS Keychain)
        public void RestorePurchases(Action<bool, string> onComplete)
        {
            if (_storeController == null)
            {
                InitializeIapAsync();
                if (CheckKeychainAdFree())
                {
                    AkaneSave.Data.AdFreeUnlocked = true;
                    AkaneSave.Save();
                    onComplete?.Invoke(true, Loc.Get("iap_restore_ok"));
                    return;
                }
                onComplete?.Invoke(false, Loc.Get("iap_connecting"));
                return;
            }

            _storeController.RestoreTransactions((success, error) =>
            {
                if (CheckKeychainAdFree() && !AkaneSave.Data.AdFreeUnlocked)
                {
                    AkaneSave.Data.AdFreeUnlocked = true;
                    AkaneSave.Save();
                }

                if (success)
                    _storeController.FetchPurchases();

                if (!success)
                {
                    string failMsg = string.IsNullOrEmpty(error) ? Loc.Get("iap_restore_fail") : error;
                    onComplete?.Invoke(false, failMsg);
                    return;
                }

                string msg = AkaneSave.Data.AdFreeUnlocked
                    ? Loc.Get("iap_restore_ok")
                    : Loc.Get("iap_restore_none");
                onComplete?.Invoke(AkaneSave.Data.AdFreeUnlocked, msg);
            });
        }

        public static void OpenPrivacyPolicy() => Application.OpenURL(PrivacyPolicyUrl);
        public static void OpenTermsOfUse() => Application.OpenURL(TermsOfUseUrl);

        // =========================================================================
        // ADMOB ADS (ANTI-FATIGUE PACING + VOLUNTARY REWARDED ADS)
        // =========================================================================
#if GOOGLE_MOBILE_ADS
        private void LoadRewardedAd()
        {
            if (_rewardedAd != null)
            {
                _rewardedAd.Destroy();
                _rewardedAd = null;
            }
            string unitId = Application.platform == RuntimePlatform.IPhonePlayer ? IosRewardedId : AndroidRewardedId;
            RewardedAd.Load(unitId, new AdRequest(), (ad, err) =>
            {
                if (err != null || ad == null) return;
                _rewardedAd = ad;
            });
        }

        private void LoadInterstitialAd()
        {
            if (_interstitialAd != null)
            {
                _interstitialAd.Destroy();
                _interstitialAd = null;
            }
            string unitId = Application.platform == RuntimePlatform.IPhonePlayer ? IosInterstitialId : AndroidInterstitialId;
            InterstitialAd.Load(unitId, new AdRequest(), (ad, err) =>
            {
                if (err != null || ad == null) return;
                _interstitialAd = ad;
            });
        }
#endif

        public bool ShouldShowSoftInterstitial()
        {
            if (IsAdFree) return false;
            var d = AkaneSave.Data;
            if (d.TotalRuns <= OnboardingProtectedRuns) return false;
            if (d.RunsSinceInterstitial < RunsPerInterstitial) return false;
            if ((Time.realtimeSinceStartup - _lastInterstitialTime) < InterstitialCooldownSec) return false;
            return true;
        }

        public void TryShowSoftInterstitial(Action onFinished)
        {
            if (!ShouldShowSoftInterstitial())
            {
                onFinished?.Invoke();
                return;
            }

            AkaneSave.Data.RunsSinceInterstitial = 0;
            AkaneSave.Save();
            _lastInterstitialTime = Time.realtimeSinceStartup;

#if GOOGLE_MOBILE_ADS
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                var ad = _interstitialAd;
                _interstitialAd = null;
                bool completed = false;
                _fullscreenAdShowing = true;
                AudioListener.pause = true;

                void FinishOnce()
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (completed) return;
                        completed = true;
                        _fullscreenAdShowing = false;
                        AudioListener.pause = false;
                        ad.Destroy();
                        LoadInterstitialAd();
                        onFinished?.Invoke();
                    });
                }
                ad.OnAdFullScreenContentClosed += FinishOnce;
                ad.OnAdFullScreenContentFailed += _ => FinishOnce();
                ad.Show();
                return;
            }
            LoadInterstitialAd();
#endif
            if (Application.isEditor && AkaneMenus.Instance != null)
                AkaneMenus.Instance.ShowAdPreviewOverlay(Loc.Get("pack_noads"), 3.0f, true, onFinished, onFinished);
            else
                onFinished?.Invoke();
        }

        public void ShowRewardedAd(string title, Action onRewarded, Action onCancelled = null, Action<string> onNotReady = null)
        {
#if GOOGLE_MOBILE_ADS
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                var ad = _rewardedAd;
                _rewardedAd = null;
                bool earned = false;
                bool completed = false;
                _fullscreenAdShowing = true;
                AudioListener.pause = true;

                void FinishOnce()
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (completed) return;
                        completed = true;
                        _fullscreenAdShowing = false;
                        AudioListener.pause = false;
                        ad.Destroy();
                        LoadRewardedAd();
                        if (earned) onRewarded?.Invoke();
                        else onCancelled?.Invoke();
                    });
                }
                ad.OnAdFullScreenContentClosed += FinishOnce;
                ad.OnAdFullScreenContentFailed += _ => FinishOnce();
                ad.Show(_ => { earned = true; });
                return;
            }
            LoadRewardedAd();
#endif
            if (Application.isEditor && AkaneMenus.Instance != null)
            {
                AkaneMenus.Instance.ShowAdPreviewOverlay(title, 4.5f, false, onRewarded, onCancelled);
            }
            else
            {
                onNotReady?.Invoke(Loc.Get("ad_not_ready"));
                onCancelled?.Invoke();
            }
        }

        public void WatchShopGoldAd(Action onRewarded, Action<string> onNotReady = null)
        {
            if (!CanWatchShopGoldAd) return;
            ShowRewardedAd(Loc.Format("shop_ad_t", RewardedShopGold), () =>
            {
                _lastShopAdTime = Time.realtimeSinceStartup;
                AkaneSave.AddGold(RewardedShopGold);
                AkaneAudio.Instance?.PlayGoldPickup();
                onRewarded?.Invoke();
            }, null, onNotReady);
        }
    }
}
