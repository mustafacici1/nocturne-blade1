using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace NocturneBlade
{
    // Full 4-Language (EN / TR / DE / ZH) Paris 2121 Menu Suite:
    // Live In-Game Cinematic Loading Screen + Main Menu with 1-Click Language & Mobile Switchers
    // + 27-Item Lv.1-5 Rotating Showcase + Gold Store (IAP) + Gold & Rewarded-Ad Revive!
    public class NocturneMenus : MonoBehaviour
    {
        public static NocturneMenus Instance { get; private set; }
        public bool IsLoadingTransition => _isLoadingTransition;

        private RectTransform _canvasRoot;
        private GameObject _loadingRoot;
        private CanvasGroup _loadingCg;
        private Image _loadingBarFill;
        private Text _loadingBrandTxt;
        private Text _loadingSkipTxt;
        private Text _loadingTitleTxt;
        private Text _loadingTipTxt;
        private bool _isLoadingTransition;
        private Coroutine _loadingCo;

        // Main Menu live localized refs
        private GameObject _menuRoot;
        private Text _menuLocTxt;
        private Text _menuTitleTxt;
        private Text _menuPlayTxt;
        private Text _menuGearTxt;
        private Text _menuShopTxt;
        private Text _menuHowTxt;
        private Text _menuSetTxt;
        private Text _menuStatsTxt;
        private Text _menuGoldTxt;
        private Text _menuLangTxt;

        // Pause localized refs
        private GameObject _pauseRoot;
        private Text _pauseHdrTxt;
        private Text _pauseResTxt;
        private Text _pauseHtpTxt;
        private Text _pauseSetTxt;
        private Text _pauseRetTxt;
        private Text _pauseMenuTxt;

        // Death localized refs
        private GameObject _deathRoot;
        private Text _deathHdrTxt;
        private Text _deathKillsTxt;
        private Text _deathDetailsTxt;
        private Button _reviveGoldBtn;
        private Text _reviveGoldTxt;
        private Button _reviveAdBtn;
        private Text _reviveAdTxt;
        private Text _deathRetryTxt;
        private Text _deathGearTxt;
        private Text _deathShopTxt;
        private Text _deathMenuTxt;

        // Scrollable Modal
        private GameObject _modalRoot;
        private Transform _modalCardTf;
        private Text _modalTitle;
        private Text _modalSub;
        private Text _modalCloseTxt;
        private ScrollRect _modalScroll;
        private RectTransform _modalContent;

        // 27-Item Rotating Pedestal Showcase
        private GameObject _showcaseRoot;
        private Transform _showcaseCardTf;
        private RectTransform _pedestalArtRt;
        private RectTransform _pedestalRingRt;
        private Image _pedestalArtImg;
        private Image _pedestalRingImg;
        private Text _showcaseHdrTxt;
        private Text _showcasePlusGoldTxt;
        private Text _showcaseCloseTxt;
        private Text _showcaseTitle;
        private Text _showcaseTag;
        private Text _showcaseStatus;
        private readonly Text[] _statLabels = new Text[3];
        private readonly Image[] _statFills = new Image[3];
        private Button _showcaseEquipBtn;
        private Text _showcaseEquipTxt;
        private Button _showcaseUpgradeBtn;
        private Text _showcaseUpgradeTxt;
        private Text _showcaseGoldTxt;
        private readonly Image[] _catTabBgs = new Image[3];
        private readonly Text[] _catTabTxts = new Text[3];
        private readonly Image[] _gridIcons = new Image[9];
        private readonly Image[] _gridBorders = new Image[9];
        private readonly Text[] _gridNames = new Text[9];
        private readonly Text[] _gridBadges = new Text[9];
        private int _selCat;
        private int _selIdx;

        // Ad Preview Overlay
        private GameObject _adRoot;
        private Text _adTitleTxt;
        private Text _adTimerTxt;
        private Image _adBarFill;
        private Button _adCloseBtn;
        private Text _adCloseTxt;
        private Coroutine _adCo;

        public void Initialize(RectTransform rootCanvas)
        {
            Instance = this;
            _canvasRoot = rootCanvas;

            BuildMainMenu();
            BuildPauseOverlay();
            BuildDeathOverlay();
            BuildScrollableModal();
            BuildVisualUpgradeShowcase();
            BuildAdPreviewOverlay();
            BuildLoadingSplash();

            NocturneEvents.OnStateChanged += OnState;
            NocturneEvents.OnGoldChanged += OnGoldChanged;
            NocturneEvents.OnLanguageChanged += RefreshAllLocalizedText;
            RefreshAllLocalizedText();
            StartCoroutine(PlayLoadingSplash());
        }

        private void OnDestroy()
        {
            NocturneEvents.OnStateChanged -= OnState;
            NocturneEvents.OnGoldChanged -= OnGoldChanged;
            NocturneEvents.OnLanguageChanged -= RefreshAllLocalizedText;
        }

        private void OnGoldChanged(int total, int run)
        {
            if (_menuGoldTxt != null) NocturneUiKit.SetSmartText(_menuGoldTxt, $"{total} {Loc.Get("gold_unit")}", true);
            if (_showcaseRoot != null && _showcaseRoot.activeSelf) RefreshShowcase();
        }

        public void RefreshAllLocalizedText()
        {
            // Loading bar header
            if (_loadingBrandTxt != null) NocturneUiKit.SetSmartText(_loadingBrandTxt, Loc.Get("brand_line"), true);
            if (_loadingSkipTxt != null) NocturneUiKit.SetSmartText(_loadingSkipTxt, Loc.Get("tap_skip"), true);

            // Main Menu (no hardcoded leading spaces — CyberButton uses leftTextPad!)
            if (_menuLocTxt != null) NocturneUiKit.SetSmartText(_menuLocTxt, Loc.Get("city"), true);
            if (_menuTitleTxt != null) NocturneUiKit.SetSmartText(_menuTitleTxt, Loc.Get("title"), true);
            if (_menuPlayTxt != null) NocturneUiKit.SetSmartText(_menuPlayTxt, Loc.Get("play"), true);
            if (_menuGearTxt != null) NocturneUiKit.SetSmartText(_menuGearTxt, Loc.Get("arsenal"), true);
            if (_menuShopTxt != null) NocturneUiKit.SetSmartText(_menuShopTxt, Loc.Get("gold_shop"), true);
            if (_menuHowTxt != null) NocturneUiKit.SetSmartText(_menuHowTxt, Loc.Get("controls"), true);
            if (_menuSetTxt != null) NocturneUiKit.SetSmartText(_menuSetTxt, Loc.Get("settings"), true);
            if (_menuLangTxt != null) NocturneUiKit.SetSmartText(_menuLangTxt, Loc.Get("lang_btn"), true);
            RefreshMenuStats();

            // Pause
            if (_pauseHdrTxt != null) NocturneUiKit.SetSmartText(_pauseHdrTxt, Loc.Get("paused"), true);
            if (_pauseResTxt != null) NocturneUiKit.SetSmartText(_pauseResTxt, Loc.Get("resume"), true);
            if (_pauseHtpTxt != null) NocturneUiKit.SetSmartText(_pauseHtpTxt, Loc.Get("controls"), true);
            if (_pauseSetTxt != null) NocturneUiKit.SetSmartText(_pauseSetTxt, Loc.Get("settings"), true);
            if (_pauseRetTxt != null) NocturneUiKit.SetSmartText(_pauseRetTxt, Loc.Get("restart"), true);
            if (_pauseMenuTxt != null) NocturneUiKit.SetSmartText(_pauseMenuTxt, Loc.Get("main_menu"), true);

            // Death
            if (_deathHdrTxt != null) NocturneUiKit.SetSmartText(_deathHdrTxt, Loc.Get("fallen"), true);
            if (_deathRetryTxt != null) NocturneUiKit.SetSmartText(_deathRetryTxt, Loc.Get("retry_space"), true);
            if (_deathGearTxt != null) NocturneUiKit.SetSmartText(_deathGearTxt, Loc.Get("arsenal"), true);
            if (_deathShopTxt != null) NocturneUiKit.SetSmartText(_deathShopTxt, Loc.Get("gold_shop"), true);
            if (_deathMenuTxt != null) NocturneUiKit.SetSmartText(_deathMenuTxt, Loc.Get("main_menu"), true);
            RefreshDeathButtons();

            // Showcase & Modal
            if (_modalCloseTxt != null) NocturneUiKit.SetSmartText(_modalCloseTxt, Loc.Get("close"), true);
            if (_showcaseHdrTxt != null) NocturneUiKit.SetSmartText(_showcaseHdrTxt, Loc.Get("ars_hdr"), true);
            if (_showcasePlusGoldTxt != null) NocturneUiKit.SetSmartText(_showcasePlusGoldTxt, Loc.Get("plus_gold"), true);
            if (_showcaseCloseTxt != null) NocturneUiKit.SetSmartText(_showcaseCloseTxt, Loc.Get("close"), true);
            for (int c = 0; c < 3; c++)
                if (_catTabTxts[c] != null) NocturneUiKit.SetSmartText(_catTabTxts[c], Loc.Get($"tab_{c}"), true);
            for (int s = 0; s < 3; s++)
                if (_statLabels[s] != null) NocturneUiKit.SetSmartText(_statLabels[s], Loc.Get($"stat_{s}"), true);

            if (_showcaseRoot != null && _showcaseRoot.activeSelf) RefreshShowcase();
        }

        private GameObject DimOverlay(string name)
        {
            var rt = NocturneUiKit.Rect(name, _canvasRoot);
            NocturneUiKit.Stretch(rt);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.02f, 0.015f, 0.03f, 0.88f);
            img.raycastTarget = true;
            rt.gameObject.SetActive(false);
            return rt.gameObject;
        }

        private static Image AddBadgeIcon(Transform parent, Sprite sprite, Color col, Vector2 minA, Vector2 maxA)
        {
            var rt = NocturneUiKit.Rect("Ico", parent);
            rt.anchorMin = minA; rt.anchorMax = maxA;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = col;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        // =========================================================================
        // LIVE IN-GAME CINEMATIC LOADING SCREEN (RAINY PARIS 2121!)
        // =========================================================================
        private void BuildLoadingSplash()
        {
            var rt = NocturneUiKit.Rect("LoadingSplash", _canvasRoot);
            NocturneUiKit.Stretch(rt);
            _loadingRoot = rt.gameObject;
            _loadingCg = _loadingRoot.AddComponent<CanvasGroup>();
            _loadingCg.blocksRaycasts = true;

            var atmos = rt.gameObject.AddComponent<Image>();
            atmos.color = new Color(0.03f, 0.02f, 0.015f, 0.24f);
            atmos.raycastTarget = true;

            var topBar = NocturneUiKit.Rect("TopLetterbox", rt).gameObject.AddComponent<Image>();
            topBar.rectTransform.anchorMin = new Vector2(0f, 0.85f); topBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topBar.rectTransform.offsetMin = Vector2.zero; topBar.rectTransform.offsetMax = Vector2.zero;
            topBar.color = new Color(0.02f, 0.016f, 0.018f, 0.96f);
            topBar.raycastTarget = false;

            var topLine = NocturneUiKit.Rect("TopTrim", topBar.transform).gameObject.AddComponent<Image>();
            topLine.rectTransform.anchorMin = new Vector2(0f, 0f); topLine.rectTransform.anchorMax = new Vector2(1f, 0.025f);
            topLine.rectTransform.offsetMin = Vector2.zero; topLine.rectTransform.offsetMax = Vector2.zero;
            topLine.color = new Color(0.88f, 0.54f, 0.14f, 0.72f);
            topLine.raycastTarget = false;

            _loadingBrandTxt = NocturneUiKit.Text("LBrand", topBar.transform, Loc.Get("brand_line"), 26, new Color(0.95f, 0.72f, 0.28f, 1f), TextAnchor.MiddleLeft, true);
            _loadingBrandTxt.rectTransform.anchorMin = new Vector2(0.05f, 0.15f); _loadingBrandTxt.rectTransform.anchorMax = new Vector2(0.70f, 0.85f);
            _loadingBrandTxt.rectTransform.offsetMin = Vector2.zero; _loadingBrandTxt.rectTransform.offsetMax = Vector2.zero;

            _loadingSkipTxt = NocturneUiKit.Text("LSkip", topBar.transform, Loc.Get("tap_skip"), 18, new Color(0.78f, 0.66f, 0.48f, 0.85f), TextAnchor.MiddleRight, true);
            _loadingSkipTxt.rectTransform.anchorMin = new Vector2(0.68f, 0.15f); _loadingSkipTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.85f);
            _loadingSkipTxt.rectTransform.offsetMin = Vector2.zero; _loadingSkipTxt.rectTransform.offsetMax = Vector2.zero;

            var bottomScrim = NocturneUiKit.Rect("BScrim", rt).gameObject.AddComponent<Image>();
            bottomScrim.rectTransform.anchorMin = new Vector2(0f, 0f); bottomScrim.rectTransform.anchorMax = new Vector2(1f, 0.25f);
            bottomScrim.rectTransform.offsetMin = Vector2.zero; bottomScrim.rectTransform.offsetMax = Vector2.zero;
            bottomScrim.color = new Color(0.02f, 0.016f, 0.018f, 0.96f);
            bottomScrim.raycastTarget = false;

            var botLine = NocturneUiKit.Rect("BotTrim", bottomScrim.transform).gameObject.AddComponent<Image>();
            botLine.rectTransform.anchorMin = new Vector2(0f, 0.985f); botLine.rectTransform.anchorMax = new Vector2(1f, 1f);
            botLine.rectTransform.offsetMin = Vector2.zero; botLine.rectTransform.offsetMax = Vector2.zero;
            botLine.color = new Color(0.88f, 0.54f, 0.14f, 0.72f);
            botLine.raycastTarget = false;

            _loadingTitleTxt = NocturneUiKit.Text("LT", bottomScrim.transform, Loc.Get("load_boot"), 30, Color.white, TextAnchor.MiddleCenter, true);
            _loadingTitleTxt.resizeTextForBestFit = true; _loadingTitleTxt.resizeTextMinSize = 18; _loadingTitleTxt.resizeTextMaxSize = 30;
            NocturneUiKit.AddShadow(_loadingTitleTxt, NocturneConfig.CyberPurple, 2f, -2f);
            _loadingTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.56f); _loadingTitleTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.92f);
            _loadingTitleTxt.rectTransform.offsetMin = Vector2.zero; _loadingTitleTxt.rectTransform.offsetMax = Vector2.zero;

            var barBg = NocturneUiKit.SlantedBar("LBarBg", bottomScrim.transform, new Color(0.06f, 0.04f, 0.10f, 0.95f), NocturneConfig.AcidGreen);
            barBg.rectTransform.anchorMin = new Vector2(0.18f, 0.34f); barBg.rectTransform.anchorMax = new Vector2(0.82f, 0.52f);
            barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

            var fRt = NocturneUiKit.Rect("LF", barBg.transform);
            NocturneUiKit.Stretch(fRt, 3f);
            _loadingBarFill = fRt.gameObject.AddComponent<Image>();
            _loadingBarFill.sprite = CyberArt.SlantFill;
            _loadingBarFill.type = Image.Type.Filled; _loadingBarFill.fillMethod = Image.FillMethod.Horizontal;
            _loadingBarFill.color = NocturneConfig.CyberPurple;
            _loadingBarFill.fillAmount = 0f;
            _loadingBarFill.raycastTarget = false;

            _loadingTipTxt = NocturneUiKit.Text("LTip", bottomScrim.transform, Loc.RandomLoadingTip(), 18, new Color(0.86f, 0.94f, 0.88f, 1f), TextAnchor.MiddleCenter, false);
            _loadingTipTxt.resizeTextForBestFit = true; _loadingTipTxt.resizeTextMinSize = 12; _loadingTipTxt.resizeTextMaxSize = 18;
            _loadingTipTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.06f); _loadingTipTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.30f);
            _loadingTipTxt.rectTransform.offsetMin = Vector2.zero; _loadingTipTxt.rectTransform.offsetMax = Vector2.zero;
        }

        private IEnumerator PlayLoadingSplash()
        {
            if (_loadingRoot == null) yield break;
            _isLoadingTransition = true;
            NocturneCamera.Instance?.SetCinematicLoadingView(true);
            _loadingRoot.transform.SetAsLastSibling();
            _loadingRoot.SetActive(true);
            _loadingCg.alpha = 1f;
            NocturneUiKit.SetSmartText(_loadingTitleTxt, Loc.Get("load_boot"), true);
            NocturneUiKit.SetSmartText(_loadingTipTxt, Loc.RandomLoadingTip(), false);

            // Live mini in-game opening animation: hero performs a neon katana flourish on the rainy Paris street!
            NocturnePlayer.Instance?.PlayOpeningFlourish();

            float t = 0f;
            while (t < 2.25f)
            {
                t += Time.unscaledDeltaTime;
                _loadingBarFill.fillAmount = Mathf.Clamp01(t / 1.95f);
                var kb = Keyboard.current; var ms = Mouse.current; var ts = Touchscreen.current;
                bool tap = ts != null && ts.primaryTouch.press.wasPressedThisFrame;
                if (t > 0.45f && (tap || (kb != null && kb.spaceKey.wasPressedThisFrame) || (ms != null && ms.leftButton.wasPressedThisFrame)))
                    break;
                yield return null;
            }
            _loadingBarFill.fillAmount = 1f;
            NocturneCamera.Instance?.SetCinematicLoadingView(false);
            yield return _loadingCg.DOFade(0f, 0.40f).SetUpdate(true).WaitForCompletion();
            _loadingRoot.SetActive(false);
            _isLoadingTransition = false;
        }

        public void ShowTransitionLoading(string statusLabel, Action onMidpoint)
        {
            if (_isLoadingTransition) return;
            if (_loadingCo != null) StopCoroutine(_loadingCo);
            _loadingCo = StartCoroutine(TransitionLoadingRoutine(statusLabel, onMidpoint));
        }

        private IEnumerator TransitionLoadingRoutine(string statusLabel, Action onMidpoint)
        {
            _isLoadingTransition = true;
            NocturneCamera.Instance?.SetCinematicLoadingView(true);
            _loadingRoot.transform.SetAsLastSibling();
            _loadingRoot.SetActive(true);
            _loadingCg.DOKill(false);
            _loadingCg.alpha = 0f;
            _loadingBarFill.fillAmount = 0f;
            NocturneUiKit.SetSmartText(_loadingTitleTxt, statusLabel, true);
            NocturneUiKit.SetSmartText(_loadingTipTxt, Loc.RandomLoadingTip(), false);

            float fadeIn = 0f;
            while (fadeIn < 0.22f)
            {
                fadeIn += Time.unscaledDeltaTime;
                _loadingCg.alpha = Mathf.Clamp01(fadeIn / 0.22f);
                _loadingBarFill.fillAmount = Mathf.Lerp(0f, 0.32f, _loadingCg.alpha);
                yield return null;
            }
            _loadingCg.alpha = 1f;

            onMidpoint?.Invoke();
            GC.Collect();
            yield return null;

            float hold = 0f;
            while (hold < 0.72f)
            {
                hold += Time.unscaledDeltaTime;
                _loadingBarFill.fillAmount = Mathf.Lerp(0.32f, 1f, Mathf.Clamp01(hold / 0.65f));
                var kb = Keyboard.current; var ms = Mouse.current; var ts = Touchscreen.current;
                bool tap = ts != null && ts.primaryTouch.press.wasPressedThisFrame;
                if (hold > 0.22f && (tap || (kb != null && kb.spaceKey.wasPressedThisFrame) || (ms != null && ms.leftButton.wasPressedThisFrame)))
                    break;
                yield return null;
            }
            _loadingBarFill.fillAmount = 1f;
            NocturneCamera.Instance?.SetCinematicLoadingView(false);

            float fadeOut = 0f;
            while (fadeOut < 0.28f)
            {
                fadeOut += Time.unscaledDeltaTime;
                _loadingCg.alpha = 1f - Mathf.Clamp01(fadeOut / 0.28f);
                yield return null;
            }
            _loadingCg.alpha = 0f;
            _loadingRoot.SetActive(false);
            _isLoadingTransition = false;
            _loadingCo = null;
        }

        // =========================================================================
        // MAIN MENU (PARIS 2121 MOBILE-FIRST — BIG CRISP UI, ZERO TEXT CLIPPING!)
        // =========================================================================
        private void BuildMainMenu()
        {
            var rootRt = NocturneUiKit.Rect("MainMenu", _canvasRoot);
            NocturneUiKit.Stretch(rootRt);
            _menuRoot = rootRt.gameObject;

            var sidePanel = NocturneUiKit.SharpPanel("LeftScrim", rootRt, new Color(0.03f, 0.024f, 0.045f, 0.84f), NocturneConfig.CyberPurple, false, true);
            sidePanel.rectTransform.anchorMin = new Vector2(0f, 0f); sidePanel.rectTransform.anchorMax = new Vector2(0.41f, 1f);
            sidePanel.rectTransform.offsetMin = Vector2.zero; sidePanel.rectTransform.offsetMax = Vector2.zero;

            _menuLocTxt = NocturneUiKit.Text("LocTop", sidePanel.transform, Loc.Get("city"), 19, NocturneConfig.AcidGreen, TextAnchor.MiddleLeft, true);
            _menuLocTxt.resizeTextForBestFit = true; _menuLocTxt.resizeTextMinSize = 12; _menuLocTxt.resizeTextMaxSize = 19;
            _menuLocTxt.verticalOverflow = VerticalWrapMode.Overflow;
            _menuLocTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.88f); _menuLocTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            _menuLocTxt.rectTransform.offsetMin = Vector2.zero; _menuLocTxt.rectTransform.offsetMax = Vector2.zero;

            _menuTitleTxt = NocturneUiKit.Text("Logo", sidePanel.transform, Loc.Get("title"), 58, Color.white, TextAnchor.MiddleLeft, true);
            _menuTitleTxt.resizeTextForBestFit = true; _menuTitleTxt.resizeTextMinSize = 26; _menuTitleTxt.resizeTextMaxSize = 58;
            _menuTitleTxt.verticalOverflow = VerticalWrapMode.Overflow;
            NocturneUiKit.AddShadow(_menuTitleTxt, NocturneConfig.CyberPurple, 4f, -3f);
            _menuTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.74f); _menuTitleTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.88f);
            _menuTitleTxt.rectTransform.offsetMin = Vector2.zero; _menuTitleTxt.rectTransform.offsetMax = Vector2.zero;

            var btnCol = NocturneUiKit.Rect("MenuBtns", sidePanel.transform);
            btnCol.anchorMin = new Vector2(0.06f, 0.19f); btnCol.anchorMax = new Vector2(0.93f, 0.71f);
            btnCol.offsetMin = Vector2.zero; btnCol.offsetMax = Vector2.zero;
            var vlg = btnCol.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = true;

            var bPlay = NocturneUiKit.CyberButton("PlayBtn", btnCol, "", NocturneConfig.NeonPink, () => NocturneBladeManager.Instance?.StartRun(), 28, TextAnchor.MiddleLeft, 80f);
            _menuPlayTxt = bPlay.GetComponentInChildren<Text>();
            AddBadgeIcon(bPlay.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.03f, 0.16f), new Vector2(0.135f, 0.84f));

            var bGear = NocturneUiKit.CyberButton("GearBtn", btnCol, "", NocturneConfig.CyberPurple, OpenLoadout, 24, TextAnchor.MiddleLeft, 80f);
            _menuGearTxt = bGear.GetComponentInChildren<Text>();
            AddBadgeIcon(bGear.transform, CyberArt.ArtPistov, Color.white, new Vector2(0.03f, 0.16f), new Vector2(0.135f, 0.84f));

            var bShop = NocturneUiKit.CyberButton("ShopBtn", btnCol, "", NocturneConfig.AcidGreen, OpenGoldShop, 24, TextAnchor.MiddleLeft, 80f);
            _menuShopTxt = bShop.GetComponentInChildren<Text>();
            AddBadgeIcon(bShop.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            var bHow = NocturneUiKit.CyberButton("HowBtn", btnCol, "", NocturneConfig.NeonCyan, OpenHowToPlay, 23, TextAnchor.MiddleLeft, 80f);
            _menuHowTxt = bHow.GetComponentInChildren<Text>();
            AddBadgeIcon(bHow.transform, CyberArt.IconShield, NocturneConfig.NeonCyan, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            var bSet = NocturneUiKit.CyberButton("SetBtn", btnCol, "", new Color(0.84f, 0.86f, 0.94f), OpenSettings, 23, TextAnchor.MiddleLeft, 80f);
            _menuSetTxt = bSet.GetComponentInChildren<Text>();
            AddBadgeIcon(bSet.transform, CyberArt.IconNazar, Color.white, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            AddBadgeIcon(sidePanel.transform, CyberArt.IconSkull, NocturneConfig.NeonPink, new Vector2(0.06f, 0.05f), new Vector2(0.14f, 0.15f));
            _menuStatsTxt = NocturneUiKit.Text("Stats", sidePanel.transform, "", 18, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft, true);
            _menuStatsTxt.resizeTextForBestFit = true; _menuStatsTxt.resizeTextMinSize = 12; _menuStatsTxt.resizeTextMaxSize = 19;
            _menuStatsTxt.rectTransform.anchorMin = new Vector2(0.16f, 0.03f); _menuStatsTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.17f);
            _menuStatsTxt.rectTransform.offsetMin = Vector2.zero; _menuStatsTxt.rectTransform.offsetMax = Vector2.zero;

            // Top-Right Gold Wallet Pill (big & easy to tap on mobile!)
            var goldPill = NocturneUiKit.SharpPanel("MenuGoldPill", rootRt, new Color(0.06f, 0.04f, 0.08f, 0.90f), NocturneConfig.NeonGold, false, false);
            goldPill.rectTransform.anchorMin = new Vector2(0.68f, 0.87f); goldPill.rectTransform.anchorMax = new Vector2(0.97f, 0.96f);
            goldPill.rectTransform.offsetMin = Vector2.zero; goldPill.rectTransform.offsetMax = Vector2.zero;
            AddBadgeIcon(goldPill.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.05f, 0.14f), new Vector2(0.22f, 0.86f));
            _menuGoldTxt = NocturneUiKit.Text("MG", goldPill.transform, "", 23, NocturneConfig.NeonGold, TextAnchor.MiddleRight, true);
            _menuGoldTxt.resizeTextForBestFit = true; _menuGoldTxt.resizeTextMinSize = 14; _menuGoldTxt.resizeTextMaxSize = 24;
            _menuGoldTxt.rectTransform.anchorMin = new Vector2(0.22f, 0f); _menuGoldTxt.rectTransform.anchorMax = new Vector2(0.94f, 1f);
            _menuGoldTxt.rectTransform.offsetMin = Vector2.zero; _menuGoldTxt.rectTransform.offsetMax = Vector2.zero;
            var gpBtn = goldPill.gameObject.AddComponent<Button>();
            gpBtn.targetGraphic = goldPill;
            gpBtn.onClick.AddListener(OpenGoldShop);

            // Bottom-Right 1-Click Language Switcher (EN / TR / DE / 中文) — Mobile toggle removed!
            var langBtn = NocturneUiKit.CyberButton("LangQuick", rootRt, "", NocturneConfig.AcidGreen, () => Loc.CycleLanguage(), 22);
            _menuLangTxt = langBtn.GetComponentInChildren<Text>();
            var lrt = langBtn.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0.75f, 0.04f); lrt.anchorMax = new Vector2(0.97f, 0.13f);
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
        }

        // =========================================================================
        // 27-ITEM UPGRADEABLE SHOP SHOWCASE (MAĞAZA)
        // =========================================================================
        private void BuildVisualUpgradeShowcase()
        {
            _showcaseRoot = DimOverlay("ShowcaseOverlay");
            var card = NocturneUiKit.SharpPanel("ShowcaseCard", _showcaseRoot.transform, new Color(0.04f, 0.03f, 0.06f, 0.98f), NocturneConfig.CyberPurple, true, true);
            card.rectTransform.anchorMin = new Vector2(0.025f, 0.03f); card.rectTransform.anchorMax = new Vector2(0.975f, 0.97f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;
            _showcaseCardTf = card.transform;

            _showcaseHdrTxt = NocturneUiKit.Text("SHdr", card.transform, "", 28, Color.white, TextAnchor.MiddleLeft, true);
            _showcaseHdrTxt.resizeTextForBestFit = true; _showcaseHdrTxt.resizeTextMinSize = 16; _showcaseHdrTxt.resizeTextMaxSize = 28;
            _showcaseHdrTxt.rectTransform.anchorMin = new Vector2(0.025f, 0.90f); _showcaseHdrTxt.rectTransform.anchorMax = new Vector2(0.55f, 0.985f);
            _showcaseHdrTxt.rectTransform.offsetMin = Vector2.zero; _showcaseHdrTxt.rectTransform.offsetMax = Vector2.zero;

            _showcaseGoldTxt = NocturneUiKit.Text("SGold", card.transform, "", 24, NocturneConfig.NeonGold, TextAnchor.MiddleRight, true);
            _showcaseGoldTxt.resizeTextForBestFit = true; _showcaseGoldTxt.resizeTextMinSize = 15; _showcaseGoldTxt.resizeTextMaxSize = 24;
            _showcaseGoldTxt.rectTransform.anchorMin = new Vector2(0.54f, 0.90f); _showcaseGoldTxt.rectTransform.anchorMax = new Vector2(0.78f, 0.985f);
            _showcaseGoldTxt.rectTransform.offsetMin = Vector2.zero; _showcaseGoldTxt.rectTransform.offsetMax = Vector2.zero;

            var plusGoldBtn = NocturneUiKit.CyberButton("PlusGold", card.transform, "", NocturneConfig.AcidGreen, OpenGoldShop, 20);
            _showcasePlusGoldTxt = plusGoldBtn.GetComponentInChildren<Text>();
            var pgr = plusGoldBtn.GetComponent<RectTransform>();
            pgr.anchorMin = new Vector2(0.80f, 0.905f); pgr.anchorMax = new Vector2(0.975f, 0.98f);
            pgr.offsetMin = Vector2.zero; pgr.offsetMax = Vector2.zero;

            var pedPanel = NocturneUiKit.SharpPanel("Pedestal", card.transform, new Color(0.06f, 0.045f, 0.095f, 0.96f), NocturneConfig.CyberPurple, false, false);
            pedPanel.rectTransform.anchorMin = new Vector2(0.025f, 0.135f); pedPanel.rectTransform.anchorMax = new Vector2(0.415f, 0.885f);
            pedPanel.rectTransform.offsetMin = Vector2.zero; pedPanel.rectTransform.offsetMax = Vector2.zero;

            _pedestalRingImg = AddBadgeIcon(pedPanel.transform, CyberArt.SpawnGateRing, new Color(0.68f, 0.30f, 0.98f, 0.48f), new Vector2(0.18f, 0.52f), new Vector2(0.82f, 0.94f));
            _pedestalRingRt = _pedestalRingImg.rectTransform;
            _pedestalArtImg = AddBadgeIcon(pedPanel.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.20f, 0.54f), new Vector2(0.80f, 0.92f));
            _pedestalArtRt = _pedestalArtImg.rectTransform;

            _showcaseStatus = NocturneUiKit.Text("St", pedPanel.transform, "", 19, NocturneConfig.AcidGreen, TextAnchor.MiddleCenter, true);
            _showcaseStatus.resizeTextForBestFit = true; _showcaseStatus.resizeTextMinSize = 13; _showcaseStatus.resizeTextMaxSize = 19;
            _showcaseStatus.rectTransform.anchorMin = new Vector2(0.04f, 0.44f); _showcaseStatus.rectTransform.anchorMax = new Vector2(0.96f, 0.51f);
            _showcaseStatus.rectTransform.offsetMin = Vector2.zero; _showcaseStatus.rectTransform.offsetMax = Vector2.zero;

            _showcaseTitle = NocturneUiKit.Text("Name", pedPanel.transform, "", 26, Color.white, TextAnchor.MiddleCenter, true);
            _showcaseTitle.resizeTextForBestFit = true; _showcaseTitle.resizeTextMinSize = 16; _showcaseTitle.resizeTextMaxSize = 26;
            _showcaseTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.36f); _showcaseTitle.rectTransform.anchorMax = new Vector2(0.96f, 0.44f);
            _showcaseTitle.rectTransform.offsetMin = Vector2.zero; _showcaseTitle.rectTransform.offsetMax = Vector2.zero;

            _showcaseTag = NocturneUiKit.Text("Tag", pedPanel.transform, "", 16, NocturneConfig.NeonGold, TextAnchor.MiddleCenter, true);
            _showcaseTag.resizeTextForBestFit = true; _showcaseTag.resizeTextMinSize = 11; _showcaseTag.resizeTextMaxSize = 16;
            _showcaseTag.rectTransform.anchorMin = new Vector2(0.04f, 0.305f); _showcaseTag.rectTransform.anchorMax = new Vector2(0.96f, 0.365f);
            _showcaseTag.rectTransform.offsetMin = Vector2.zero; _showcaseTag.rectTransform.offsetMax = Vector2.zero;

            for (int s = 0; s < 3; s++)
            {
                float y0 = 0.255f - s * 0.044f;
                var stLbl = NocturneUiKit.Text($"SL_{s}", pedPanel.transform, "", 14, new Color(0.86f, 0.88f, 0.94f), TextAnchor.MiddleLeft, true);
                stLbl.resizeTextForBestFit = true; stLbl.resizeTextMinSize = 10; stLbl.resizeTextMaxSize = 14;
                stLbl.rectTransform.anchorMin = new Vector2(0.05f, y0); stLbl.rectTransform.anchorMax = new Vector2(0.32f, y0 + 0.038f);
                stLbl.rectTransform.offsetMin = Vector2.zero; stLbl.rectTransform.offsetMax = Vector2.zero;
                _statLabels[s] = stLbl;

                var barBg = NocturneUiKit.SlantedBar($"SB_{s}", pedPanel.transform, new Color(0.08f, 0.08f, 0.14f, 0.9f), new Color(1, 1, 1, 0.20f));
                barBg.rectTransform.anchorMin = new Vector2(0.34f, y0 + 0.004f); barBg.rectTransform.anchorMax = new Vector2(0.95f, y0 + 0.034f);
                barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

                var fill = NocturneUiKit.Rect("F", barBg.transform).gameObject.AddComponent<Image>();
                NocturneUiKit.Stretch(fill.rectTransform, 2f);
                fill.sprite = CyberArt.SlantFill;
                fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal;
                fill.color = NocturneConfig.AcidGreen;
                fill.raycastTarget = false;
                _statFills[s] = fill;
            }

            _showcaseEquipBtn = NocturneUiKit.CyberButton("EquipBtn", pedPanel.transform, "", NocturneConfig.AcidGreen, OnClickEquipOrBuy, 20);
            _showcaseEquipTxt = _showcaseEquipBtn.GetComponentInChildren<Text>();
            var eqr = _showcaseEquipBtn.GetComponent<RectTransform>();
            eqr.anchorMin = new Vector2(0.05f, 0.098f); eqr.anchorMax = new Vector2(0.95f, 0.168f);
            eqr.offsetMin = Vector2.zero; eqr.offsetMax = Vector2.zero;

            _showcaseUpgradeBtn = NocturneUiKit.CyberButton("UpgBtn", pedPanel.transform, "", NocturneConfig.NeonGold, OnClickUpgradeItem, 19);
            _showcaseUpgradeTxt = _showcaseUpgradeBtn.GetComponentInChildren<Text>();
            var upr = _showcaseUpgradeBtn.GetComponent<RectTransform>();
            upr.anchorMin = new Vector2(0.05f, 0.015f); upr.anchorMax = new Vector2(0.95f, 0.086f);
            upr.offsetMin = Vector2.zero; upr.offsetMax = Vector2.zero;

            var tabRow = NocturneUiKit.Rect("CatTabs", card.transform);
            tabRow.anchorMin = new Vector2(0.435f, 0.81f); tabRow.anchorMax = new Vector2(0.975f, 0.885f);
            tabRow.offsetMin = Vector2.zero; tabRow.offsetMax = Vector2.zero;
            var thlg = tabRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            thlg.spacing = 10f; thlg.childControlWidth = true; thlg.childControlHeight = true;
            thlg.childForceExpandWidth = true; thlg.childForceExpandHeight = true;

            Color[] tabCols = { NocturneConfig.NeonPink, NocturneConfig.CyberPurple, NocturneConfig.AcidGreen };
            for (int c = 0; c < 3; c++)
            {
                int capC = c;
                var tb = NocturneUiKit.CyberButton($"Tab_{c}", tabRow, "", tabCols[c], () =>
                {
                    _selCat = capC;
                    _selIdx = GetEquippedIdx(capC);
                    RefreshShowcase();
                }, 18);
                _catTabBgs[c] = tb.GetComponent<Image>();
                _catTabTxts[c] = tb.GetComponentInChildren<Text>();
            }

            var gridBox = NocturneUiKit.Rect("Grid3x3", card.transform);
            gridBox.anchorMin = new Vector2(0.435f, 0.135f); gridBox.anchorMax = new Vector2(0.975f, 0.795f);
            gridBox.offsetMin = Vector2.zero; gridBox.offsetMax = Vector2.zero;

            for (int idx = 0; idx < 9; idx++)
            {
                int row = idx / 3;
                int col = idx % 3;
                float xMin = col / 3f + 0.008f;
                float xMax = (col + 1) / 3f - 0.008f;
                float yMax = 1f - row / 3f - 0.012f;
                float yMin = 1f - (row + 1) / 3f + 0.012f;

                int capIdx = idx;
                var tile = NocturneUiKit.SharpPanel($"ItemTile_{idx}", gridBox, new Color(0.06f, 0.055f, 0.10f, 0.95f), NocturneConfig.CyberPurple, true, false);
                tile.rectTransform.anchorMin = new Vector2(xMin, yMin); tile.rectTransform.anchorMax = new Vector2(xMax, yMax);
                tile.rectTransform.offsetMin = Vector2.zero; tile.rectTransform.offsetMax = Vector2.zero;

                _gridBorders[idx] = tile.transform.Find("Border")?.GetComponent<Image>();
                _gridIcons[idx] = AddBadgeIcon(tile.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.16f, 0.36f), new Vector2(0.84f, 0.94f));

                var nm = NocturneUiKit.Text("Nm", tile.transform, "", 15, Color.white, TextAnchor.MiddleCenter, true);
                nm.resizeTextForBestFit = true; nm.resizeTextMinSize = 10; nm.resizeTextMaxSize = 15;
                nm.rectTransform.anchorMin = new Vector2(0.03f, 0.18f); nm.rectTransform.anchorMax = new Vector2(0.97f, 0.36f);
                nm.rectTransform.offsetMin = Vector2.zero; nm.rectTransform.offsetMax = Vector2.zero;
                _gridNames[idx] = nm;

                var bd = NocturneUiKit.Text("Bd", tile.transform, "", 14, NocturneConfig.NeonGold, TextAnchor.MiddleCenter, true);
                bd.resizeTextForBestFit = true; bd.resizeTextMinSize = 10; bd.resizeTextMaxSize = 14;
                bd.rectTransform.anchorMin = new Vector2(0.03f, 0.02f); bd.rectTransform.anchorMax = new Vector2(0.97f, 0.18f);
                bd.rectTransform.offsetMin = Vector2.zero; bd.rectTransform.offsetMax = Vector2.zero;
                _gridBadges[idx] = bd;

                var btn = tile.gameObject.AddComponent<Button>();
                btn.targetGraphic = tile;
                btn.onClick.AddListener(() =>
                {
                    NocturneAudio.Instance?.PlayUiClick();
                    _selIdx = capIdx;
                    RefreshShowcase();
                });
            }

            var closeBtn = NocturneUiKit.CyberButton("CloseShow", card.transform, "", NocturneConfig.NeonPink, CloseModal, 24);
            _showcaseCloseTxt = closeBtn.GetComponentInChildren<Text>();
            var cr = closeBtn.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.34f, 0.02f); cr.anchorMax = new Vector2(0.66f, 0.11f);
            cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero;
        }

        private static GearDef[] GetCatDefs(int cat) => cat == 0 ? NocturneConfig.Katanas : (cat == 1 ? NocturneConfig.Guns : NocturneConfig.Chips);
        private static int GetEquippedIdx(int cat) => cat == 0 ? NocturneSave.Data.EquippedKatana : (cat == 1 ? NocturneSave.Data.EquippedGun : NocturneSave.Data.EquippedChip);

        private void RefreshShowcase()
        {
            int gold = NocturneSave.Data.Gold;
            NocturneUiKit.SetSmartText(_showcaseGoldTxt, $"{gold} {Loc.Get("gold_unit")}", true);

            for (int c = 0; c < 3; c++)
                if (_catTabBgs[c] != null)
                    _catTabBgs[c].color = c == _selCat ? new Color(0.24f, 0.16f, 0.08f, 0.98f) : new Color(0.06f, 0.05f, 0.08f, 0.85f);

            var defs = GetCatDefs(_selCat);
            int eq = GetEquippedIdx(_selCat);
            for (int i = 0; i < 9; i++)
            {
                int lvl = NocturneSave.GetItemLevel(_selCat, i);
                bool owned = lvl >= 1;
                bool isEq = (eq == i);
                bool isSel = (_selIdx == i);

                _gridIcons[i].sprite = CyberArt.GetUpgradeArtwork(_selCat, i);
                _gridIcons[i].color = owned ? Color.white : new Color(0.45f, 0.45f, 0.50f, 0.82f);
                if (_gridBorders[i] != null)
                    _gridBorders[i].color = isSel ? Color.white : (isEq ? NocturneConfig.AcidGreen : (owned ? defs[i].Accent : new Color(1, 1, 1, 0.16f)));
                NocturneUiKit.SetSmartText(_gridNames[i], Loc.ItemName(_selCat, i), true);
                _gridNames[i].color = owned ? Color.white : new Color(0.70f, 0.70f, 0.75f);

                string badge = isEq ? $"{Loc.Get("equipped")} LV.{lvl}" : (owned ? $"{Loc.Get("owned")} LV.{lvl}" : $"{defs[i].PriceGold} G");
                NocturneUiKit.SetSmartText(_gridBadges[i], badge, true);
                _gridBadges[i].color = isEq ? NocturneConfig.AcidGreen : (owned ? NocturneConfig.NeonCyan : (gold >= defs[i].PriceGold ? NocturneConfig.NeonGold : new Color(0.85f, 0.42f, 0.35f)));
            }

            var sel = defs[Mathf.Clamp(_selIdx, 0, defs.Length - 1)];
            int curLvl = NocturneSave.GetItemLevel(_selCat, _selIdx);
            bool isOwned = curLvl >= 1;
            bool equipped = eq == _selIdx;

            _pedestalArtImg.sprite = CyberArt.GetUpgradeArtwork(_selCat, _selIdx);
            _pedestalArtImg.color = isOwned ? Color.white : new Color(0.48f, 0.48f, 0.54f, 0.85f);
            _pedestalRingImg.color = new Color(sel.Accent.r, sel.Accent.g, sel.Accent.b, isOwned ? 0.52f : 0.16f);

            NocturneUiKit.SetSmartText(_showcaseTitle, Loc.ItemName(_selCat, _selIdx), true);
            _showcaseTitle.color = sel.Accent;
            NocturneUiKit.SetSmartText(_showcaseTag, Loc.ItemTag(_selCat, _selIdx), true);

            string stText = isOwned
                ? $"LV.{curLvl} / {NocturneConfig.MaxItemLevel}" + (equipped ? $"  [{Loc.Get("equipped")}]" : "")
                : $"{sel.PriceGold} {Loc.Get("gold_unit")}";
            NocturneUiKit.SetSmartText(_showcaseStatus, stText, true);
            _showcaseStatus.color = isOwned ? NocturneConfig.AcidGreen : NocturneConfig.NeonGold;

            float lvlBonus = isOwned ? (curLvl - 1) * 0.06f : 0f;
            _statFills[0].fillAmount = Mathf.Clamp01(sel.Stat1 + lvlBonus); _statFills[0].color = sel.Accent;
            _statFills[1].fillAmount = Mathf.Clamp01(sel.Stat2 + lvlBonus); _statFills[1].color = NocturneConfig.NeonCyan;
            _statFills[2].fillAmount = Mathf.Clamp01(sel.Stat3 + lvlBonus); _statFills[2].color = NocturneConfig.NeonGold;

            if (!isOwned)
            {
                _showcaseEquipBtn.interactable = true;
                bool canAfford = gold >= sel.PriceGold;
                NocturneUiKit.SetSmartText(_showcaseEquipTxt, canAfford ? Loc.Format("buy_gold", sel.PriceGold) : Loc.Format("need_gold", sel.PriceGold), true);
                _showcaseUpgradeBtn.gameObject.SetActive(false);
            }
            else
            {
                _showcaseEquipBtn.interactable = !equipped;
                NocturneUiKit.SetSmartText(_showcaseEquipTxt, equipped ? Loc.Get("equipped") : Loc.Get("equip"), true);

                _showcaseUpgradeBtn.gameObject.SetActive(true);
                if (curLvl >= NocturneConfig.MaxItemLevel)
                {
                    _showcaseUpgradeBtn.interactable = false;
                    NocturneUiKit.SetSmartText(_showcaseUpgradeTxt, Loc.Get("upg_max"), true);
                }
                else
                {
                    int upgCost = NocturneConfig.GetUpgradeCost(sel, curLvl);
                    _showcaseUpgradeBtn.interactable = true;
                    NocturneUiKit.SetSmartText(_showcaseUpgradeTxt, Loc.Format("upg_btn", curLvl + 1, upgCost), true);
                }
            }
        }

        private void OnClickEquipOrBuy()
        {
            var sel = GetCatDefs(_selCat)[_selIdx];
            if (!NocturneSave.IsItemOwned(_selCat, _selIdx))
            {
                if (!NocturneSave.SpendGold(sel.PriceGold)) { OpenGoldShop(); return; }
                NocturneSave.SetItemLevel(_selCat, _selIdx, 1);
                NocturneAudio.Instance?.PlayUpgradeBuy();
            }

            if (_selCat == 0) { NocturneSave.Data.EquippedKatana = _selIdx; NocturnePlayer.Instance?.ApplyLoadoutVisuals(); }
            else if (_selCat == 1) NocturneSave.Data.EquippedGun = _selIdx;
            else NocturneSave.Data.EquippedChip = _selIdx;
            NocturneSave.Save();
            RefreshShowcase();
        }

        private void OnClickUpgradeItem()
        {
            var sel = GetCatDefs(_selCat)[_selIdx];
            int curLvl = NocturneSave.GetItemLevel(_selCat, _selIdx);
            if (curLvl < 1 || curLvl >= NocturneConfig.MaxItemLevel) return;

            int cost = NocturneConfig.GetUpgradeCost(sel, curLvl);
            if (!NocturneSave.SpendGold(cost)) { OpenGoldShop(); return; }
            NocturneSave.SetItemLevel(_selCat, _selIdx, curLvl + 1);
            NocturneAudio.Instance?.PlayUpgradeBuy();
            RefreshShowcase();
        }

        public void OpenLoadout()
        {
            _modalRoot.SetActive(false);
            _showcaseRoot.SetActive(true);
            _showcaseCardTf.DOKill(false);
            _showcaseCardTf.localScale = new Vector3(0.95f, 0.90f, 1f);
            _showcaseCardTf.DOScale(Vector3.one, 0.22f).SetEase(Ease.OutExpo).SetUpdate(true);
            RefreshShowcase();
        }

        // =========================================================================
        // GOLD STORE (IAP + VOLUNTARY REWARDED GOLD AD)
        // =========================================================================
        public void OpenGoldShop()
        {
            string adStatus = NocturneSave.Data.AdFreeUnlocked ? Loc.Get("ad_free") : $"{NocturneSave.Data.Gold} {Loc.Get("gold_unit")}";
            PrepareModal(Loc.Get("gold_shop"), adStatus);

            var adCard = NocturneUiKit.SharpPanel("FreeGoldAd", _modalContent, new Color(0.08f, 0.06f, 0.03f, 0.94f), NocturneConfig.NeonGold, false, true);
            NocturneUiKit.SetHeight(adCard.gameObject, 102f);
            AddBadgeIcon(adCard.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.02f, 0.16f), new Vector2(0.11f, 0.84f));

            var at = NocturneUiKit.Text("AT", adCard.transform, Loc.Format("shop_ad_t", MonetizationManager.RewardedShopGold), 22, NocturneConfig.NeonGold, TextAnchor.MiddleLeft, true);
            at.resizeTextForBestFit = true; at.resizeTextMinSize = 14; at.resizeTextMaxSize = 22;
            at.rectTransform.anchorMin = new Vector2(0.13f, 0.52f); at.rectTransform.anchorMax = new Vector2(0.70f, 0.90f);
            at.rectTransform.offsetMin = Vector2.zero; at.rectTransform.offsetMax = Vector2.zero;

            var adDesc = NocturneUiKit.Text("AD", adCard.transform, Loc.Get("shop_ad_d"), 17, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft);
            adDesc.resizeTextForBestFit = true; adDesc.resizeTextMinSize = 12; adDesc.resizeTextMaxSize = 17;
            adDesc.rectTransform.anchorMin = new Vector2(0.13f, 0.10f); adDesc.rectTransform.anchorMax = new Vector2(0.70f, 0.52f);
            adDesc.rectTransform.offsetMin = Vector2.zero; adDesc.rectTransform.offsetMax = Vector2.zero;

            bool canAd = MonetizationManager.Instance == null || MonetizationManager.Instance.CanWatchShopGoldAd;
            var watchBtn = NocturneUiKit.CyberButton("WatchAdBtn", adCard.transform, Loc.Get(canAd ? "shop_watch" : "shop_wait"), NocturneConfig.AcidGreen, () =>
            {
                MonetizationManager.Instance?.WatchShopGoldAd(() => { OpenGoldShop(); RefreshMenuStats(); });
            }, 20);
            watchBtn.interactable = canAd;
            var wbr = watchBtn.GetComponent<RectTransform>();
            wbr.anchorMin = new Vector2(0.72f, 0.16f); wbr.anchorMax = new Vector2(0.97f, 0.84f);
            wbr.offsetMin = Vector2.zero; wbr.offsetMax = Vector2.zero;

            if (MonetizationManager.IapEnabled)
            {
                for (int i = 0; i < NocturneConfig.GoldPacks.Length; i++)
                {
                    var pack = NocturneConfig.GoldPacks[i];
                    var row = NocturneUiKit.SharpPanel($"Pack_{i}", _modalContent, new Color(0.06f, 0.05f, 0.09f, 0.96f), pack.Accent, false, true);
                    NocturneUiKit.SetHeight(row.gameObject, 102f);
                    AddBadgeIcon(row.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.02f, 0.16f), new Vector2(0.11f, 0.84f));

                    var pt = NocturneUiKit.Text("PT", row.transform, $"{pack.GoldAmount} {Loc.Get("gold_unit")}  —  {Loc.PackTitle(i)}", 22, pack.Accent, TextAnchor.MiddleLeft, true);
                    pt.resizeTextForBestFit = true; pt.resizeTextMinSize = 14; pt.resizeTextMaxSize = 22;
                    pt.rectTransform.anchorMin = new Vector2(0.13f, 0.50f); pt.rectTransform.anchorMax = new Vector2(0.70f, 0.90f);
                    pt.rectTransform.offsetMin = Vector2.zero; pt.rectTransform.offsetMax = Vector2.zero;

                    var ps = NocturneUiKit.Text("PS", row.transform, $"{Loc.PackBadge(i)}  •  {Loc.Get("pack_noads")}", 16, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft);
                    ps.resizeTextForBestFit = true; ps.resizeTextMinSize = 12; ps.resizeTextMaxSize = 17;
                    ps.rectTransform.anchorMin = new Vector2(0.13f, 0.10f); ps.rectTransform.anchorMax = new Vector2(0.70f, 0.50f);
                    ps.rectTransform.offsetMin = Vector2.zero; ps.rectTransform.offsetMax = Vector2.zero;

                    string fallbackPrice = Loc.Current == GameLanguage.Turkish ? pack.PriceLabel : (i == 0 ? "$0.99" : (i == 1 ? "$2.99" : (i == 2 ? "$6.99" : "$14.99")));
                    string priceStr = MonetizationManager.Instance != null
                        ? MonetizationManager.Instance.GetLocalizedPrice(pack, fallbackPrice)
                        : fallbackPrice;
                    var buyBtn = NocturneUiKit.CyberButton($"Buy_{i}", row.transform, priceStr, pack.Accent, () =>
                    {
                        MonetizationManager.Instance?.PurchaseGoldPack(pack, p =>
                        {
                            RefreshMenuStats();
                            RefreshDeathButtons();
                            OpenGoldShop();
                        }, err =>
                        {
                            if (_modalSub != null && !string.IsNullOrEmpty(err))
                                NocturneUiKit.SetSmartText(_modalSub, err, true);
                        });
                    }, 22);
                    var bbr = buyBtn.GetComponent<RectTransform>();
                    bbr.anchorMin = new Vector2(0.72f, 0.16f); bbr.anchorMax = new Vector2(0.97f, 0.84f);
                    bbr.offsetMin = Vector2.zero; bbr.offsetMax = Vector2.zero;
                }

                // Apple App Store Guideline 3.1.1 Mandatory Restore Purchases Button
                var restoreBtn = NocturneUiKit.CyberButton("RestorePurchasesBtn", _modalContent, Loc.Get("iap_restore"), NocturneConfig.NeonCyan, () =>
                {
                    MonetizationManager.Instance?.RestorePurchases((ok, msg) =>
                    {
                        if (_modalSub != null) NocturneUiKit.SetSmartText(_modalSub, msg, true);
                        RefreshMenuStats();
                        RefreshDeathButtons();
                    });
                }, 20);
                NocturneUiKit.SetHeight(restoreBtn.gameObject, 64f);
            }
            else
            {
                // v1.0 AdMob-only fast launch: clean info card explaining how to earn gold in-game!
                AddGuideCard(CyberArt.GoldCoin, Loc.Get("htp_4_t"), NocturneConfig.NeonGold, Loc.Get("htp_4_d"));
            }

            FinishModalScroll();
        }

        // =========================================================================
        // AD PREVIEW OVERLAY (EDITOR TEST SIMULATOR)
        // =========================================================================
        private void BuildAdPreviewOverlay()
        {
            _adRoot = DimOverlay("AdPreviewOverlay");
            var card = NocturneUiKit.SharpPanel("AdCard", _adRoot.transform, new Color(0.04f, 0.03f, 0.05f, 0.98f), NocturneConfig.NeonGold, true, true);
            card.rectTransform.anchorMin = new Vector2(0.22f, 0.24f); card.rectTransform.anchorMax = new Vector2(0.78f, 0.76f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            _adTitleTxt = NocturneUiKit.Text("AdT", card.transform, "AD", 26, NocturneConfig.NeonGold, TextAnchor.MiddleCenter, true);
            _adTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.70f); _adTitleTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.92f);
            _adTitleTxt.rectTransform.offsetMin = Vector2.zero; _adTitleTxt.rectTransform.offsetMax = Vector2.zero;

            _adTimerTxt = NocturneUiKit.Text("AdS", card.transform, "", 22, Color.white, TextAnchor.MiddleCenter, true);
            _adTimerTxt.rectTransform.anchorMin = new Vector2(0.08f, 0.46f); _adTimerTxt.rectTransform.anchorMax = new Vector2(0.92f, 0.68f);
            _adTimerTxt.rectTransform.offsetMin = Vector2.zero; _adTimerTxt.rectTransform.offsetMax = Vector2.zero;

            var barBg = NocturneUiKit.SlantedBar("AdBarBg", card.transform, new Color(0.08f, 0.06f, 0.10f, 0.95f), NocturneConfig.NeonGold);
            barBg.rectTransform.anchorMin = new Vector2(0.14f, 0.30f); barBg.rectTransform.anchorMax = new Vector2(0.86f, 0.42f);
            barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

            var fRt = NocturneUiKit.Rect("AF", barBg.transform);
            NocturneUiKit.Stretch(fRt, 3f);
            _adBarFill = fRt.gameObject.AddComponent<Image>();
            _adBarFill.sprite = CyberArt.SlantFill;
            _adBarFill.type = Image.Type.Filled; _adBarFill.fillMethod = Image.FillMethod.Horizontal;
            _adBarFill.color = NocturneConfig.AcidGreen;
            _adBarFill.raycastTarget = false;

            _adCloseBtn = NocturneUiKit.CyberButton("AdClose", card.transform, "X", NocturneConfig.NeonPink, null, 22);
            _adCloseTxt = _adCloseBtn.GetComponentInChildren<Text>();
            var cr = _adCloseBtn.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.28f, 0.08f); cr.anchorMax = new Vector2(0.72f, 0.22f);
            cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero;
        }

        public void ShowAdPreviewOverlay(string title, float durSec, bool skippable, Action onReward, Action onCancel)
        {
            if (_adCo != null) StopCoroutine(_adCo);
            _adCo = StartCoroutine(AdPreviewRoutine(title, durSec, skippable, onReward, onCancel));
        }

        private IEnumerator AdPreviewRoutine(string title, float durSec, bool skippable, Action onReward, Action onCancel)
        {
            _adRoot.transform.SetAsLastSibling();
            _adRoot.SetActive(true);
            NocturneUiKit.SetSmartText(_adTitleTxt, title, true);
            bool cancelled = false;
            _adCloseBtn.onClick.RemoveAllListeners();
            _adCloseBtn.onClick.AddListener(() => { cancelled = true; });
            NocturneUiKit.SetSmartText(_adCloseTxt, Loc.Get("close"), true);

            float t = 0f;
            while (t < durSec && !cancelled)
            {
                t += Time.unscaledDeltaTime;
                _adBarFill.fillAmount = Mathf.Clamp01(t / durSec);
                int rem = Mathf.CeilToInt(Mathf.Max(0f, durSec - t));
                NocturneUiKit.SetSmartText(_adTimerTxt, $"AdMob Preview — {rem}s", false);
                yield return null;
            }

            _adRoot.SetActive(false);
            _adCo = null;
            if (cancelled && !skippable) onCancel?.Invoke();
            else onReward?.Invoke();
        }

        private void RefreshMenuStats()
        {
            if (_menuStatsTxt != null)
            {
                var d = NocturneSave.Data;
                NocturneUiKit.SetSmartText(_menuStatsTxt, $"BEST: {d.BestKills:D3}  |  x{d.BestCombo}\nTOTAL: {d.TotalKills}  |  BOSS: {d.BossesDefeated}", true);
            }
            if (_menuGoldTxt != null)
                NocturneUiKit.SetSmartText(_menuGoldTxt, $"{NocturneSave.Data.Gold} {Loc.Get("gold_unit")}", true);
        }

        private void BuildPauseOverlay()
        {
            _pauseRoot = DimOverlay("PauseOverlay");
            var card = NocturneUiKit.SharpPanel("PauseCard", _pauseRoot.transform, new Color(0.05f, 0.04f, 0.07f, 0.96f), NocturneConfig.NeonGold, true, true);
            card.rectTransform.anchorMin = new Vector2(0.30f, 0.18f); card.rectTransform.anchorMax = new Vector2(0.70f, 0.82f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            _pauseHdrTxt = NocturneUiKit.Text("Hdr", card.transform, "", 38, Color.white, TextAnchor.MiddleCenter, true);
            _pauseHdrTxt.rectTransform.anchorMin = new Vector2(0, 0.78f); _pauseHdrTxt.rectTransform.anchorMax = new Vector2(1, 0.95f);
            _pauseHdrTxt.rectTransform.offsetMin = Vector2.zero; _pauseHdrTxt.rectTransform.offsetMax = Vector2.zero;

            var col = NocturneUiKit.Rect("Col", card.transform);
            col.anchorMin = new Vector2(0.10f, 0.08f); col.anchorMax = new Vector2(0.90f, 0.74f);
            col.offsetMin = Vector2.zero; col.offsetMax = Vector2.zero;
            var vlg = col.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f; vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = true;

            _pauseResTxt = NocturneUiKit.CyberButton("Res", col, "", NocturneConfig.NeonCyan, () => NocturneBladeManager.Instance?.SetPaused(false), 28).GetComponentInChildren<Text>();
            _pauseHtpTxt = NocturneUiKit.CyberButton("Htp", col, "", NocturneConfig.NeonGold, OpenHowToPlay, 25).GetComponentInChildren<Text>();
            _pauseSetTxt = NocturneUiKit.CyberButton("Set", col, "", new Color(0.84f, 0.86f, 0.94f), OpenSettings, 25).GetComponentInChildren<Text>();
            _pauseRetTxt = NocturneUiKit.CyberButton("Ret", col, "", NocturneConfig.NeonPink, () => NocturneBladeManager.Instance?.StartRun(), 25).GetComponentInChildren<Text>();
            _pauseMenuTxt = NocturneUiKit.CyberButton("Menu", col, "", NocturneConfig.BloodRed, () => NocturneBladeManager.Instance?.EnterMenu(), 25).GetComponentInChildren<Text>();
        }

        private void BuildDeathOverlay()
        {
            _deathRoot = DimOverlay("DeathOverlay");
            var card = NocturneUiKit.SharpPanel("DeathCard", _deathRoot.transform, new Color(0.05f, 0.025f, 0.04f, 0.96f), NocturneConfig.NeonPink, true, true);
            card.rectTransform.anchorMin = new Vector2(0.18f, 0.10f); card.rectTransform.anchorMax = new Vector2(0.82f, 0.90f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            AddBadgeIcon(card.transform, CyberArt.IconSkull, NocturneConfig.NeonPink, new Vector2(0.14f, 0.82f), new Vector2(0.24f, 0.94f));
            _deathHdrTxt = NocturneUiKit.Text("Hdr", card.transform, "", 40, NocturneConfig.NeonPink, TextAnchor.MiddleCenter, true);
            _deathHdrTxt.rectTransform.anchorMin = new Vector2(0.18f, 0.81f); _deathHdrTxt.rectTransform.anchorMax = new Vector2(0.88f, 0.95f);
            _deathHdrTxt.rectTransform.offsetMin = Vector2.zero; _deathHdrTxt.rectTransform.offsetMax = Vector2.zero;

            _deathKillsTxt = NocturneUiKit.Text("DK", card.transform, "000 KILL", 72, Color.white, TextAnchor.MiddleCenter, true);
            NocturneUiKit.AddShadow(_deathKillsTxt, NocturneConfig.NeonPink, 4f, -4f);
            _deathKillsTxt.rectTransform.anchorMin = new Vector2(0.05f, 0.58f); _deathKillsTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.81f);
            _deathKillsTxt.rectTransform.offsetMin = Vector2.zero; _deathKillsTxt.rectTransform.offsetMax = Vector2.zero;

            _deathDetailsTxt = NocturneUiKit.Text("DD", card.transform, "", 21, new Color(0.92f, 0.88f, 0.82f), TextAnchor.MiddleCenter, true);
            _deathDetailsTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.45f); _deathDetailsTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.58f);
            _deathDetailsTxt.rectTransform.offsetMin = Vector2.zero; _deathDetailsTxt.rectTransform.offsetMax = Vector2.zero;

            var revRow = NocturneUiKit.Rect("ReviveRow", card.transform);
            revRow.anchorMin = new Vector2(0.06f, 0.31f); revRow.anchorMax = new Vector2(0.94f, 0.43f);
            revRow.offsetMin = Vector2.zero; revRow.offsetMax = Vector2.zero;
            var rhlg = revRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            rhlg.spacing = 14f; rhlg.childControlWidth = true; rhlg.childControlHeight = true;
            rhlg.childForceExpandWidth = true; rhlg.childForceExpandHeight = true;

            _reviveGoldBtn = NocturneUiKit.CyberButton("RevGold", revRow, "", NocturneConfig.NeonGold, () =>
            {
                var gm = NocturneBladeManager.Instance;
                if (gm == null) return;
                if (gm.CanReviveWithGold) gm.TryReviveWithGold();
                else OpenGoldShop();
            }, 20);
            _reviveGoldTxt = _reviveGoldBtn.GetComponentInChildren<Text>();

            _reviveAdBtn = NocturneUiKit.CyberButton("RevAd", revRow, "", NocturneConfig.AcidGreen, () => NocturneBladeManager.Instance?.TryReviveWithAd(), 20);
            _reviveAdTxt = _reviveAdBtn.GetComponentInChildren<Text>();

            var retryBtn = NocturneUiKit.CyberButton("Retry", card.transform, "", NocturneConfig.NeonPink, () => NocturneBladeManager.Instance?.StartRun(), 26);
            _deathRetryTxt = retryBtn.GetComponentInChildren<Text>();
            var rr = retryBtn.GetComponent<RectTransform>();
            rr.anchorMin = new Vector2(0.06f, 0.17f); rr.anchorMax = new Vector2(0.94f, 0.28f);
            rr.offsetMin = Vector2.zero; rr.offsetMax = Vector2.zero;

            var row = NocturneUiKit.Rect("BotRow", card.transform);
            row.anchorMin = new Vector2(0.06f, 0.05f); row.anchorMax = new Vector2(0.94f, 0.145f);
            row.offsetMin = Vector2.zero; row.offsetMax = Vector2.zero;
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f; hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            _deathGearTxt = NocturneUiKit.CyberButton("DGear", row, "", NocturneConfig.NeonGold, OpenLoadout, 20).GetComponentInChildren<Text>();
            _deathShopTxt = NocturneUiKit.CyberButton("DShop", row, "", NocturneConfig.AcidGreen, OpenGoldShop, 20).GetComponentInChildren<Text>();
            _deathMenuTxt = NocturneUiKit.CyberButton("DMenu", row, "", NocturneConfig.NeonCyan, () => NocturneBladeManager.Instance?.EnterMenu(), 20).GetComponentInChildren<Text>();
        }

        private void RefreshDeathButtons()
        {
            var gm = NocturneBladeManager.Instance;
            if (gm == null || _reviveGoldBtn == null) return;

            bool maxUsed = gm.RevivesUsedThisRun >= 2;
            _reviveGoldBtn.interactable = !maxUsed;
            if (maxUsed) NocturneUiKit.SetSmartText(_reviveGoldTxt, Loc.Get("rev_max"), true);
            else if (gm.CanReviveWithGold) NocturneUiKit.SetSmartText(_reviveGoldTxt, Loc.Format("rev_gold", gm.GoldReviveCost), true);
            else NocturneUiKit.SetSmartText(_reviveGoldTxt, Loc.Format("rev_buy", gm.GoldReviveCost), true);

            _reviveAdBtn.interactable = gm.CanReviveWithAd;
            NocturneUiKit.SetSmartText(_reviveAdTxt, Loc.Get(gm.CanReviveWithAd ? "rev_ad" : "rev_ad_used"), true);
        }

        private void BuildScrollableModal()
        {
            _modalRoot = DimOverlay("ModalOverlay");
            var card = NocturneUiKit.SharpPanel("ModalCard", _modalRoot.transform, new Color(0.04f, 0.03f, 0.07f, 0.98f), NocturneConfig.CyberPurple, true, true);
            card.rectTransform.anchorMin = new Vector2(0.10f, 0.06f); card.rectTransform.anchorMax = new Vector2(0.90f, 0.94f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;
            _modalCardTf = card.transform;

            _modalTitle = NocturneUiKit.Text("MT", card.transform, "", 30, Color.white, TextAnchor.MiddleLeft, true);
            _modalTitle.resizeTextForBestFit = true; _modalTitle.resizeTextMinSize = 16; _modalTitle.resizeTextMaxSize = 30;
            _modalTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.89f); _modalTitle.rectTransform.anchorMax = new Vector2(0.62f, 0.98f);
            _modalTitle.rectTransform.offsetMin = Vector2.zero; _modalTitle.rectTransform.offsetMax = Vector2.zero;

            _modalSub = NocturneUiKit.Text("MS", card.transform, "", 22, NocturneConfig.AcidGreen, TextAnchor.MiddleRight, true);
            _modalSub.resizeTextForBestFit = true; _modalSub.resizeTextMinSize = 14; _modalSub.resizeTextMaxSize = 22;
            _modalSub.rectTransform.anchorMin = new Vector2(0.64f, 0.89f); _modalSub.rectTransform.anchorMax = new Vector2(0.96f, 0.98f);
            _modalSub.rectTransform.offsetMin = Vector2.zero; _modalSub.rectTransform.offsetMax = Vector2.zero;

            var svGo = new GameObject("ScrollView");
            svGo.transform.SetParent(card.transform, false);
            var svRt = svGo.AddComponent<RectTransform>();
            svRt.anchorMin = new Vector2(0.04f, 0.14f); svRt.anchorMax = new Vector2(0.96f, 0.88f);
            svRt.offsetMin = Vector2.zero; svRt.offsetMax = Vector2.zero;

            var ray = svGo.AddComponent<Image>();
            ray.color = new Color(0, 0, 0, 0.004f); ray.raycastTarget = true;
            svGo.AddComponent<RectMask2D>();

            _modalScroll = svGo.AddComponent<ScrollRect>();
            _modalScroll.viewport = svRt;
            _modalScroll.horizontal = false; _modalScroll.vertical = true;
            _modalScroll.movementType = ScrollRect.MovementType.Elastic;
            _modalScroll.inertia = true; _modalScroll.scrollSensitivity = 50f;

            _modalContent = NocturneUiKit.Rect("Content", svRt);
            _modalContent.anchorMin = new Vector2(0, 1); _modalContent.anchorMax = new Vector2(1, 1);
            _modalContent.pivot = new Vector2(0.5f, 1);
            _modalContent.anchoredPosition = Vector2.zero;
            _modalContent.sizeDelta = Vector2.zero; // CRITICAL: default RectTransform sizeDelta is (100,100), which caused 50px left & right overflow!

            var vlg = _modalContent.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f; vlg.padding = new RectOffset(20, 20, 10, 24);
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var csf = _modalContent.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _modalScroll.content = _modalContent;

            var closeBtn = NocturneUiKit.CyberButton("Close", card.transform, "", NocturneConfig.NeonPink, CloseModal, 26);
            _modalCloseTxt = closeBtn.GetComponentInChildren<Text>();
            var cr = closeBtn.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.32f, 0.03f); cr.anchorMax = new Vector2(0.68f, 0.115f);
            cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero;
        }

        private void PrepareModal(string title, string sub)
        {
            _showcaseRoot.SetActive(false);
            NocturneUiKit.SetSmartText(_modalTitle, title, true);
            NocturneUiKit.SetSmartText(_modalSub, sub, true);
            for (int i = _modalContent.childCount - 1; i >= 0; i--)
                Destroy(_modalContent.GetChild(i).gameObject);

            _modalRoot.SetActive(true);
            _modalCardTf.DOKill(false);
            _modalCardTf.localScale = new Vector3(0.95f, 0.90f, 1f);
            _modalCardTf.DOScale(Vector3.one, 0.22f).SetEase(Ease.OutExpo).SetUpdate(true);
        }

        private void FinishModalScroll()
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_modalContent);
            if (_modalScroll != null) { _modalScroll.StopMovement(); _modalScroll.verticalNormalizedPosition = 1f; }
        }

        public void CloseModal()
        {
            _modalRoot.SetActive(false);
            _showcaseRoot.SetActive(false);
            RefreshMenuStats();
            RefreshDeathButtons();
        }

        public void OpenHowToPlay()
        {
            PrepareModal(Loc.Get("controls"), "PARIS 2121");
            AddGuideCard(CyberArt.ArtYatagan, Loc.Get("htp_1_t"), NocturneConfig.NeonPink, Loc.Get("htp_1_d"));
            AddGuideCard(CyberArt.ArtPistov, Loc.Get("htp_2_t"), NocturneConfig.CyberPurple, Loc.Get("htp_2_d"));
            AddGuideCard(CyberArt.IconShield, Loc.Get("htp_3_t"), NocturneConfig.AcidGreen, Loc.Get("htp_3_d"));
            AddGuideCard(CyberArt.GoldCoin, Loc.Get("htp_4_t"), NocturneConfig.NeonGold, Loc.Get("htp_4_d"));
            FinishModalScroll();
        }

        private void AddGuideCard(Sprite icon, string title, Color col, string desc)
        {
            var card = NocturneUiKit.SharpPanel("G", _modalContent, new Color(1, 1, 1, 0.04f), col, false, true);
            NocturneUiKit.SetHeight(card.gameObject, 108f);

            var icoBox = NocturneUiKit.SharpPanel("IB", card.transform, new Color(0.05f, 0.05f, 0.08f, 0.9f), col, false, false);
            icoBox.rectTransform.anchorMin = new Vector2(0.02f, 0.14f); icoBox.rectTransform.anchorMax = new Vector2(0.12f, 0.86f);
            icoBox.rectTransform.offsetMin = Vector2.zero; icoBox.rectTransform.offsetMax = Vector2.zero;
            AddBadgeIcon(icoBox.transform, icon, Color.white, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.90f));

            var t = NocturneUiKit.Text("T", card.transform, title, 21, col, TextAnchor.MiddleLeft, true);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = 21;
            t.rectTransform.anchorMin = new Vector2(0.14f, 0.56f); t.rectTransform.anchorMax = new Vector2(0.97f, 0.92f);
            t.rectTransform.offsetMin = Vector2.zero; t.rectTransform.offsetMax = Vector2.zero;

            var d = NocturneUiKit.Text("D", card.transform, desc, 18, new Color(0.88f, 0.90f, 0.95f), TextAnchor.UpperLeft);
            d.resizeTextForBestFit = true; d.resizeTextMinSize = 12; d.resizeTextMaxSize = 18;
            d.rectTransform.anchorMin = new Vector2(0.14f, 0.08f); d.rectTransform.anchorMax = new Vector2(0.97f, 0.54f);
            d.rectTransform.offsetMin = Vector2.zero; d.rectTransform.offsetMax = Vector2.zero;
        }

        public void OpenSettings()
        {
            PrepareModal(Loc.Get("settings"), Loc.LanguageDisplayName(Loc.Current));
            var s = NocturneSave.Data.Settings;

            // 4-Language Selector Row right at the top of Settings!
            var langRow = NocturneUiKit.Rect("LangRow", _modalContent);
            NocturneUiKit.SetHeight(langRow.gameObject, 72f);
            var lhlg = langRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            lhlg.spacing = 10f; lhlg.childControlWidth = true; lhlg.childControlHeight = true;
            lhlg.childForceExpandWidth = true; lhlg.childForceExpandHeight = true;

            GameLanguage[] langs = { GameLanguage.English, GameLanguage.Turkish, GameLanguage.German, GameLanguage.Chinese };
            for (int i = 0; i < langs.Length; i++)
            {
                var l = langs[i];
                bool active = Loc.Current == l;
                NocturneUiKit.CyberButton($"L_{l}", langRow, Loc.LanguageDisplayName(l), active ? NocturneConfig.AcidGreen : NocturneConfig.CyberPurple, () =>
                {
                    Loc.SetLanguage(l);
                    OpenSettings();
                }, 20);
            }

            // Prominent Interactive HUD & Button Layout Editor Button!
            var hudBtn = NocturneUiKit.CyberButton("HudLayoutBtn", _modalContent, Loc.Get("set_hud_edit"), NocturneConfig.HudPrimary, () =>
            {
                _modalRoot.SetActive(false);
                MobileControls.Instance?.OpenLayoutEditor(() => OpenSettings());
            }, 21, TextAnchor.MiddleCenter, 12f, false);
            NocturneUiKit.SetHeight(hudBtn.gameObject, 66f);

            NocturneUiKit.SliderRow(_modalContent, Loc.Get("set_master"), 0f, 1f, s.MasterVolume, v => { s.MasterVolume = v; NocturneSave.Save(); });
            NocturneUiKit.SliderRow(_modalContent, Loc.Get("set_music"), 0f, 1f, s.MusicVolume, v => { s.MusicVolume = v; NocturneSave.Save(); });
            NocturneUiKit.SliderRow(_modalContent, Loc.Get("set_sfx"), 0f, 1f, s.SfxVolume, v => { s.SfxVolume = v; NocturneSave.Save(); });
            NocturneUiKit.ToggleRow(_modalContent, Loc.Get("set_shake"), s.ScreenShake, v => { s.ScreenShake = v; NocturneSave.Save(); });
            NocturneUiKit.ToggleRow(_modalContent, Loc.Get("set_lowq"), s.LowQuality, v => { s.LowQuality = v; NocturneSave.Save(); NocturneEvents.RaiseSettingsChanged(); });
            FinishModalScroll();
        }

        private void OnState(GameState s)
        {
            _menuRoot.SetActive(s == GameState.Menu);
            _pauseRoot.SetActive(s == GameState.Paused);
            _deathRoot.SetActive(s == GameState.GameOver);

            if (s == GameState.Menu) RefreshMenuStats();
            if (s == GameState.GameOver)
            {
                var gm = NocturneBladeManager.Instance;
                _deathKillsTxt.text = $"{gm.Kills:D3} KILL";
                NocturneUiKit.SetSmartText(_deathDetailsTxt, $"x{gm.MaxComboRun}   |   +{gm.RunGold} {Loc.Get("gold_unit")}   |   {NocturneSave.Data.Gold} G", true);
                RefreshDeathButtons();
            }
            if (s == GameState.Playing || s == GameState.Menu)
            {
                _modalRoot.SetActive(false);
                _showcaseRoot.SetActive(false);
            }
        }

        private void Update()
        {
            if (_showcaseRoot != null && _showcaseRoot.activeSelf)
            {
                float t = Time.unscaledTime;
                if (_pedestalRingRt != null) _pedestalRingRt.Rotate(0f, 0f, -42f * Time.unscaledDeltaTime);
                if (_pedestalArtRt != null)
                {
                    _pedestalArtRt.anchoredPosition = new Vector2(0f, Mathf.Sin(t * 2.8f) * 10f);
                    _pedestalArtRt.localRotation = Quaternion.Euler(0f, t * 55f, Mathf.Sin(t * 2.0f) * 6f);
                }
            }

            if (!_isLoadingTransition && (_adRoot == null || !_adRoot.activeSelf)
                && _deathRoot != null && _deathRoot.activeSelf && !_modalRoot.activeSelf && !_showcaseRoot.activeSelf)
            {
                var kb = Keyboard.current;
                if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.rKey.wasPressedThisFrame))
                    NocturneBladeManager.Instance?.StartRun();
            }
        }
    }
}
