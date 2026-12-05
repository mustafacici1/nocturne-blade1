using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

namespace NocturneBlade
{
    // Production-Ready App Store & Google Play Monetization Manager:
    // - Real Unity In-App Purchasing v5 (com.unity.purchasing 5.5.1) for all 4 Gold Packs + Apple/Google Restore Purchases!
    // - Anti-fatigue AdMob pacing (ZERO banners, ZERO ads on first 3 runs, max 1 interstitial / 4 deaths + 3-min cooldown!)
    // - Voluntary Rewarded Ads (Free Revive + +75 Gold in Shop)
    // - ANY Gold Pack purchase permanently unlocks Ad-Free (AdFreeUnlocked = true)!
    //
    // HOW TO ACTIVATE REAL ADMOB ADS (WITH YOUR FRIEND'S ADMOB ACCOUNT):
    // 1) Import official Google Mobile Ads Unity Plugin (.unitypackage) from github.com/googleads/googleads-mobile-unity
    // 2) Assets -> Google Mobile Ads -> Settings -> Paste your friend's AdMob App ID (Android & iOS)
    // 3) Replace the 4 Google TEST Ad Unit IDs below with your friend's LIVE Ad Unit IDs from admob.google.com
    // 4) Add GOOGLE_MOBILE_ADS to Project Settings -> Player -> Scripting Define Symbols
    public class MonetizationManager : MonoBehaviour
    {
        public static MonetizationManager Instance { get; private set; }

        // Real Unity IAP v5 is installed and wired!
        public static readonly bool IapEnabled = true;

        // LIVE Android & iOS AdMob Ad Unit IDs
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

        public bool IsAdFree => NocturneSave.Data.AdFreeUnlocked;
        public bool IsIapReady => _iapReady;
        public bool CanWatchShopGoldAd => (Time.realtimeSinceStartup - _lastShopAdTime) >= 45f;

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void Nocturne_RequestATT();
#endif

        public void Initialize()
        {
            Instance = this;
            InitializeIapAsync();

#if UNITY_IOS && !UNITY_EDITOR
            StartCoroutine(RequestAttThenInitAds());
#else
            InitializeMobileAds();
#endif
        }

        private IEnumerator RequestAttThenInitAds()
        {
            // iOS 15+ requires the app to be fully active before ATTrackingManager displays the prompt.
            yield return new WaitForSecondsRealtime(1.0f);
#if UNITY_IOS && !UNITY_EDITOR
            try { Nocturne_RequestATT(); } catch (Exception ex) { Debug.LogWarning($"[NocturneBlade ATT] {ex.Message}"); }
#endif
            yield return new WaitForSecondsRealtime(0.5f);
            InitializeMobileAds();
        }

        private void InitializeMobileAds()
        {
#if GOOGLE_MOBILE_ADS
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

        private void OnDestroy()
        {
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

                var definitions = new List<ProductDefinition>(NocturneConfig.GoldPacks.Length);
                for (int i = 0; i < NocturneConfig.GoldPacks.Length; i++)
                {
                    string pid = NocturneConfig.GoldPacks[i].ProductId;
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

            // If store reports any previously confirmed purchase on this account, ensure AdFreeUnlocked stays active
            if (orders.ConfirmedOrders != null && orders.ConfirmedOrders.Count > 0 && !NocturneSave.Data.AdFreeUnlocked)
            {
                NocturneSave.Data.AdFreeUnlocked = true;
                NocturneSave.Save();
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
                for (int i = 0; i < NocturneConfig.GoldPacks.Length; i++)
                {
                    if (string.Equals(NocturneConfig.GoldPacks[i].ProductId, productId, StringComparison.OrdinalIgnoreCase))
                    {
                        pack = NocturneConfig.GoldPacks[i];
                        return true;
                    }
                }
            }
            pack = default;
            return false;
        }

        private void GrantPack(IapPackDef pack)
        {
            NocturneSave.AddGold(pack.GoldAmount);
            if (pack.RemovesAds)
            {
                NocturneSave.Data.AdFreeUnlocked = true;
                NocturneSave.Save();
            }
            NocturneAudio.Instance?.PlayUpgradeBuy();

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

        // Apple App Store Guideline 3.1.1 Mandatory Restore Purchases Handler (also works on Google Play!)
        public void RestorePurchases(Action<bool, string> onComplete)
        {
            if (_storeController == null)
            {
                InitializeIapAsync();
                onComplete?.Invoke(false, Loc.Get("iap_connecting"));
                return;
            }

            _storeController.RestoreTransactions((success, error) =>
            {
                if (success)
                    _storeController.FetchPurchases();

                string msg = success
                    ? Loc.Get("iap_restore_ok")
                    : (string.IsNullOrEmpty(error) ? Loc.Get("iap_restore_fail") : error);
                onComplete?.Invoke(success, msg);
            });
        }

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
            var d = NocturneSave.Data;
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

            NocturneSave.Data.RunsSinceInterstitial = 0;
            NocturneSave.Save();
            _lastInterstitialTime = Time.realtimeSinceStartup;

#if GOOGLE_MOBILE_ADS
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                var ad = _interstitialAd;
                _interstitialAd = null;
                bool completed = false;
                void FinishOnce()
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (completed) return;
                        completed = true;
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
            if (Application.isEditor && NocturneMenus.Instance != null)
                NocturneMenus.Instance.ShowAdPreviewOverlay(Loc.Get("pack_noads"), 3.0f, true, onFinished, onFinished);
            else
                onFinished?.Invoke();
        }

        public void ShowRewardedAd(string title, Action onRewarded, Action onCancelled = null)
        {
#if GOOGLE_MOBILE_ADS
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                var ad = _rewardedAd;
                _rewardedAd = null;
                bool earned = false;
                bool completed = false;
                void FinishOnce()
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (completed) return;
                        completed = true;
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
            if (Application.isEditor && NocturneMenus.Instance != null)
                NocturneMenus.Instance.ShowAdPreviewOverlay(title, 4.5f, false, onRewarded, onCancelled);
            else
                onCancelled?.Invoke();
        }

        public void WatchShopGoldAd(Action onRewarded)
        {
            if (!CanWatchShopGoldAd) return;
            ShowRewardedAd(Loc.Format("shop_ad_t", RewardedShopGold), () =>
            {
                _lastShopAdTime = Time.realtimeSinceStartup;
                NocturneSave.AddGold(RewardedShopGold);
                NocturneAudio.Instance?.PlayGoldPickup();
                onRewarded?.Invoke();
            });
        }
    }
}
