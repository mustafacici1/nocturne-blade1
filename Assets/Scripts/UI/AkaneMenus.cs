using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AkaneGame
{
    // Full 4-Language (EN / TR / DE / ZH) Paris 2121 Menu Suite:
    // Live In-Game Cinematic Loading Screen + Main Menu with 1-Click Language & Mobile Switchers
    // + 27-Item Lv.1-5 Rotating Showcase + Gold Store (IAP) + Gold & Rewarded-Ad Revive!
    public class AkaneMenus : MonoBehaviour
    {
        public static AkaneMenus Instance { get; private set; }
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

            AkaneEvents.OnStateChanged += OnState;
            AkaneEvents.OnGoldChanged += OnGoldChanged;
            AkaneEvents.OnLanguageChanged += RefreshAllLocalizedText;
            RefreshAllLocalizedText();
            StartCoroutine(PlayLoadingSplash());
        }

        private void OnDestroy()
        {
            AkaneEvents.OnStateChanged -= OnState;
            AkaneEvents.OnGoldChanged -= OnGoldChanged;
            AkaneEvents.OnLanguageChanged -= RefreshAllLocalizedText;
        }

        private void OnGoldChanged(int total, int run)
        {
            if (_menuGoldTxt != null) AkaneUiKit.SetSmartText(_menuGoldTxt, $"{total} {Loc.Get("gold_unit")}", true);
            if (_showcaseRoot != null && _showcaseRoot.activeSelf) RefreshShowcase();
        }

        public void RefreshAllLocalizedText()
        {
            // Loading bar header
            if (_loadingBrandTxt != null) AkaneUiKit.SetSmartText(_loadingBrandTxt, Loc.Get("brand_line"), true);
            if (_loadingSkipTxt != null) AkaneUiKit.SetSmartText(_loadingSkipTxt, Loc.Get("tap_skip"), true);

            // Main Menu (no hardcoded leading spaces — CyberButton uses leftTextPad!)
            if (_menuLocTxt != null) AkaneUiKit.SetSmartText(_menuLocTxt, Loc.Get("city"), true);
            if (_menuTitleTxt != null) AkaneUiKit.SetSmartText(_menuTitleTxt, Loc.Get("title"), true);
            if (_menuPlayTxt != null) AkaneUiKit.SetSmartText(_menuPlayTxt, Loc.Get("play"), true);
            if (_menuGearTxt != null) AkaneUiKit.SetSmartText(_menuGearTxt, Loc.Get("arsenal"), true);
            if (_menuShopTxt != null) AkaneUiKit.SetSmartText(_menuShopTxt, Loc.Get("gold_shop"), true);
            if (_menuHowTxt != null) AkaneUiKit.SetSmartText(_menuHowTxt, Loc.Get("controls"), true);
            if (_menuSetTxt != null) AkaneUiKit.SetSmartText(_menuSetTxt, Loc.Get("settings"), true);
            if (_menuLangTxt != null) AkaneUiKit.SetSmartText(_menuLangTxt, Loc.Get("lang_btn"), true);
            RefreshMenuStats();

            // Pause
            if (_pauseHdrTxt != null) AkaneUiKit.SetSmartText(_pauseHdrTxt, Loc.Get("paused"), true);
            if (_pauseResTxt != null) AkaneUiKit.SetSmartText(_pauseResTxt, Loc.Get("resume"), true);
            if (_pauseHtpTxt != null) AkaneUiKit.SetSmartText(_pauseHtpTxt, Loc.Get("controls"), true);
            if (_pauseSetTxt != null) AkaneUiKit.SetSmartText(_pauseSetTxt, Loc.Get("settings"), true);
            if (_pauseRetTxt != null) AkaneUiKit.SetSmartText(_pauseRetTxt, Loc.Get("restart"), true);
            if (_pauseMenuTxt != null) AkaneUiKit.SetSmartText(_pauseMenuTxt, Loc.Get("main_menu"), true);

            // Death
            if (_deathHdrTxt != null) AkaneUiKit.SetSmartText(_deathHdrTxt, Loc.Get("fallen"), true);
            if (_deathRetryTxt != null) AkaneUiKit.SetSmartText(_deathRetryTxt, Loc.Get("retry_space"), true);
            if (_deathGearTxt != null) AkaneUiKit.SetSmartText(_deathGearTxt, Loc.Get("arsenal"), true);
            if (_deathShopTxt != null) AkaneUiKit.SetSmartText(_deathShopTxt, Loc.Get("gold_shop"), true);
            if (_deathMenuTxt != null) AkaneUiKit.SetSmartText(_deathMenuTxt, Loc.Get("main_menu"), true);
            RefreshDeathButtons();

            // Showcase & Modal
            if (_modalCloseTxt != null) AkaneUiKit.SetSmartText(_modalCloseTxt, Loc.Get("close"), true);
            if (_showcaseHdrTxt != null) AkaneUiKit.SetSmartText(_showcaseHdrTxt, Loc.Get("ars_hdr"), true);
            if (_showcasePlusGoldTxt != null) AkaneUiKit.SetSmartText(_showcasePlusGoldTxt, Loc.Get("plus_gold"), true);
            if (_showcaseCloseTxt != null) AkaneUiKit.SetSmartText(_showcaseCloseTxt, Loc.Get("close"), true);
            for (int c = 0; c < 3; c++)
                if (_catTabTxts[c] != null) AkaneUiKit.SetSmartText(_catTabTxts[c], Loc.Get($"tab_{c}"), true);
            for (int s = 0; s < 3; s++)
                if (_statLabels[s] != null) AkaneUiKit.SetSmartText(_statLabels[s], Loc.Get($"stat_{s}"), true);

            if (_showcaseRoot != null && _showcaseRoot.activeSelf) RefreshShowcase();
        }

        private GameObject DimOverlay(string name)
        {
            var rt = AkaneUiKit.Rect(name, _canvasRoot);
            AkaneUiKit.Stretch(rt);
            // Full-screen bleed scrim extends past SafeAreaRoot so notches/Home Indicator are cleanly dimmed
            var bleedRt = AkaneUiKit.Rect("BleedScrim", rt);
            AkaneUiKit.Stretch(bleedRt, -400f);
            var img = bleedRt.gameObject.AddComponent<Image>();
            img.color = new Color(0.02f, 0.015f, 0.03f, 0.88f);
            img.raycastTarget = true;
            rt.gameObject.SetActive(false);
            return rt.gameObject;
        }

        private static Image AddBadgeIcon(Transform parent, Sprite sprite, Color col, Vector2 minA, Vector2 maxA)
        {
            var rt = AkaneUiKit.Rect("Ico", parent);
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
            var rt = AkaneUiKit.Rect("LoadingSplash", _canvasRoot);
            AkaneUiKit.Stretch(rt);
            _loadingRoot = rt.gameObject;
            _loadingCg = _loadingRoot.AddComponent<CanvasGroup>();
            _loadingCg.blocksRaycasts = true;

            var atmosRt = AkaneUiKit.Rect("AtmosBleed", rt);
            AkaneUiKit.Stretch(atmosRt, -400f);
            var atmos = atmosRt.gameObject.AddComponent<Image>();
            atmos.color = new Color(0.03f, 0.02f, 0.015f, 0.24f);
            atmos.raycastTarget = true;

            var topBar = AkaneUiKit.Rect("TopLetterbox", rt).gameObject.AddComponent<Image>();
            topBar.rectTransform.anchorMin = new Vector2(0f, 0.85f); topBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topBar.rectTransform.offsetMin = Vector2.zero; topBar.rectTransform.offsetMax = Vector2.zero;
            topBar.color = Color.clear;
            topBar.raycastTarget = false;

            var topBleed = AkaneUiKit.Rect("TopBleed", topBar.transform).gameObject.AddComponent<Image>();
            topBleed.rectTransform.anchorMin = Vector2.zero; topBleed.rectTransform.anchorMax = Vector2.one;
            topBleed.rectTransform.offsetMin = new Vector2(-400f, 0f); topBleed.rectTransform.offsetMax = new Vector2(400f, 200f);
            topBleed.color = new Color(0.02f, 0.016f, 0.018f, 0.96f);
            topBleed.raycastTarget = false;

            var topLine = AkaneUiKit.Rect("TopTrim", topBar.transform).gameObject.AddComponent<Image>();
            topLine.rectTransform.anchorMin = new Vector2(0f, 0f); topLine.rectTransform.anchorMax = new Vector2(1f, 0.025f);
            topLine.rectTransform.offsetMin = new Vector2(-400f, 0f); topLine.rectTransform.offsetMax = new Vector2(400f, 0f);
            topLine.color = new Color(0.88f, 0.54f, 0.14f, 0.72f);
            topLine.raycastTarget = false;

            _loadingBrandTxt = AkaneUiKit.Text("LBrand", topBar.transform, Loc.Get("brand_line"), 26, new Color(0.95f, 0.72f, 0.28f, 1f), TextAnchor.MiddleLeft, true);
            _loadingBrandTxt.rectTransform.anchorMin = new Vector2(0.05f, 0.15f); _loadingBrandTxt.rectTransform.anchorMax = new Vector2(0.70f, 0.85f);
            _loadingBrandTxt.rectTransform.offsetMin = Vector2.zero; _loadingBrandTxt.rectTransform.offsetMax = Vector2.zero;

            _loadingSkipTxt = AkaneUiKit.Text("LSkip", topBar.transform, Loc.Get("tap_skip"), 18, new Color(0.78f, 0.66f, 0.48f, 0.85f), TextAnchor.MiddleRight, true);
            _loadingSkipTxt.rectTransform.anchorMin = new Vector2(0.68f, 0.15f); _loadingSkipTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.85f);
            _loadingSkipTxt.rectTransform.offsetMin = Vector2.zero; _loadingSkipTxt.rectTransform.offsetMax = Vector2.zero;

            var bottomScrim = AkaneUiKit.Rect("BScrim", rt).gameObject.AddComponent<Image>();
            bottomScrim.rectTransform.anchorMin = new Vector2(0f, 0f); bottomScrim.rectTransform.anchorMax = new Vector2(1f, 0.25f);
            bottomScrim.rectTransform.offsetMin = Vector2.zero; bottomScrim.rectTransform.offsetMax = Vector2.zero;
            bottomScrim.color = Color.clear;
            bottomScrim.raycastTarget = false;

            var botBleed = AkaneUiKit.Rect("BotBleed", bottomScrim.transform).gameObject.AddComponent<Image>();
            botBleed.rectTransform.anchorMin = Vector2.zero; botBleed.rectTransform.anchorMax = Vector2.one;
            botBleed.rectTransform.offsetMin = new Vector2(-400f, -200f); botBleed.rectTransform.offsetMax = new Vector2(400f, 0f);
            botBleed.color = new Color(0.02f, 0.016f, 0.018f, 0.96f);
            botBleed.raycastTarget = false;

            var botLine = AkaneUiKit.Rect("BotTrim", bottomScrim.transform).gameObject.AddComponent<Image>();
            botLine.rectTransform.anchorMin = new Vector2(0f, 0.985f); botLine.rectTransform.anchorMax = new Vector2(1f, 1f);
            botLine.rectTransform.offsetMin = new Vector2(-400f, 0f); botLine.rectTransform.offsetMax = new Vector2(400f, 0f);
            botLine.color = new Color(0.88f, 0.54f, 0.14f, 0.72f);
            botLine.raycastTarget = false;

            _loadingTitleTxt = AkaneUiKit.Text("LT", bottomScrim.transform, Loc.Get("load_boot"), 30, Color.white, TextAnchor.MiddleCenter, true);
            _loadingTitleTxt.resizeTextForBestFit = true; _loadingTitleTxt.resizeTextMinSize = 18; _loadingTitleTxt.resizeTextMaxSize = 30;
            AkaneUiKit.AddShadow(_loadingTitleTxt, AkaneConfig.CyberPurple, 2f, -2f);
            _loadingTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.56f); _loadingTitleTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.92f);
            _loadingTitleTxt.rectTransform.offsetMin = Vector2.zero; _loadingTitleTxt.rectTransform.offsetMax = Vector2.zero;

            var barBg = AkaneUiKit.SlantedBar("LBarBg", bottomScrim.transform, new Color(0.06f, 0.04f, 0.10f, 0.95f), AkaneConfig.AcidGreen);
            barBg.rectTransform.anchorMin = new Vector2(0.18f, 0.34f); barBg.rectTransform.anchorMax = new Vector2(0.82f, 0.52f);
            barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

            var fRt = AkaneUiKit.Rect("LF", barBg.transform);
            AkaneUiKit.Stretch(fRt, 3f);
            _loadingBarFill = fRt.gameObject.AddComponent<Image>();
            _loadingBarFill.sprite = CyberArt.SlantFill;
            _loadingBarFill.type = Image.Type.Filled; _loadingBarFill.fillMethod = Image.FillMethod.Horizontal;
            _loadingBarFill.color = AkaneConfig.CyberPurple;
            _loadingBarFill.fillAmount = 0f;
            _loadingBarFill.raycastTarget = false;

            _loadingTipTxt = AkaneUiKit.Text("LTip", bottomScrim.transform, Loc.RandomLoadingTip(), 18, new Color(0.86f, 0.94f, 0.88f, 1f), TextAnchor.MiddleCenter, false);
            _loadingTipTxt.resizeTextForBestFit = true; _loadingTipTxt.resizeTextMinSize = 12; _loadingTipTxt.resizeTextMaxSize = 18;
            _loadingTipTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.06f); _loadingTipTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.30f);
            _loadingTipTxt.rectTransform.offsetMin = Vector2.zero; _loadingTipTxt.rectTransform.offsetMax = Vector2.zero;
        }

        private IEnumerator PlayLoadingSplash()
        {
            if (_loadingRoot == null) yield break;
            _isLoadingTransition = true;
            AkaneCamera.Instance?.SetCinematicLoadingView(true);
            _loadingRoot.transform.SetAsLastSibling();
            _loadingRoot.SetActive(true);
            _loadingCg.alpha = 1f;
            AkaneUiKit.SetSmartText(_loadingTitleTxt, Loc.Get("load_boot"), true);
            AkaneUiKit.SetSmartText(_loadingTipTxt, Loc.RandomLoadingTip(), false);

            // Live mini in-game opening animation: hero performs a neon katana flourish on the rainy Paris street!
            AkanePlayer.Instance?.PlayOpeningFlourish();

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
            AkaneCamera.Instance?.SetCinematicLoadingView(false);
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
            AkaneCamera.Instance?.SetCinematicLoadingView(true);
            _loadingRoot.transform.SetAsLastSibling();
            _loadingRoot.SetActive(true);
            _loadingCg.DOKill(false);
            _loadingCg.alpha = 0f;
            _loadingBarFill.fillAmount = 0f;
            AkaneUiKit.SetSmartText(_loadingTitleTxt, statusLabel, true);
            AkaneUiKit.SetSmartText(_loadingTipTxt, Loc.RandomLoadingTip(), false);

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
            AkaneCamera.Instance?.SetCinematicLoadingView(false);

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
            var rootRt = AkaneUiKit.Rect("MainMenu", _canvasRoot);
            AkaneUiKit.Stretch(rootRt);
            _menuRoot = rootRt.gameObject;

            // Left SafeArea bleed fill so notched / Dynamic Island iPhones never show an unshaded strip along the left edge
            var leftBleed = AkaneUiKit.Rect("LeftSafeBleed", rootRt).gameObject.AddComponent<Image>();
            leftBleed.rectTransform.anchorMin = new Vector2(0f, 0f); leftBleed.rectTransform.anchorMax = new Vector2(0f, 1f);
            leftBleed.rectTransform.offsetMin = new Vector2(-400f, -200f); leftBleed.rectTransform.offsetMax = new Vector2(2f, 200f);
            leftBleed.color = new Color(0.03f, 0.024f, 0.045f, 0.84f);
            leftBleed.raycastTarget = false;

            var sidePanel = AkaneUiKit.SharpPanel("LeftScrim", rootRt, new Color(0.03f, 0.024f, 0.045f, 0.84f), AkaneConfig.CyberPurple, false, true);
            sidePanel.rectTransform.anchorMin = new Vector2(0f, 0f); sidePanel.rectTransform.anchorMax = new Vector2(0.41f, 1f);
            sidePanel.rectTransform.offsetMin = new Vector2(0f, -200f); sidePanel.rectTransform.offsetMax = new Vector2(0f, 200f);

            _menuLocTxt = AkaneUiKit.Text("LocTop", sidePanel.transform, Loc.Get("city"), 19, AkaneConfig.AcidGreen, TextAnchor.MiddleLeft, true);
            _menuLocTxt.resizeTextForBestFit = true; _menuLocTxt.resizeTextMinSize = 12; _menuLocTxt.resizeTextMaxSize = 19;
            _menuLocTxt.verticalOverflow = VerticalWrapMode.Overflow;
            _menuLocTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.88f); _menuLocTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            _menuLocTxt.rectTransform.offsetMin = Vector2.zero; _menuLocTxt.rectTransform.offsetMax = Vector2.zero;

            _menuTitleTxt = AkaneUiKit.Text("Logo", sidePanel.transform, Loc.Get("title"), 58, Color.white, TextAnchor.MiddleLeft, true);
            _menuTitleTxt.resizeTextForBestFit = true; _menuTitleTxt.resizeTextMinSize = 26; _menuTitleTxt.resizeTextMaxSize = 58;
            _menuTitleTxt.verticalOverflow = VerticalWrapMode.Overflow;
            AkaneUiKit.AddShadow(_menuTitleTxt, AkaneConfig.CyberPurple, 4f, -3f);
            _menuTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.74f); _menuTitleTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.88f);
            _menuTitleTxt.rectTransform.offsetMin = Vector2.zero; _menuTitleTxt.rectTransform.offsetMax = Vector2.zero;

            var btnCol = AkaneUiKit.Rect("MenuBtns", sidePanel.transform);
            btnCol.anchorMin = new Vector2(0.06f, 0.19f); btnCol.anchorMax = new Vector2(0.93f, 0.71f);
            btnCol.offsetMin = Vector2.zero; btnCol.offsetMax = Vector2.zero;
            var vlg = btnCol.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = true;

            var bPlay = AkaneUiKit.CyberButton("PlayBtn", btnCol, "", AkaneConfig.NeonPink, () => AkaneGameManager.Instance?.StartRun(), 28, TextAnchor.MiddleLeft, 80f);
            _menuPlayTxt = bPlay.GetComponentInChildren<Text>();
            AddBadgeIcon(bPlay.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.03f, 0.16f), new Vector2(0.135f, 0.84f));

            var bGear = AkaneUiKit.CyberButton("GearBtn", btnCol, "", AkaneConfig.CyberPurple, OpenLoadout, 24, TextAnchor.MiddleLeft, 80f);
            _menuGearTxt = bGear.GetComponentInChildren<Text>();
            AddBadgeIcon(bGear.transform, CyberArt.ArtPistov, Color.white, new Vector2(0.03f, 0.16f), new Vector2(0.135f, 0.84f));

            var bShop = AkaneUiKit.CyberButton("ShopBtn", btnCol, "", AkaneConfig.AcidGreen, OpenGoldShop, 24, TextAnchor.MiddleLeft, 80f);
            _menuShopTxt = bShop.GetComponentInChildren<Text>();
            AddBadgeIcon(bShop.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            var bHow = AkaneUiKit.CyberButton("HowBtn", btnCol, "", AkaneConfig.NeonCyan, OpenHowToPlay, 23, TextAnchor.MiddleLeft, 80f);
            _menuHowTxt = bHow.GetComponentInChildren<Text>();
            AddBadgeIcon(bHow.transform, CyberArt.IconShield, AkaneConfig.NeonCyan, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            var bSet = AkaneUiKit.CyberButton("SetBtn", btnCol, "", new Color(0.84f, 0.86f, 0.94f), OpenSettings, 23, TextAnchor.MiddleLeft, 80f);
            _menuSetTxt = bSet.GetComponentInChildren<Text>();
            AddBadgeIcon(bSet.transform, CyberArt.IconNazar, Color.white, new Vector2(0.035f, 0.18f), new Vector2(0.13f, 0.82f));

            AddBadgeIcon(sidePanel.transform, CyberArt.IconSkull, AkaneConfig.NeonPink, new Vector2(0.06f, 0.05f), new Vector2(0.14f, 0.15f));
            _menuStatsTxt = AkaneUiKit.Text("Stats", sidePanel.transform, "", 18, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft, true);
            _menuStatsTxt.resizeTextForBestFit = true; _menuStatsTxt.resizeTextMinSize = 12; _menuStatsTxt.resizeTextMaxSize = 19;
            _menuStatsTxt.rectTransform.anchorMin = new Vector2(0.16f, 0.03f); _menuStatsTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.17f);
            _menuStatsTxt.rectTransform.offsetMin = Vector2.zero; _menuStatsTxt.rectTransform.offsetMax = Vector2.zero;

            // Top-Right Gold Wallet Pill (big & easy to tap on mobile!)
            var goldPill = AkaneUiKit.SharpPanel("MenuGoldPill", rootRt, new Color(0.06f, 0.04f, 0.08f, 0.90f), AkaneConfig.NeonGold, false, false);
            goldPill.rectTransform.anchorMin = new Vector2(0.68f, 0.87f); goldPill.rectTransform.anchorMax = new Vector2(0.97f, 0.96f);
            goldPill.rectTransform.offsetMin = Vector2.zero; goldPill.rectTransform.offsetMax = Vector2.zero;
            AddBadgeIcon(goldPill.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.05f, 0.14f), new Vector2(0.22f, 0.86f));
            _menuGoldTxt = AkaneUiKit.Text("MG", goldPill.transform, "", 23, AkaneConfig.NeonGold, TextAnchor.MiddleRight, true);
            _menuGoldTxt.resizeTextForBestFit = true; _menuGoldTxt.resizeTextMinSize = 14; _menuGoldTxt.resizeTextMaxSize = 24;
            _menuGoldTxt.rectTransform.anchorMin = new Vector2(0.22f, 0f); _menuGoldTxt.rectTransform.anchorMax = new Vector2(0.94f, 1f);
            _menuGoldTxt.rectTransform.offsetMin = Vector2.zero; _menuGoldTxt.rectTransform.offsetMax = Vector2.zero;
            var gpBtn = goldPill.gameObject.AddComponent<Button>();
            gpBtn.targetGraphic = goldPill;
            gpBtn.onClick.AddListener(OpenGoldShop);

            // Bottom-Right 1-Click Language Switcher (EN / TR / DE / 中文) — Mobile toggle removed!
            var langBtn = AkaneUiKit.CyberButton("LangQuick", rootRt, "", AkaneConfig.AcidGreen, () => Loc.CycleLanguage(), 22);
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
            var card = AkaneUiKit.SharpPanel("ShowcaseCard", _showcaseRoot.transform, new Color(0.04f, 0.03f, 0.06f, 0.98f), AkaneConfig.CyberPurple, true, true);
            card.rectTransform.anchorMin = new Vector2(0.025f, 0.03f); card.rectTransform.anchorMax = new Vector2(0.975f, 0.97f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;
            _showcaseCardTf = card.transform;

            _showcaseHdrTxt = AkaneUiKit.Text("SHdr", card.transform, "", 28, Color.white, TextAnchor.MiddleLeft, true);
            _showcaseHdrTxt.resizeTextForBestFit = true; _showcaseHdrTxt.resizeTextMinSize = 16; _showcaseHdrTxt.resizeTextMaxSize = 28;
            _showcaseHdrTxt.rectTransform.anchorMin = new Vector2(0.025f, 0.90f); _showcaseHdrTxt.rectTransform.anchorMax = new Vector2(0.55f, 0.985f);
            _showcaseHdrTxt.rectTransform.offsetMin = Vector2.zero; _showcaseHdrTxt.rectTransform.offsetMax = Vector2.zero;

            _showcaseGoldTxt = AkaneUiKit.Text("SGold", card.transform, "", 24, AkaneConfig.NeonGold, TextAnchor.MiddleRight, true);
            _showcaseGoldTxt.resizeTextForBestFit = true; _showcaseGoldTxt.resizeTextMinSize = 15; _showcaseGoldTxt.resizeTextMaxSize = 24;
            _showcaseGoldTxt.rectTransform.anchorMin = new Vector2(0.54f, 0.90f); _showcaseGoldTxt.rectTransform.anchorMax = new Vector2(0.78f, 0.985f);
            _showcaseGoldTxt.rectTransform.offsetMin = Vector2.zero; _showcaseGoldTxt.rectTransform.offsetMax = Vector2.zero;

            var plusGoldBtn = AkaneUiKit.CyberButton("PlusGold", card.transform, "", AkaneConfig.AcidGreen, OpenGoldShop, 20);
            _showcasePlusGoldTxt = plusGoldBtn.GetComponentInChildren<Text>();
            var pgr = plusGoldBtn.GetComponent<RectTransform>();
            pgr.anchorMin = new Vector2(0.80f, 0.905f); pgr.anchorMax = new Vector2(0.975f, 0.98f);
            pgr.offsetMin = Vector2.zero; pgr.offsetMax = Vector2.zero;

            var pedPanel = AkaneUiKit.SharpPanel("Pedestal", card.transform, new Color(0.06f, 0.045f, 0.095f, 0.96f), AkaneConfig.CyberPurple, false, false);
            pedPanel.rectTransform.anchorMin = new Vector2(0.025f, 0.135f); pedPanel.rectTransform.anchorMax = new Vector2(0.415f, 0.885f);
            pedPanel.rectTransform.offsetMin = Vector2.zero; pedPanel.rectTransform.offsetMax = Vector2.zero;

            _pedestalRingImg = AddBadgeIcon(pedPanel.transform, CyberArt.SpawnGateRing, new Color(0.68f, 0.30f, 0.98f, 0.48f), new Vector2(0.18f, 0.52f), new Vector2(0.82f, 0.94f));
            _pedestalRingRt = _pedestalRingImg.rectTransform;
            _pedestalArtImg = AddBadgeIcon(pedPanel.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.20f, 0.54f), new Vector2(0.80f, 0.92f));
            _pedestalArtRt = _pedestalArtImg.rectTransform;

            _showcaseStatus = AkaneUiKit.Text("St", pedPanel.transform, "", 19, AkaneConfig.AcidGreen, TextAnchor.MiddleCenter, true);
            _showcaseStatus.resizeTextForBestFit = true; _showcaseStatus.resizeTextMinSize = 13; _showcaseStatus.resizeTextMaxSize = 19;
            _showcaseStatus.rectTransform.anchorMin = new Vector2(0.04f, 0.44f); _showcaseStatus.rectTransform.anchorMax = new Vector2(0.96f, 0.51f);
            _showcaseStatus.rectTransform.offsetMin = Vector2.zero; _showcaseStatus.rectTransform.offsetMax = Vector2.zero;

            _showcaseTitle = AkaneUiKit.Text("Name", pedPanel.transform, "", 26, Color.white, TextAnchor.MiddleCenter, true);
            _showcaseTitle.resizeTextForBestFit = true; _showcaseTitle.resizeTextMinSize = 16; _showcaseTitle.resizeTextMaxSize = 26;
            _showcaseTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.36f); _showcaseTitle.rectTransform.anchorMax = new Vector2(0.96f, 0.44f);
            _showcaseTitle.rectTransform.offsetMin = Vector2.zero; _showcaseTitle.rectTransform.offsetMax = Vector2.zero;

            _showcaseTag = AkaneUiKit.Text("Tag", pedPanel.transform, "", 16, AkaneConfig.NeonGold, TextAnchor.MiddleCenter, true);
            _showcaseTag.resizeTextForBestFit = true; _showcaseTag.resizeTextMinSize = 11; _showcaseTag.resizeTextMaxSize = 16;
            _showcaseTag.rectTransform.anchorMin = new Vector2(0.04f, 0.305f); _showcaseTag.rectTransform.anchorMax = new Vector2(0.96f, 0.365f);
            _showcaseTag.rectTransform.offsetMin = Vector2.zero; _showcaseTag.rectTransform.offsetMax = Vector2.zero;

            for (int s = 0; s < 3; s++)
            {
                float y0 = 0.255f - s * 0.044f;
                var stLbl = AkaneUiKit.Text($"SL_{s}", pedPanel.transform, "", 14, new Color(0.86f, 0.88f, 0.94f), TextAnchor.MiddleLeft, true);
                stLbl.resizeTextForBestFit = true; stLbl.resizeTextMinSize = 10; stLbl.resizeTextMaxSize = 14;
                stLbl.rectTransform.anchorMin = new Vector2(0.05f, y0); stLbl.rectTransform.anchorMax = new Vector2(0.32f, y0 + 0.038f);
                stLbl.rectTransform.offsetMin = Vector2.zero; stLbl.rectTransform.offsetMax = Vector2.zero;
                _statLabels[s] = stLbl;

                var barBg = AkaneUiKit.SlantedBar($"SB_{s}", pedPanel.transform, new Color(0.08f, 0.08f, 0.14f, 0.9f), new Color(1, 1, 1, 0.20f));
                barBg.rectTransform.anchorMin = new Vector2(0.34f, y0 + 0.004f); barBg.rectTransform.anchorMax = new Vector2(0.95f, y0 + 0.034f);
                barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

                var fill = AkaneUiKit.Rect("F", barBg.transform).gameObject.AddComponent<Image>();
                AkaneUiKit.Stretch(fill.rectTransform, 2f);
                fill.sprite = CyberArt.SlantFill;
                fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal;
                fill.color = AkaneConfig.AcidGreen;
                fill.raycastTarget = false;
                _statFills[s] = fill;
            }

            _showcaseEquipBtn = AkaneUiKit.CyberButton("EquipBtn", pedPanel.transform, "", AkaneConfig.AcidGreen, OnClickEquipOrBuy, 20);
            _showcaseEquipTxt = _showcaseEquipBtn.GetComponentInChildren<Text>();
            var eqr = _showcaseEquipBtn.GetComponent<RectTransform>();
            eqr.anchorMin = new Vector2(0.05f, 0.098f); eqr.anchorMax = new Vector2(0.95f, 0.168f);
            eqr.offsetMin = Vector2.zero; eqr.offsetMax = Vector2.zero;

            _showcaseUpgradeBtn = AkaneUiKit.CyberButton("UpgBtn", pedPanel.transform, "", AkaneConfig.NeonGold, OnClickUpgradeItem, 19);
            _showcaseUpgradeTxt = _showcaseUpgradeBtn.GetComponentInChildren<Text>();
            var upr = _showcaseUpgradeBtn.GetComponent<RectTransform>();
            upr.anchorMin = new Vector2(0.05f, 0.015f); upr.anchorMax = new Vector2(0.95f, 0.086f);
            upr.offsetMin = Vector2.zero; upr.offsetMax = Vector2.zero;

            var tabRow = AkaneUiKit.Rect("CatTabs", card.transform);
            tabRow.anchorMin = new Vector2(0.435f, 0.81f); tabRow.anchorMax = new Vector2(0.975f, 0.885f);
            tabRow.offsetMin = Vector2.zero; tabRow.offsetMax = Vector2.zero;
            var thlg = tabRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            thlg.spacing = 10f; thlg.childControlWidth = true; thlg.childControlHeight = true;
            thlg.childForceExpandWidth = true; thlg.childForceExpandHeight = true;

            Color[] tabCols = { AkaneConfig.NeonPink, AkaneConfig.CyberPurple, AkaneConfig.AcidGreen };
            for (int c = 0; c < 3; c++)
            {
                int capC = c;
                var tb = AkaneUiKit.CyberButton($"Tab_{c}", tabRow, "", tabCols[c], () =>
                {
                    _selCat = capC;
                    _selIdx = GetEquippedIdx(capC);
                    RefreshShowcase();
                }, 18);
                _catTabBgs[c] = tb.GetComponent<Image>();
                _catTabTxts[c] = tb.GetComponentInChildren<Text>();
            }

            var gridBox = AkaneUiKit.Rect("Grid3x3", card.transform);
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
                var tile = AkaneUiKit.SharpPanel($"ItemTile_{idx}", gridBox, new Color(0.06f, 0.055f, 0.10f, 0.95f), AkaneConfig.CyberPurple, true, false);
                tile.rectTransform.anchorMin = new Vector2(xMin, yMin); tile.rectTransform.anchorMax = new Vector2(xMax, yMax);
                tile.rectTransform.offsetMin = Vector2.zero; tile.rectTransform.offsetMax = Vector2.zero;

                _gridBorders[idx] = tile.transform.Find("Border")?.GetComponent<Image>();
                _gridIcons[idx] = AddBadgeIcon(tile.transform, CyberArt.ArtYatagan, Color.white, new Vector2(0.16f, 0.36f), new Vector2(0.84f, 0.94f));

                var nm = AkaneUiKit.Text("Nm", tile.transform, "", 15, Color.white, TextAnchor.MiddleCenter, true);
                nm.resizeTextForBestFit = true; nm.resizeTextMinSize = 10; nm.resizeTextMaxSize = 15;
                nm.rectTransform.anchorMin = new Vector2(0.03f, 0.18f); nm.rectTransform.anchorMax = new Vector2(0.97f, 0.36f);
                nm.rectTransform.offsetMin = Vector2.zero; nm.rectTransform.offsetMax = Vector2.zero;
                _gridNames[idx] = nm;

                var bd = AkaneUiKit.Text("Bd", tile.transform, "", 14, AkaneConfig.NeonGold, TextAnchor.MiddleCenter, true);
                bd.resizeTextForBestFit = true; bd.resizeTextMinSize = 10; bd.resizeTextMaxSize = 14;
                bd.rectTransform.anchorMin = new Vector2(0.03f, 0.02f); bd.rectTransform.anchorMax = new Vector2(0.97f, 0.18f);
                bd.rectTransform.offsetMin = Vector2.zero; bd.rectTransform.offsetMax = Vector2.zero;
                _gridBadges[idx] = bd;

                var btn = tile.gameObject.AddComponent<Button>();
                btn.targetGraphic = tile;
                btn.onClick.AddListener(() =>
                {
                    AkaneAudio.Instance?.PlayUiClick();
                    _selIdx = capIdx;
                    RefreshShowcase();
                });
            }

            var closeBtn = AkaneUiKit.CyberButton("CloseShow", card.transform, "", AkaneConfig.NeonPink, CloseModal, 24);
            _showcaseCloseTxt = closeBtn.GetComponentInChildren<Text>();
            var cr = closeBtn.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.34f, 0.02f); cr.anchorMax = new Vector2(0.66f, 0.11f);
            cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero;
        }

        private static GearDef[] GetCatDefs(int cat) => cat == 0 ? AkaneConfig.Katanas : (cat == 1 ? AkaneConfig.Guns : AkaneConfig.Chips);
        private static int GetEquippedIdx(int cat) => cat == 0 ? AkaneSave.Data.EquippedKatana : (cat == 1 ? AkaneSave.Data.EquippedGun : AkaneSave.Data.EquippedChip);

        private void RefreshShowcase()
        {
            int gold = AkaneSave.Data.Gold;
            AkaneUiKit.SetSmartText(_showcaseGoldTxt, $"{gold} {Loc.Get("gold_unit")}", true);

            for (int c = 0; c < 3; c++)
                if (_catTabBgs[c] != null)
                    _catTabBgs[c].color = c == _selCat ? new Color(0.24f, 0.16f, 0.08f, 0.98f) : new Color(0.06f, 0.05f, 0.08f, 0.85f);

            var defs = GetCatDefs(_selCat);
            int eq = GetEquippedIdx(_selCat);
            for (int i = 0; i < 9; i++)
            {
                int lvl = AkaneSave.GetItemLevel(_selCat, i);
                bool owned = lvl >= 1;
                bool isEq = (eq == i);
                bool isSel = (_selIdx == i);

                _gridIcons[i].sprite = CyberArt.GetUpgradeArtwork(_selCat, i);
                _gridIcons[i].color = owned ? Color.white : new Color(0.45f, 0.45f, 0.50f, 0.82f);
                if (_gridBorders[i] != null)
                    _gridBorders[i].color = isSel ? Color.white : (isEq ? AkaneConfig.AcidGreen : (owned ? defs[i].Accent : new Color(1, 1, 1, 0.16f)));
                AkaneUiKit.SetSmartText(_gridNames[i], Loc.ItemName(_selCat, i), true);
                _gridNames[i].color = owned ? Color.white : new Color(0.70f, 0.70f, 0.75f);

                string badge = isEq ? $"{Loc.Get("equipped")} LV.{lvl}" : (owned ? $"{Loc.Get("owned")} LV.{lvl}" : $"{defs[i].PriceGold} G");
                AkaneUiKit.SetSmartText(_gridBadges[i], badge, true);
                _gridBadges[i].color = isEq ? AkaneConfig.AcidGreen : (owned ? AkaneConfig.NeonCyan : (gold >= defs[i].PriceGold ? AkaneConfig.NeonGold : new Color(0.85f, 0.42f, 0.35f)));
            }

            var sel = defs[Mathf.Clamp(_selIdx, 0, defs.Length - 1)];
            int curLvl = AkaneSave.GetItemLevel(_selCat, _selIdx);
            bool isOwned = curLvl >= 1;
            bool equipped = eq == _selIdx;

            _pedestalArtImg.sprite = CyberArt.GetUpgradeArtwork(_selCat, _selIdx);
            _pedestalArtImg.color = isOwned ? Color.white : new Color(0.48f, 0.48f, 0.54f, 0.85f);
            _pedestalRingImg.color = new Color(sel.Accent.r, sel.Accent.g, sel.Accent.b, isOwned ? 0.52f : 0.16f);

            AkaneUiKit.SetSmartText(_showcaseTitle, Loc.ItemName(_selCat, _selIdx), true);
            _showcaseTitle.color = sel.Accent;
            AkaneUiKit.SetSmartText(_showcaseTag, Loc.ItemTag(_selCat, _selIdx), true);

            string stText = isOwned
                ? $"LV.{curLvl} / {AkaneConfig.MaxItemLevel}" + (equipped ? $"  [{Loc.Get("equipped")}]" : "")
                : $"{sel.PriceGold} {Loc.Get("gold_unit")}";
            AkaneUiKit.SetSmartText(_showcaseStatus, stText, true);
            _showcaseStatus.color = isOwned ? AkaneConfig.AcidGreen : AkaneConfig.NeonGold;

            float lvlBonus = isOwned ? (curLvl - 1) * 0.06f : 0f;
            _statFills[0].fillAmount = Mathf.Clamp01(sel.Stat1 + lvlBonus); _statFills[0].color = sel.Accent;
            _statFills[1].fillAmount = Mathf.Clamp01(sel.Stat2 + lvlBonus); _statFills[1].color = AkaneConfig.NeonCyan;
            _statFills[2].fillAmount = Mathf.Clamp01(sel.Stat3 + lvlBonus); _statFills[2].color = AkaneConfig.NeonGold;

            if (!isOwned)
            {
                _showcaseEquipBtn.interactable = true;
                bool canAfford = gold >= sel.PriceGold;
                AkaneUiKit.SetSmartText(_showcaseEquipTxt, canAfford ? Loc.Format("buy_gold", sel.PriceGold) : Loc.Format("need_gold", sel.PriceGold), true);
                _showcaseUpgradeBtn.gameObject.SetActive(false);
            }
            else
            {
                _showcaseEquipBtn.interactable = !equipped;
                AkaneUiKit.SetSmartText(_showcaseEquipTxt, equipped ? Loc.Get("equipped") : Loc.Get("equip"), true);

                _showcaseUpgradeBtn.gameObject.SetActive(true);
                if (curLvl >= AkaneConfig.MaxItemLevel)
                {
                    _showcaseUpgradeBtn.interactable = false;
                    AkaneUiKit.SetSmartText(_showcaseUpgradeTxt, Loc.Get("upg_max"), true);
                }
                else
                {
                    int upgCost = AkaneConfig.GetUpgradeCost(sel, curLvl);
                    _showcaseUpgradeBtn.interactable = true;
                    AkaneUiKit.SetSmartText(_showcaseUpgradeTxt, Loc.Format("upg_btn", curLvl + 1, upgCost), true);
                }
            }
        }

        private void OnClickEquipOrBuy()
        {
            var sel = GetCatDefs(_selCat)[_selIdx];
            if (!AkaneSave.IsItemOwned(_selCat, _selIdx))
            {
                if (!AkaneSave.SpendGold(sel.PriceGold)) { OpenGoldShop(); return; }
                AkaneSave.SetItemLevel(_selCat, _selIdx, 1);
                AkaneAudio.Instance?.PlayUpgradeBuy();
            }

            if (_selCat == 0) { AkaneSave.Data.EquippedKatana = _selIdx; AkanePlayer.Instance?.ApplyLoadoutVisuals(); }
            else if (_selCat == 1) AkaneSave.Data.EquippedGun = _selIdx;
            else AkaneSave.Data.EquippedChip = _selIdx;
            AkaneSave.Save();
            RefreshShowcase();
        }

        private void OnClickUpgradeItem()
        {
            var sel = GetCatDefs(_selCat)[_selIdx];
            int curLvl = AkaneSave.GetItemLevel(_selCat, _selIdx);
            if (curLvl < 1 || curLvl >= AkaneConfig.MaxItemLevel) return;

            int cost = AkaneConfig.GetUpgradeCost(sel, curLvl);
            if (!AkaneSave.SpendGold(cost)) { OpenGoldShop(); return; }
            AkaneSave.SetItemLevel(_selCat, _selIdx, curLvl + 1);
            AkaneAudio.Instance?.PlayUpgradeBuy();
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
            string adStatus = AkaneSave.Data.AdFreeUnlocked ? Loc.Get("ad_free") : $"{AkaneSave.Data.Gold} {Loc.Get("gold_unit")}";
            PrepareModal(Loc.Get("gold_shop"), adStatus);

            var adCard = AkaneUiKit.SharpPanel("FreeGoldAd", _modalContent, new Color(0.08f, 0.06f, 0.03f, 0.94f), AkaneConfig.NeonGold, false, true);
            AkaneUiKit.SetHeight(adCard.gameObject, 102f);
            AddBadgeIcon(adCard.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.02f, 0.16f), new Vector2(0.11f, 0.84f));

            var at = AkaneUiKit.Text("AT", adCard.transform, Loc.Format("shop_ad_t", MonetizationManager.RewardedShopGold), 22, AkaneConfig.NeonGold, TextAnchor.MiddleLeft, true);
            at.resizeTextForBestFit = true; at.resizeTextMinSize = 14; at.resizeTextMaxSize = 22;
            at.rectTransform.anchorMin = new Vector2(0.13f, 0.52f); at.rectTransform.anchorMax = new Vector2(0.70f, 0.90f);
            at.rectTransform.offsetMin = Vector2.zero; at.rectTransform.offsetMax = Vector2.zero;

            var adDesc = AkaneUiKit.Text("AD", adCard.transform, Loc.Get("shop_ad_d"), 17, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft);
            adDesc.resizeTextForBestFit = true; adDesc.resizeTextMinSize = 12; adDesc.resizeTextMaxSize = 17;
            adDesc.rectTransform.anchorMin = new Vector2(0.13f, 0.10f); adDesc.rectTransform.anchorMax = new Vector2(0.70f, 0.52f);
            adDesc.rectTransform.offsetMin = Vector2.zero; adDesc.rectTransform.offsetMax = Vector2.zero;

            bool canAd = MonetizationManager.Instance == null || MonetizationManager.Instance.CanWatchShopGoldAd;
            var watchBtn = AkaneUiKit.CyberButton("WatchAdBtn", adCard.transform, Loc.Get(canAd ? "shop_watch" : "shop_wait"), AkaneConfig.AcidGreen, () =>
            {
                MonetizationManager.Instance?.WatchShopGoldAd(
                    () => { OpenGoldShop(); RefreshMenuStats(); },
                    msg => { if (_modalSub != null && !string.IsNullOrEmpty(msg)) AkaneUiKit.SetSmartText(_modalSub, msg, true); });
            }, 20);
            watchBtn.interactable = canAd;
            var wbr = watchBtn.GetComponent<RectTransform>();
            wbr.anchorMin = new Vector2(0.72f, 0.16f); wbr.anchorMax = new Vector2(0.97f, 0.84f);
            wbr.offsetMin = Vector2.zero; wbr.offsetMax = Vector2.zero;

            if (MonetizationManager.IapEnabled)
            {
                for (int i = 0; i < AkaneConfig.GoldPacks.Length; i++)
                {
                    var pack = AkaneConfig.GoldPacks[i];
                    var row = AkaneUiKit.SharpPanel($"Pack_{i}", _modalContent, new Color(0.06f, 0.05f, 0.09f, 0.96f), pack.Accent, false, true);
                    AkaneUiKit.SetHeight(row.gameObject, 102f);
                    AddBadgeIcon(row.transform, CyberArt.GoldCoin, Color.white, new Vector2(0.02f, 0.16f), new Vector2(0.11f, 0.84f));

                    var pt = AkaneUiKit.Text("PT", row.transform, $"{pack.GoldAmount} {Loc.Get("gold_unit")}  —  {Loc.PackTitle(i)}", 22, pack.Accent, TextAnchor.MiddleLeft, true);
                    pt.resizeTextForBestFit = true; pt.resizeTextMinSize = 14; pt.resizeTextMaxSize = 22;
                    pt.rectTransform.anchorMin = new Vector2(0.13f, 0.50f); pt.rectTransform.anchorMax = new Vector2(0.70f, 0.90f);
                    pt.rectTransform.offsetMin = Vector2.zero; pt.rectTransform.offsetMax = Vector2.zero;

                    var ps = AkaneUiKit.Text("PS", row.transform, $"{Loc.PackBadge(i)}  •  {Loc.Get("pack_noads")}", 16, new Color(0.88f, 0.88f, 0.94f), TextAnchor.MiddleLeft);
                    ps.resizeTextForBestFit = true; ps.resizeTextMinSize = 12; ps.resizeTextMaxSize = 17;
                    ps.rectTransform.anchorMin = new Vector2(0.13f, 0.10f); ps.rectTransform.anchorMax = new Vector2(0.70f, 0.50f);
                    ps.rectTransform.offsetMin = Vector2.zero; ps.rectTransform.offsetMax = Vector2.zero;

                    string fallbackPrice = Loc.Current == GameLanguage.Turkish ? pack.PriceLabel : (i == 0 ? "$0.99" : (i == 1 ? "$2.99" : (i == 2 ? "$6.99" : "$14.99")));
                    string priceStr = MonetizationManager.Instance != null
                        ? MonetizationManager.Instance.GetLocalizedPrice(pack, fallbackPrice)
                        : fallbackPrice;
                    var buyBtn = AkaneUiKit.CyberButton($"Buy_{i}", row.transform, priceStr, pack.Accent, () =>
                    {
                        MonetizationManager.Instance?.PurchaseGoldPack(pack, p =>
                        {
                            RefreshMenuStats();
                            RefreshDeathButtons();
                            OpenGoldShop();
                        }, err =>
                        {
                            if (_modalSub != null && !string.IsNullOrEmpty(err))
                                AkaneUiKit.SetSmartText(_modalSub, err, true);
                        });
                    }, 22);
                    var bbr = buyBtn.GetComponent<RectTransform>();
                    bbr.anchorMin = new Vector2(0.72f, 0.16f); bbr.anchorMax = new Vector2(0.97f, 0.84f);
                    bbr.offsetMin = Vector2.zero; bbr.offsetMax = Vector2.zero;
                }

                // Apple App Store Guideline 3.1.1 Mandatory Restore Purchases Button
                var restoreBtn = AkaneUiKit.CyberButton("RestorePurchasesBtn", _modalContent, Loc.Get("iap_restore"), AkaneConfig.NeonCyan, () =>
                {
                    MonetizationManager.Instance?.RestorePurchases((ok, msg) =>
                    {
                        if (_modalSub != null) AkaneUiKit.SetSmartText(_modalSub, msg, true);
                        RefreshMenuStats();
                        RefreshDeathButtons();
                    });
                }, 20);
                AkaneUiKit.SetHeight(restoreBtn.gameObject, 64f);
            }
            else
            {
                // v1.0 AdMob-only fast launch: clean info card explaining how to earn gold in-game!
                AddGuideCard(CyberArt.GoldCoin, Loc.Get("htp_4_t"), AkaneConfig.NeonGold, Loc.Get("htp_4_d"));
            }

            AddLegalLinksRow(_modalContent);
            FinishModalScroll();
        }

        // =========================================================================
        // AD PREVIEW OVERLAY (EDITOR TEST SIMULATOR)
        // =========================================================================
        private void BuildAdPreviewOverlay()
        {
            _adRoot = DimOverlay("AdPreviewOverlay");
            var card = AkaneUiKit.SharpPanel("AdCard", _adRoot.transform, new Color(0.04f, 0.03f, 0.05f, 0.98f), AkaneConfig.NeonGold, true, true);
            card.rectTransform.anchorMin = new Vector2(0.22f, 0.24f); card.rectTransform.anchorMax = new Vector2(0.78f, 0.76f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            _adTitleTxt = AkaneUiKit.Text("AdT", card.transform, "AD", 26, AkaneConfig.NeonGold, TextAnchor.MiddleCenter, true);
            _adTitleTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.70f); _adTitleTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.92f);
            _adTitleTxt.rectTransform.offsetMin = Vector2.zero; _adTitleTxt.rectTransform.offsetMax = Vector2.zero;

            _adTimerTxt = AkaneUiKit.Text("AdS", card.transform, "", 22, Color.white, TextAnchor.MiddleCenter, true);
            _adTimerTxt.rectTransform.anchorMin = new Vector2(0.08f, 0.46f); _adTimerTxt.rectTransform.anchorMax = new Vector2(0.92f, 0.68f);
            _adTimerTxt.rectTransform.offsetMin = Vector2.zero; _adTimerTxt.rectTransform.offsetMax = Vector2.zero;

            var barBg = AkaneUiKit.SlantedBar("AdBarBg", card.transform, new Color(0.08f, 0.06f, 0.10f, 0.95f), AkaneConfig.NeonGold);
            barBg.rectTransform.anchorMin = new Vector2(0.14f, 0.30f); barBg.rectTransform.anchorMax = new Vector2(0.86f, 0.42f);
            barBg.rectTransform.offsetMin = Vector2.zero; barBg.rectTransform.offsetMax = Vector2.zero;

            var fRt = AkaneUiKit.Rect("AF", barBg.transform);
            AkaneUiKit.Stretch(fRt, 3f);
            _adBarFill = fRt.gameObject.AddComponent<Image>();
            _adBarFill.sprite = CyberArt.SlantFill;
            _adBarFill.type = Image.Type.Filled; _adBarFill.fillMethod = Image.FillMethod.Horizontal;
            _adBarFill.color = AkaneConfig.AcidGreen;
            _adBarFill.raycastTarget = false;

            _adCloseBtn = AkaneUiKit.CyberButton("AdClose", card.transform, "X", AkaneConfig.NeonPink, null, 22);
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
            AkaneUiKit.SetSmartText(_adTitleTxt, title, true);
            bool cancelled = false;
            _adCloseBtn.onClick.RemoveAllListeners();
            _adCloseBtn.onClick.AddListener(() => { cancelled = true; });
            AkaneUiKit.SetSmartText(_adCloseTxt, Loc.Get("close"), true);

            float t = 0f;
            while (t < durSec && !cancelled)
            {
                t += Time.unscaledDeltaTime;
                _adBarFill.fillAmount = Mathf.Clamp01(t / durSec);
                int rem = Mathf.CeilToInt(Mathf.Max(0f, durSec - t));
                AkaneUiKit.SetSmartText(_adTimerTxt, $"AdMob Preview — {rem}s", false);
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
                var d = AkaneSave.Data;
                AkaneUiKit.SetSmartText(_menuStatsTxt, $"BEST: {d.BestKills:D3}  |  x{d.BestCombo}\nTOTAL: {d.TotalKills}  |  BOSS: {d.BossesDefeated}", true);
            }
            if (_menuGoldTxt != null)
                AkaneUiKit.SetSmartText(_menuGoldTxt, $"{AkaneSave.Data.Gold} {Loc.Get("gold_unit")}", true);
        }

        private void BuildPauseOverlay()
        {
            _pauseRoot = DimOverlay("PauseOverlay");
            var card = AkaneUiKit.SharpPanel("PauseCard", _pauseRoot.transform, new Color(0.05f, 0.04f, 0.07f, 0.96f), AkaneConfig.NeonGold, true, true);
            card.rectTransform.anchorMin = new Vector2(0.30f, 0.18f); card.rectTransform.anchorMax = new Vector2(0.70f, 0.82f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            _pauseHdrTxt = AkaneUiKit.Text("Hdr", card.transform, "", 38, Color.white, TextAnchor.MiddleCenter, true);
            _pauseHdrTxt.rectTransform.anchorMin = new Vector2(0, 0.78f); _pauseHdrTxt.rectTransform.anchorMax = new Vector2(1, 0.95f);
            _pauseHdrTxt.rectTransform.offsetMin = Vector2.zero; _pauseHdrTxt.rectTransform.offsetMax = Vector2.zero;

            var col = AkaneUiKit.Rect("Col", card.transform);
            col.anchorMin = new Vector2(0.10f, 0.08f); col.anchorMax = new Vector2(0.90f, 0.74f);
            col.offsetMin = Vector2.zero; col.offsetMax = Vector2.zero;
            var vlg = col.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f; vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = true;

            _pauseResTxt = AkaneUiKit.CyberButton("Res", col, "", AkaneConfig.NeonCyan, () => AkaneGameManager.Instance?.SetPaused(false), 28).GetComponentInChildren<Text>();
            _pauseHtpTxt = AkaneUiKit.CyberButton("Htp", col, "", AkaneConfig.NeonGold, OpenHowToPlay, 25).GetComponentInChildren<Text>();
            _pauseSetTxt = AkaneUiKit.CyberButton("Set", col, "", new Color(0.84f, 0.86f, 0.94f), OpenSettings, 25).GetComponentInChildren<Text>();
            _pauseRetTxt = AkaneUiKit.CyberButton("Ret", col, "", AkaneConfig.NeonPink, () => AkaneGameManager.Instance?.StartRun(), 25).GetComponentInChildren<Text>();
            _pauseMenuTxt = AkaneUiKit.CyberButton("Menu", col, "", AkaneConfig.BloodRed, () => AkaneGameManager.Instance?.EnterMenu(), 25).GetComponentInChildren<Text>();
        }

        private void BuildDeathOverlay()
        {
            _deathRoot = DimOverlay("DeathOverlay");
            var card = AkaneUiKit.SharpPanel("DeathCard", _deathRoot.transform, new Color(0.05f, 0.025f, 0.04f, 0.96f), AkaneConfig.NeonPink, true, true);
            card.rectTransform.anchorMin = new Vector2(0.18f, 0.10f); card.rectTransform.anchorMax = new Vector2(0.82f, 0.90f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;

            AddBadgeIcon(card.transform, CyberArt.IconSkull, AkaneConfig.NeonPink, new Vector2(0.14f, 0.82f), new Vector2(0.24f, 0.94f));
            _deathHdrTxt = AkaneUiKit.Text("Hdr", card.transform, "", 40, AkaneConfig.NeonPink, TextAnchor.MiddleCenter, true);
            _deathHdrTxt.rectTransform.anchorMin = new Vector2(0.18f, 0.81f); _deathHdrTxt.rectTransform.anchorMax = new Vector2(0.88f, 0.95f);
            _deathHdrTxt.rectTransform.offsetMin = Vector2.zero; _deathHdrTxt.rectTransform.offsetMax = Vector2.zero;

            _deathKillsTxt = AkaneUiKit.Text("DK", card.transform, "000 KILL", 72, Color.white, TextAnchor.MiddleCenter, true);
            AkaneUiKit.AddShadow(_deathKillsTxt, AkaneConfig.NeonPink, 4f, -4f);
            _deathKillsTxt.rectTransform.anchorMin = new Vector2(0.05f, 0.58f); _deathKillsTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.81f);
            _deathKillsTxt.rectTransform.offsetMin = Vector2.zero; _deathKillsTxt.rectTransform.offsetMax = Vector2.zero;

            _deathDetailsTxt = AkaneUiKit.Text("DD", card.transform, "", 21, new Color(0.92f, 0.88f, 0.82f), TextAnchor.MiddleCenter, true);
            _deathDetailsTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.45f); _deathDetailsTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.58f);
            _deathDetailsTxt.rectTransform.offsetMin = Vector2.zero; _deathDetailsTxt.rectTransform.offsetMax = Vector2.zero;

            var revRow = AkaneUiKit.Rect("ReviveRow", card.transform);
            revRow.anchorMin = new Vector2(0.06f, 0.31f); revRow.anchorMax = new Vector2(0.94f, 0.43f);
            revRow.offsetMin = Vector2.zero; revRow.offsetMax = Vector2.zero;
            var rhlg = revRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            rhlg.spacing = 14f; rhlg.childControlWidth = true; rhlg.childControlHeight = true;
            rhlg.childForceExpandWidth = true; rhlg.childForceExpandHeight = true;

            _reviveGoldBtn = AkaneUiKit.CyberButton("RevGold", revRow, "", AkaneConfig.NeonGold, () =>
            {
                var gm = AkaneGameManager.Instance;
                if (gm == null) return;
                if (gm.CanReviveWithGold) gm.TryReviveWithGold();
                else OpenGoldShop();
            }, 20);
            _reviveGoldTxt = _reviveGoldBtn.GetComponentInChildren<Text>();

            _reviveAdBtn = AkaneUiKit.CyberButton("RevAd", revRow, "", AkaneConfig.AcidGreen, () => AkaneGameManager.Instance?.TryReviveWithAd(), 20);
            _reviveAdTxt = _reviveAdBtn.GetComponentInChildren<Text>();

            var retryBtn = AkaneUiKit.CyberButton("Retry", card.transform, "", AkaneConfig.NeonPink, () => AkaneGameManager.Instance?.StartRun(), 26);
            _deathRetryTxt = retryBtn.GetComponentInChildren<Text>();
            var rr = retryBtn.GetComponent<RectTransform>();
            rr.anchorMin = new Vector2(0.06f, 0.17f); rr.anchorMax = new Vector2(0.94f, 0.28f);
            rr.offsetMin = Vector2.zero; rr.offsetMax = Vector2.zero;

            var row = AkaneUiKit.Rect("BotRow", card.transform);
            row.anchorMin = new Vector2(0.06f, 0.05f); row.anchorMax = new Vector2(0.94f, 0.145f);
            row.offsetMin = Vector2.zero; row.offsetMax = Vector2.zero;
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f; hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            _deathGearTxt = AkaneUiKit.CyberButton("DGear", row, "", AkaneConfig.NeonGold, OpenLoadout, 20).GetComponentInChildren<Text>();
            _deathShopTxt = AkaneUiKit.CyberButton("DShop", row, "", AkaneConfig.AcidGreen, OpenGoldShop, 20).GetComponentInChildren<Text>();
            _deathMenuTxt = AkaneUiKit.CyberButton("DMenu", row, "", AkaneConfig.NeonCyan, () => AkaneGameManager.Instance?.EnterMenu(), 20).GetComponentInChildren<Text>();
        }

        private void RefreshDeathButtons()
        {
            var gm = AkaneGameManager.Instance;
            if (gm == null || _reviveGoldBtn == null) return;

            bool maxUsed = gm.RevivesUsedThisRun >= 2;
            _reviveGoldBtn.interactable = !maxUsed;
            if (maxUsed) AkaneUiKit.SetSmartText(_reviveGoldTxt, Loc.Get("rev_max"), true);
            else if (gm.CanReviveWithGold) AkaneUiKit.SetSmartText(_reviveGoldTxt, Loc.Format("rev_gold", gm.GoldReviveCost), true);
            else AkaneUiKit.SetSmartText(_reviveGoldTxt, Loc.Format("rev_buy", gm.GoldReviveCost), true);

            _reviveAdBtn.interactable = gm.CanReviveWithAd;
            AkaneUiKit.SetSmartText(_reviveAdTxt, Loc.Get(gm.CanReviveWithAd ? "rev_ad" : "rev_ad_used"), true);
        }

        private void BuildScrollableModal()
        {
            _modalRoot = DimOverlay("ModalOverlay");
            var card = AkaneUiKit.SharpPanel("ModalCard", _modalRoot.transform, new Color(0.04f, 0.03f, 0.07f, 0.98f), AkaneConfig.CyberPurple, true, true);
            card.rectTransform.anchorMin = new Vector2(0.10f, 0.06f); card.rectTransform.anchorMax = new Vector2(0.90f, 0.94f);
            card.rectTransform.offsetMin = Vector2.zero; card.rectTransform.offsetMax = Vector2.zero;
            _modalCardTf = card.transform;

            _modalTitle = AkaneUiKit.Text("MT", card.transform, "", 30, Color.white, TextAnchor.MiddleLeft, true);
            _modalTitle.resizeTextForBestFit = true; _modalTitle.resizeTextMinSize = 16; _modalTitle.resizeTextMaxSize = 30;
            _modalTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.89f); _modalTitle.rectTransform.anchorMax = new Vector2(0.62f, 0.98f);
            _modalTitle.rectTransform.offsetMin = Vector2.zero; _modalTitle.rectTransform.offsetMax = Vector2.zero;

            _modalSub = AkaneUiKit.Text("MS", card.transform, "", 22, AkaneConfig.AcidGreen, TextAnchor.MiddleRight, true);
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

            _modalContent = AkaneUiKit.Rect("Content", svRt);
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

            var closeBtn = AkaneUiKit.CyberButton("Close", card.transform, "", AkaneConfig.NeonPink, CloseModal, 26);
            _modalCloseTxt = closeBtn.GetComponentInChildren<Text>();
            var cr = closeBtn.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.32f, 0.03f); cr.anchorMax = new Vector2(0.68f, 0.115f);
            cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero;
        }

        private void PrepareModal(string title, string sub)
        {
            _showcaseRoot.SetActive(false);
            AkaneUiKit.SetSmartText(_modalTitle, title, true);
            AkaneUiKit.SetSmartText(_modalSub, sub, true);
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
            AddGuideCard(CyberArt.ArtYatagan, Loc.Get("htp_1_t"), AkaneConfig.NeonPink, Loc.Get("htp_1_d"));
            AddGuideCard(CyberArt.ArtPistov, Loc.Get("htp_2_t"), AkaneConfig.CyberPurple, Loc.Get("htp_2_d"));
            AddGuideCard(CyberArt.IconShield, Loc.Get("htp_3_t"), AkaneConfig.AcidGreen, Loc.Get("htp_3_d"));
            AddGuideCard(CyberArt.GoldCoin, Loc.Get("htp_4_t"), AkaneConfig.NeonGold, Loc.Get("htp_4_d"));
            FinishModalScroll();
        }

        private void AddGuideCard(Sprite icon, string title, Color col, string desc)
        {
            var card = AkaneUiKit.SharpPanel("G", _modalContent, new Color(1, 1, 1, 0.04f), col, false, true);
            AkaneUiKit.SetHeight(card.gameObject, 108f);

            var icoBox = AkaneUiKit.SharpPanel("IB", card.transform, new Color(0.05f, 0.05f, 0.08f, 0.9f), col, false, false);
            icoBox.rectTransform.anchorMin = new Vector2(0.02f, 0.14f); icoBox.rectTransform.anchorMax = new Vector2(0.12f, 0.86f);
            icoBox.rectTransform.offsetMin = Vector2.zero; icoBox.rectTransform.offsetMax = Vector2.zero;
            AddBadgeIcon(icoBox.transform, icon, Color.white, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.90f));

            var t = AkaneUiKit.Text("T", card.transform, title, 21, col, TextAnchor.MiddleLeft, true);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 14; t.resizeTextMaxSize = 21;
            t.rectTransform.anchorMin = new Vector2(0.14f, 0.56f); t.rectTransform.anchorMax = new Vector2(0.97f, 0.92f);
            t.rectTransform.offsetMin = Vector2.zero; t.rectTransform.offsetMax = Vector2.zero;

            var d = AkaneUiKit.Text("D", card.transform, desc, 18, new Color(0.88f, 0.90f, 0.95f), TextAnchor.UpperLeft);
            d.resizeTextForBestFit = true; d.resizeTextMinSize = 12; d.resizeTextMaxSize = 18;
            d.rectTransform.anchorMin = new Vector2(0.14f, 0.08f); d.rectTransform.anchorMax = new Vector2(0.97f, 0.54f);
            d.rectTransform.offsetMin = Vector2.zero; d.rectTransform.offsetMax = Vector2.zero;
        }

        public void OpenSettings()
        {
            PrepareModal(Loc.Get("settings"), Loc.LanguageDisplayName(Loc.Current));
            var s = AkaneSave.Data.Settings;

            // 4-Language Selector Row right at the top of Settings!
            var langRow = AkaneUiKit.Rect("LangRow", _modalContent);
            AkaneUiKit.SetHeight(langRow.gameObject, 72f);
            var lhlg = langRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            lhlg.spacing = 10f; lhlg.childControlWidth = true; lhlg.childControlHeight = true;
            lhlg.childForceExpandWidth = true; lhlg.childForceExpandHeight = true;

            GameLanguage[] langs = { GameLanguage.English, GameLanguage.Turkish, GameLanguage.German, GameLanguage.Chinese };
            for (int i = 0; i < langs.Length; i++)
            {
                var l = langs[i];
                bool active = Loc.Current == l;
                AkaneUiKit.CyberButton($"L_{l}", langRow, Loc.LanguageDisplayName(l), active ? AkaneConfig.AcidGreen : AkaneConfig.CyberPurple, () =>
                {
                    Loc.SetLanguage(l);
                    OpenSettings();
                }, 20);
            }

            // Prominent Interactive HUD & Button Layout Editor Button!
            var hudBtn = AkaneUiKit.CyberButton("HudLayoutBtn", _modalContent, Loc.Get("set_hud_edit"), AkaneConfig.HudPrimary, () =>
            {
                _modalRoot.SetActive(false);
                MobileControls.Instance?.OpenLayoutEditor(() => OpenSettings());
            }, 21, TextAnchor.MiddleCenter, 12f, false);
            AkaneUiKit.SetHeight(hudBtn.gameObject, 66f);

            AkaneUiKit.SliderRow(_modalContent, Loc.Get("set_master"), 0f, 1f, s.MasterVolume, v => { s.MasterVolume = v; AkaneSave.Save(); });
            AkaneUiKit.SliderRow(_modalContent, Loc.Get("set_music"), 0f, 1f, s.MusicVolume, v => { s.MusicVolume = v; AkaneSave.Save(); });
            AkaneUiKit.SliderRow(_modalContent, Loc.Get("set_sfx"), 0f, 1f, s.SfxVolume, v => { s.SfxVolume = v; AkaneSave.Save(); });
            AkaneUiKit.ToggleRow(_modalContent, Loc.Get("set_shake"), s.ScreenShake, v => { s.ScreenShake = v; AkaneSave.Save(); });
            AkaneUiKit.ToggleRow(_modalContent, Loc.Get("set_lowq"), s.LowQuality, v => { s.LowQuality = v; AkaneSave.Save(); AkaneEvents.RaiseSettingsChanged(); });
            AddLegalLinksRow(_modalContent);
            FinishModalScroll();
        }

        // Google Play User Data Policy & Apple Guideline 5.1.1 Mandatory In-App Privacy Policy & Terms Links
        private static void AddLegalLinksRow(Transform parent)
        {
            var legalRow = AkaneUiKit.Rect("LegalLinksRow", parent);
            AkaneUiKit.SetHeight(legalRow.gameObject, 58f);
            var hlg = legalRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            AkaneUiKit.CyberButton("PrivacyBtn", legalRow, Loc.Get("privacy_btn"), AkaneConfig.NeonCyan,
                () => MonetizationManager.OpenPrivacyPolicy(), 18, TextAnchor.MiddleCenter, 10f, false);
            AkaneUiKit.CyberButton("TermsBtn", legalRow, Loc.Get("terms_btn"), AkaneConfig.HudBright,
                () => MonetizationManager.OpenTermsOfUse(), 18, TextAnchor.MiddleCenter, 10f, false);
        }

        public void ShowDeathStatusMessage(string msg)
        {
            if (_deathDetailsTxt != null && !string.IsNullOrEmpty(msg))
                AkaneUiKit.SetSmartText(_deathDetailsTxt, msg, true);
        }

        private void OnState(GameState s)
        {
            _menuRoot.SetActive(s == GameState.Menu);
            _pauseRoot.SetActive(s == GameState.Paused);
            _deathRoot.SetActive(s == GameState.GameOver);

            if (s == GameState.Menu) RefreshMenuStats();
            if (s == GameState.GameOver)
            {
                var gm = AkaneGameManager.Instance;
                _deathKillsTxt.text = $"{gm.Kills:D3} KILL";
                AkaneUiKit.SetSmartText(_deathDetailsTxt, $"x{gm.MaxComboRun}   |   +{gm.RunGold} {Loc.Get("gold_unit")}   |   {AkaneSave.Data.Gold} G", true);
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
                    AkaneGameManager.Instance?.StartRun();
            }
        }
    }
}
