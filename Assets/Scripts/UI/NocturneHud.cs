using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace NocturneBlade
{
    // Streamlined, High-Impact HUD:
    // - Top-Left: Clean HP Heart + Stamina Bar + Fireball Orbs + [E] Block Badge
    // - Top-Right: Crisp Kills + HUGE Animated COMBO Counter + Boss Progress
    // - Bottom-Center: Wide Dedicated [Q] & [R] Special Power Bar (always super visible!)
    // - Dual Illustrated Portrait Dialogue for Opening & 1v1 Boss Duels!
    public class NocturneHud : MonoBehaviour
    {
        public static NocturneHud Instance { get; private set; }
        public bool IsDialogueOpen => _dialogueRoot != null && _dialogueRoot.activeSelf;

        private struct DialogueLine
        {
            public string Speaker;
            public string Text;
            public bool IsEnemySide;
            public Color Accent;
        }

        private GameObject _root;
        private readonly List<Image> _hpHearts = new List<Image>(3);
        private Transform _hpRow;
        private readonly List<Image> _ammoOrbs = new List<Image>(6);
        private Transform _ammoRow;

        private Image _blockIcon;
        private Image _blockRing;
        private Text _blockKeyTxt;
        private Text _goldTxt;

        // Bottom-center pure icon Special Power Bar + Smooth Fill + Flying Soul Orbs!
        private RectTransform _specialBarRt;
        private Image _specialFill;
        private Image _qBadgeBg;
        private Image _qBadgeIcon;
        private Image _rBadgeBg;
        private Image _rBadgeIcon;
        private float _targetSpecial;
        private float _displayedSpecial;
        private float _specialPulse;

        private struct SoulOrbFx
        {
            public Image Img;
            public Vector2 StartScr;
            public Vector2 CtrlScr;
            public float Age;
            public float Dur;
        }
        private readonly List<SoulOrbFx> _soulOrbs = new List<SoulOrbFx>(16);
        private readonly Stack<Image> _soulPool = new Stack<Image>(16);
        private RectTransform _soulLayer;

        // Top-right bold Kills + Total Lifetime Kills + Wave Progress + Combo!
        private Text _killText;
        private Text _totalKillsText;
        private Text _comboNumText;
        private Text _comboLblText;
        private RectTransform _comboBoxRt;
        private Image _bossProgFill;
        private Text _bossProgNum;

        private GameObject _bossRoot;
        private Image _bossFill;
        private Text _bossName;

        private GameObject _bannerRoot;
        private CanvasGroup _bannerCg;
        private Text _bannerTitle;
        private Text _bannerSub;
        private float _bannerTimer;

        // Animated Illustrated Dual-Portrait Dialogue!
        private GameObject _dialogueRoot;
        private RectTransform _leftPortRt;
        private RectTransform _rightPortRt;
        private Image _leftPortImg;
        private Image _rightPortImg;
        private Image _leftPortBorder;
        private Image _rightPortBorder;
        private Text _dialogueSpeaker;
        private Text _dialogueBody;
        private DialogueLine[] _dialogueLines;
        private int _dialogueIdx;
        private float _dialogueCharTimer;
        private float _dialogueAutoTimer;
        private int _dialogueVisibleChars;

        private readonly List<Image> _offscreenArrows = new List<Image>(20);
        private RectTransform _arrowLayer;

        private RectTransform _crosshair;
        private Image _crosshairImg;

        private struct CalloutItem { public Text Txt; public Vector3 WorldPos; public float Age; }
        private readonly List<CalloutItem> _callouts = new List<CalloutItem>(16);
        private readonly Stack<Text> _calloutPool = new Stack<Text>(16);
        private RectTransform _calloutLayer;
        private Camera _cachedCam;

        public void Initialize(RectTransform rootCanvas)
        {
            Instance = this;
            var rootRt = NocturneUiKit.Rect("NocturneHud", rootCanvas);
            NocturneUiKit.Stretch(rootRt);
            _root = rootRt.gameObject;

            _arrowLayer = NocturneUiKit.Rect("OffscreenArrows", rootRt);
            NocturneUiKit.Stretch(_arrowLayer);
            BuildOffscreenArrowPool();

            _calloutLayer = NocturneUiKit.Rect("Callouts", rootRt);
            NocturneUiKit.Stretch(_calloutLayer);

            _soulLayer = NocturneUiKit.Rect("SoulOrbs", rootRt);
            NocturneUiKit.Stretch(_soulLayer);

            BuildCleanTopLeft(rootRt);
            BuildBoldTopRight(rootRt);
            BuildBottomSpecialBar(rootRt);
            BuildBossAndBanner(rootRt);
            BuildDualDialogue(rootRt);
            BuildCrosshair(rootRt);

            NocturneEvents.OnStateChanged += OnState;
            NocturneEvents.OnVitalityChanged += OnVitality;
            NocturneEvents.OnStaminaChanged += OnStamina;
            NocturneEvents.OnAmmoChanged += OnAmmo;
            NocturneEvents.OnSpecialChanged += OnSpecial;
            NocturneEvents.OnSoulOrbSpawned += OnSoulOrbSpawned;
            NocturneEvents.OnWaveChanged += OnWaveChanged;
            NocturneEvents.OnBlockChanged += OnBlock;
            NocturneEvents.OnKillComboChanged += OnKillCombo;
            NocturneEvents.OnBossHpChanged += OnBoss;
            NocturneEvents.OnGoldChanged += OnGold;
            NocturneEvents.OnBanner += ShowBanner;
            NocturneEvents.OnCallout += SpawnCallout;
            NocturneEvents.OnLanguageChanged += RefreshLocalizedHud;

            RefreshLocalizedHud();
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            NocturneEvents.OnStateChanged -= OnState;
            NocturneEvents.OnVitalityChanged -= OnVitality;
            NocturneEvents.OnStaminaChanged -= OnStamina;
            NocturneEvents.OnAmmoChanged -= OnAmmo;
            NocturneEvents.OnSpecialChanged -= OnSpecial;
            NocturneEvents.OnSoulOrbSpawned -= OnSoulOrbSpawned;
            NocturneEvents.OnWaveChanged -= OnWaveChanged;
            NocturneEvents.OnBlockChanged -= OnBlock;
            NocturneEvents.OnKillComboChanged -= OnKillCombo;
            NocturneEvents.OnBossHpChanged -= OnBoss;
            NocturneEvents.OnGoldChanged -= OnGold;
            NocturneEvents.OnBanner -= ShowBanner;
            NocturneEvents.OnCallout -= SpawnCallout;
            NocturneEvents.OnLanguageChanged -= RefreshLocalizedHud;
        }

        public void RefreshLocalizedHud()
        {
            if (_blockKeyTxt != null) NocturneUiKit.SetSmartText(_blockKeyTxt, Loc.Get("hud_block"), true);
            if (_totalKillsText != null) NocturneUiKit.SetSmartText(_totalKillsText, $"{Loc.Get("hud_total")}: {NocturneSave.Data.TotalKills}", true);
        }

        private static Image MakeIcon(string name, Transform parent, Sprite sprite, Color col)
        {
            var rt = NocturneUiKit.Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = col;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private void BuildOffscreenArrowPool()
        {
            for (int i = 0; i < 20; i++)
            {
                var img = MakeIcon($"Arrow_{i}", _arrowLayer, CyberArt.OffscreenArrow, NocturneConfig.NeonPink);
                img.rectTransform.sizeDelta = new Vector2(30f, 30f);
                img.gameObject.SetActive(false);
                _offscreenArrows.Add(img);
            }
        }

        // Ultra-Clean Top-Left: Hearts + Block Badge + Fireball Orbs + Gold (Stamina moved under hero's feet!)
        private void BuildCleanTopLeft(RectTransform rootRt)
        {
            var box = NocturneUiKit.Rect("LeftMeters", rootRt);
            box.anchorMin = new Vector2(0, 1); box.anchorMax = new Vector2(0, 1);
            box.pivot = new Vector2(0, 1);
            box.anchoredPosition = new Vector2(18f, -14f);
            box.sizeDelta = new Vector2(360f, 108f);

            // Row 1: HP Hearts + Block Badge
            var hpRt = NocturneUiKit.Rect("HpRow", box);
            hpRt.anchorMin = new Vector2(0f, 0.54f); hpRt.anchorMax = new Vector2(0.45f, 1f);
            hpRt.offsetMin = Vector2.zero; hpRt.offsetMax = Vector2.zero;
            var hpHlg = hpRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hpHlg.spacing = 10f; hpHlg.childControlWidth = false; hpHlg.childControlHeight = false;
            hpHlg.childAlignment = TextAnchor.MiddleLeft;
            _hpRow = hpRt;

            var blkPanel = NocturneUiKit.SharpPanel("BlockBadge", box, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, true);
            blkPanel.rectTransform.anchorMin = new Vector2(0.48f, 0.54f); blkPanel.rectTransform.anchorMax = new Vector2(0.92f, 0.96f);
            blkPanel.rectTransform.offsetMin = Vector2.zero; blkPanel.rectTransform.offsetMax = Vector2.zero;

            _blockRing = NocturneUiKit.Rect("BlockFill", blkPanel.transform).gameObject.AddComponent<Image>();
            NocturneUiKit.Stretch(_blockRing.rectTransform, 3f);
            _blockRing.sprite = CyberArt.RectSolid;
            _blockRing.type = Image.Type.Filled; _blockRing.fillMethod = Image.FillMethod.Horizontal;
            _blockRing.color = new Color(0.66f, 0.34f, 0.98f, 0.28f);
            _blockRing.raycastTarget = false;

            _blockIcon = MakeIcon("ShieldIco", blkPanel.transform, CyberArt.IconShield, NocturneConfig.HudBright);
            _blockIcon.rectTransform.anchorMin = new Vector2(0.08f, 0.14f); _blockIcon.rectTransform.anchorMax = new Vector2(0.36f, 0.86f);
            _blockIcon.rectTransform.offsetMin = Vector2.zero; _blockIcon.rectTransform.offsetMax = Vector2.zero;

            _blockKeyTxt = NocturneUiKit.Text("BlkKey", blkPanel.transform, Loc.Get("hud_block"), 20, Color.white, TextAnchor.MiddleCenter, true);
            _blockKeyTxt.rectTransform.anchorMin = new Vector2(0.36f, 0f); _blockKeyTxt.rectTransform.anchorMax = new Vector2(0.95f, 1f);
            _blockKeyTxt.rectTransform.offsetMin = Vector2.zero; _blockKeyTxt.rectTransform.offsetMax = Vector2.zero;

            // Row 2: Fireball Charges + Gold Counter
            var ammoRt = NocturneUiKit.Rect("AmmoRow", box);
            ammoRt.anchorMin = new Vector2(0f, 0.04f); ammoRt.anchorMax = new Vector2(0.56f, 0.44f);
            ammoRt.offsetMin = Vector2.zero; ammoRt.offsetMax = Vector2.zero;
            var aHlg = ammoRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            aHlg.spacing = 8f; aHlg.childControlWidth = false; aHlg.childControlHeight = false;
            aHlg.childAlignment = TextAnchor.MiddleLeft;
            _ammoRow = ammoRt;

            var goldBox = NocturneUiKit.SharpPanel("GoldHud", box, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, false);
            goldBox.rectTransform.anchorMin = new Vector2(0.58f, 0.04f); goldBox.rectTransform.anchorMax = new Vector2(0.96f, 0.44f);
            goldBox.rectTransform.offsetMin = Vector2.zero; goldBox.rectTransform.offsetMax = Vector2.zero;
            var coinIco = MakeIcon("CoinIco", goldBox.transform, CyberArt.GoldCoin, Color.white);
            coinIco.rectTransform.anchorMin = new Vector2(0.06f, 0.14f); coinIco.rectTransform.anchorMax = new Vector2(0.28f, 0.86f);
            coinIco.rectTransform.offsetMin = Vector2.zero; coinIco.rectTransform.offsetMax = Vector2.zero;
            _goldTxt = NocturneUiKit.Text("GoldVal", goldBox.transform, $"{NocturneSave.Data.Gold} G", 20, NocturneConfig.NeonGold, TextAnchor.MiddleRight, true);
            _goldTxt.rectTransform.anchorMin = new Vector2(0.28f, 0f); _goldTxt.rectTransform.anchorMax = new Vector2(0.92f, 1f);
            _goldTxt.rectTransform.offsetMin = Vector2.zero; _goldTxt.rectTransform.offsetMax = Vector2.zero;
        }

        // Top-Right: Unified Violet Theme — Run Kills + Total Kills + Wave/Level Bar + Combo!
        private void BuildBoldTopRight(RectTransform rootRt)
        {
            var box = NocturneUiKit.Rect("KillBox", rootRt);
            box.anchorMin = new Vector2(1, 1); box.anchorMax = new Vector2(1, 1);
            box.pivot = new Vector2(1, 1);
            box.anchoredPosition = new Vector2(-18f, -12f);
            box.sizeDelta = new Vector2(330f, 232f);

            var skull = MakeIcon("SkullIco", box, CyberArt.IconSkull, NocturneConfig.HudBright);
            skull.rectTransform.anchorMin = new Vector2(0.24f, 0.72f); skull.rectTransform.anchorMax = new Vector2(0.42f, 0.98f);
            skull.rectTransform.offsetMin = Vector2.zero; skull.rectTransform.offsetMax = Vector2.zero;

            _killText = NocturneUiKit.Text("Kills", box, "000", 60, Color.white, TextAnchor.MiddleRight, true);
            NocturneUiKit.AddShadow(_killText, NocturneConfig.HudPrimary, 3f, -3f);
            _killText.rectTransform.anchorMin = new Vector2(0.42f, 0.70f); _killText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _killText.rectTransform.offsetMin = Vector2.zero; _killText.rectTransform.offsetMax = Vector2.zero;

            // Lifetime Total Kills readout right underneath Run Kills!
            _totalKillsText = NocturneUiKit.Text("TotalKills", box, $"{Loc.Get("hud_total")}: {NocturneSave.Data.TotalKills}", 17, NocturneConfig.HudBright, TextAnchor.MiddleRight, true);
            _totalKillsText.resizeTextForBestFit = true; _totalKillsText.resizeTextMinSize = 12; _totalKillsText.resizeTextMaxSize = 17;
            _totalKillsText.rectTransform.anchorMin = new Vector2(0.18f, 0.58f); _totalKillsText.rectTransform.anchorMax = new Vector2(1f, 0.70f);
            _totalKillsText.rectTransform.offsetMin = Vector2.zero; _totalKillsText.rectTransform.offsetMax = Vector2.zero;

            // Level / Wave Progress Bar
            var crown = MakeIcon("CrownIco", box, CyberArt.IconCrown, NocturneConfig.HudBright);
            crown.rectTransform.anchorMin = new Vector2(0.14f, 0.44f); crown.rectTransform.anchorMax = new Vector2(0.26f, 0.56f);
            crown.rectTransform.offsetMin = Vector2.zero; crown.rectTransform.offsetMax = Vector2.zero;

            var pBg = NocturneUiKit.SlantedBar("BossProgBg", box, NocturneConfig.HudPanel, NocturneConfig.HudBorder);
            pBg.rectTransform.anchorMin = new Vector2(0.28f, 0.45f); pBg.rectTransform.anchorMax = new Vector2(0.68f, 0.56f);
            pBg.rectTransform.offsetMin = Vector2.zero; pBg.rectTransform.offsetMax = Vector2.zero;

            var pfRt = NocturneUiKit.Rect("PF", pBg.transform);
            NocturneUiKit.Stretch(pfRt, 2f);
            _bossProgFill = pfRt.gameObject.AddComponent<Image>();
            _bossProgFill.sprite = CyberArt.SlantFill;
            _bossProgFill.type = Image.Type.Filled; _bossProgFill.fillMethod = Image.FillMethod.Horizontal;
            _bossProgFill.color = NocturneConfig.HudPrimary;
            _bossProgFill.fillAmount = 0f;
            _bossProgFill.raycastTarget = false;

            _bossProgNum = NocturneUiKit.Text("BossNum", box, "LVL 1", 17, NocturneConfig.HudBright, TextAnchor.MiddleRight, true);
            _bossProgNum.resizeTextForBestFit = true; _bossProgNum.resizeTextMinSize = 12; _bossProgNum.resizeTextMaxSize = 18;
            _bossProgNum.rectTransform.anchorMin = new Vector2(0.69f, 0.43f); _bossProgNum.rectTransform.anchorMax = new Vector2(1f, 0.58f);
            _bossProgNum.rectTransform.offsetMin = Vector2.zero; _bossProgNum.rectTransform.offsetMax = Vector2.zero;

            // Clean Combo Number
            _comboBoxRt = NocturneUiKit.Rect("ComboBigBox", box);
            _comboBoxRt.anchorMin = new Vector2(0f, 0.02f); _comboBoxRt.anchorMax = new Vector2(1f, 0.42f);
            _comboBoxRt.offsetMin = Vector2.zero; _comboBoxRt.offsetMax = Vector2.zero;

            _comboNumText = NocturneUiKit.Text("ComboNum", _comboBoxRt, "", 68, NocturneConfig.HudBright, TextAnchor.MiddleRight, true);
            NocturneUiKit.AddShadow(_comboNumText, NocturneConfig.HudPrimary, 3f, -3f);
            _comboNumText.rectTransform.anchorMin = new Vector2(0f, 0.24f); _comboNumText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _comboNumText.rectTransform.offsetMin = Vector2.zero; _comboNumText.rectTransform.offsetMax = Vector2.zero;

            _comboLblText = NocturneUiKit.Text("ComboLbl", _comboBoxRt, "", 18, NocturneConfig.HudBright, TextAnchor.MiddleRight, true);
            _comboLblText.rectTransform.anchorMin = new Vector2(0f, 0f); _comboLblText.rectTransform.anchorMax = new Vector2(1f, 0.24f);
            _comboLblText.rectTransform.offsetMin = Vector2.zero; _comboLblText.rectTransform.offsetMax = Vector2.zero;
        }

        // Dedicated Bottom-Center Special Power Bar (Unified Violet theme + receives flying Soul Orbs!)
        private void BuildBottomSpecialBar(RectTransform rootRt)
        {
            var barBox = NocturneUiKit.SharpPanel("BottomSpecialBar", rootRt, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, false);
            barBox.rectTransform.anchorMin = new Vector2(0.32f, 0.02f);
            barBox.rectTransform.anchorMax = new Vector2(0.68f, 0.095f);
            barBox.rectTransform.offsetMin = Vector2.zero;
            barBox.rectTransform.offsetMax = Vector2.zero;
            _specialBarRt = barBox.rectTransform;

            // Left Icon Badge: 1-Bar Phantom Dash
            _qBadgeBg = NocturneUiKit.SharpPanel("Spec1Badge", barBox.transform, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, false);
            _qBadgeBg.rectTransform.anchorMin = new Vector2(0.015f, 0.10f); _qBadgeBg.rectTransform.anchorMax = new Vector2(0.14f, 0.90f);
            _qBadgeBg.rectTransform.offsetMin = Vector2.zero; _qBadgeBg.rectTransform.offsetMax = Vector2.zero;
            _qBadgeIcon = MakeIcon("Spec1Ico", _qBadgeBg.transform, CyberArt.IconCrescent, Color.white);
            NocturneUiKit.Stretch(_qBadgeIcon.rectTransform, 6f);

            // Center Meter Fill (0..3 bars!)
            var fillBg = NocturneUiKit.SlantedBar("SpecBg", barBox.transform, new Color(0.06f, 0.04f, 0.11f, 0.95f), NocturneConfig.HudBorder);
            fillBg.rectTransform.anchorMin = new Vector2(0.16f, 0.18f); fillBg.rectTransform.anchorMax = new Vector2(0.84f, 0.82f);
            fillBg.rectTransform.offsetMin = Vector2.zero; fillBg.rectTransform.offsetMax = Vector2.zero;

            var sfRt = NocturneUiKit.Rect("SpecFill", fillBg.transform);
            NocturneUiKit.Stretch(sfRt, 4f);
            _specialFill = sfRt.gameObject.AddComponent<Image>();
            _specialFill.sprite = CyberArt.SlantFill;
            _specialFill.type = Image.Type.Filled; _specialFill.fillMethod = Image.FillMethod.Horizontal;
            _specialFill.color = NocturneConfig.HudPrimary;
            _specialFill.raycastTarget = false;

            // Segment dividers at 1/3 and 2/3
            for (int d = 1; d <= 2; d++)
            {
                var div = NocturneUiKit.Rect($"Div_{d}", fillBg.transform);
                div.anchorMin = new Vector2(d / 3f - 0.006f, 0.06f); div.anchorMax = new Vector2(d / 3f + 0.006f, 0.94f);
                div.offsetMin = Vector2.zero; div.offsetMax = Vector2.zero;
                var di = div.gameObject.AddComponent<Image>();
                di.color = new Color(0.03f, 0.02f, 0.06f, 0.96f);
                di.raycastTarget = false;
            }

            // Right Icon Badge: 3-Bar Ultimate
            _rBadgeBg = NocturneUiKit.SharpPanel("Spec3Badge", barBox.transform, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, false);
            _rBadgeBg.rectTransform.anchorMin = new Vector2(0.86f, 0.10f); _rBadgeBg.rectTransform.anchorMax = new Vector2(0.985f, 0.90f);
            _rBadgeBg.rectTransform.offsetMin = Vector2.zero; _rBadgeBg.rectTransform.offsetMax = Vector2.zero;
            _rBadgeIcon = MakeIcon("Spec3Ico", _rBadgeBg.transform, CyberArt.IconCrown, Color.white);
            NocturneUiKit.Stretch(_rBadgeIcon.rectTransform, 6f);
        }

        private void BuildBossAndBanner(RectTransform rootRt)
        {
            var bRt = NocturneUiKit.Rect("BossBar", rootRt);
            bRt.anchorMin = new Vector2(0.29f, 1f); bRt.anchorMax = new Vector2(0.71f, 1f);
            bRt.pivot = new Vector2(0.5f, 1f);
            bRt.anchoredPosition = new Vector2(0, -28f);
            bRt.sizeDelta = new Vector2(0, 68f);
            _bossRoot = bRt.gameObject;

            var cL = MakeIcon("BCL", bRt, CyberArt.IconCrown, NocturneConfig.NeonGold);
            cL.rectTransform.anchorMin = new Vector2(0.06f, 0.52f); cL.rectTransform.anchorMax = new Vector2(0.14f, 0.96f);
            cL.rectTransform.offsetMin = Vector2.zero; cL.rectTransform.offsetMax = Vector2.zero;

            var cR = MakeIcon("BCR", bRt, CyberArt.IconCrown, NocturneConfig.NeonGold);
            cR.rectTransform.anchorMin = new Vector2(0.86f, 0.52f); cR.rectTransform.anchorMax = new Vector2(0.94f, 0.96f);
            cR.rectTransform.offsetMin = Vector2.zero; cR.rectTransform.offsetMax = Vector2.zero;

            _bossName = NocturneUiKit.Text("BN", bRt, "IRON VANGUARD", 24, NocturneConfig.NeonGold, TextAnchor.MiddleCenter, true);
            _bossName.resizeTextForBestFit = true; _bossName.resizeTextMinSize = 14; _bossName.resizeTextMaxSize = 24;
            _bossName.rectTransform.anchorMin = new Vector2(0.14f, 0.50f); _bossName.rectTransform.anchorMax = new Vector2(0.86f, 1f);
            _bossName.rectTransform.offsetMin = Vector2.zero; _bossName.rectTransform.offsetMax = Vector2.zero;

            var bg = NocturneUiKit.SlantedBar("BBg", bRt, new Color(0.12f, 0.02f, 0.05f, 0.94f), NocturneConfig.NeonGold);
            bg.rectTransform.anchorMin = new Vector2(0, 0); bg.rectTransform.anchorMax = new Vector2(1, 0.48f);
            bg.rectTransform.offsetMin = Vector2.zero; bg.rectTransform.offsetMax = Vector2.zero;

            var bf = NocturneUiKit.Rect("BFill", bg.transform);
            NocturneUiKit.Stretch(bf, 4f);
            _bossFill = bf.gameObject.AddComponent<Image>();
            _bossFill.sprite = CyberArt.SlantFill;
            _bossFill.type = Image.Type.Filled; _bossFill.fillMethod = Image.FillMethod.Horizontal;
            _bossFill.color = NocturneConfig.NeonPink;
            _bossFill.raycastTarget = false;
            _bossRoot.SetActive(false);

            var banRt = NocturneUiKit.Rect("Banner", rootRt);
            banRt.anchorMin = new Vector2(0.5f, 0.80f); banRt.anchorMax = new Vector2(0.5f, 0.80f);
            banRt.sizeDelta = new Vector2(720f, 88f);
            _bannerRoot = banRt.gameObject;
            _bannerCg = _bannerRoot.AddComponent<CanvasGroup>();
            var bPanel = NocturneUiKit.SharpPanel("BPanel", banRt, new Color(0.05f, 0.04f, 0.09f, 0.92f), NocturneConfig.NeonPink, false, true);
            NocturneUiKit.Stretch(bPanel.rectTransform);

            _bannerTitle = NocturneUiKit.Text("BT", banRt, "", 32, NocturneConfig.NeonPink, TextAnchor.MiddleCenter, true);
            _bannerTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.46f); _bannerTitle.rectTransform.anchorMax = new Vector2(0.96f, 0.94f);
            _bannerTitle.rectTransform.offsetMin = Vector2.zero; _bannerTitle.rectTransform.offsetMax = Vector2.zero;

            _bannerSub = NocturneUiKit.Text("BS", banRt, "", 20, new Color(0.9f, 0.94f, 1f), TextAnchor.MiddleCenter, true);
            _bannerSub.rectTransform.anchorMin = new Vector2(0.04f, 0.08f); _bannerSub.rectTransform.anchorMax = new Vector2(0.96f, 0.48f);
            _bannerSub.rectTransform.offsetMin = Vector2.zero; _bannerSub.rectTransform.offsetMax = Vector2.zero;
            _bannerRoot.SetActive(false);
        }

        // High-Detail Illustrated Portrait Dialogue Box (sits cleanly above bottom special bar!)
        private void BuildDualDialogue(RectTransform rootRt)
        {
            var box = NocturneUiKit.SharpPanel("DualDialogue", rootRt, new Color(0.04f, 0.04f, 0.09f, 0.96f), NocturneConfig.NeonGold, true, false);
            box.rectTransform.anchorMin = new Vector2(0.10f, 0.13f);
            box.rectTransform.anchorMax = new Vector2(0.90f, 0.37f);
            box.rectTransform.offsetMin = Vector2.zero;
            box.rectTransform.offsetMax = Vector2.zero;
            _dialogueRoot = box.gameObject;

            var leftFrame = NocturneUiKit.SharpPanel("LeftPort", box.transform, new Color(0.09f, 0.04f, 0.07f, 1f), NocturneConfig.NeonCyan, false, false);
            leftFrame.rectTransform.anchorMin = new Vector2(0.015f, 0.08f);
            leftFrame.rectTransform.anchorMax = new Vector2(0.175f, 0.92f);
            leftFrame.rectTransform.offsetMin = Vector2.zero;
            leftFrame.rectTransform.offsetMax = Vector2.zero;
            _leftPortRt = leftFrame.rectTransform;
            _leftPortBorder = leftFrame.transform.Find("Border")?.GetComponent<Image>();
            _leftPortImg = MakeIcon("HeroHead", leftFrame.transform, KaraKilicAssetBank.HeroPortrait ?? CyberArt.IconCrescent, Color.white);
            NocturneUiKit.Stretch(_leftPortImg.rectTransform, 4f);

            var rightFrame = NocturneUiKit.SharpPanel("RightPort", box.transform, new Color(0.10f, 0.03f, 0.06f, 1f), NocturneConfig.NeonPink, false, false);
            rightFrame.rectTransform.anchorMin = new Vector2(0.825f, 0.08f);
            rightFrame.rectTransform.anchorMax = new Vector2(0.985f, 0.92f);
            rightFrame.rectTransform.offsetMin = Vector2.zero;
            rightFrame.rectTransform.offsetMax = Vector2.zero;
            _rightPortRt = rightFrame.rectTransform;
            _rightPortBorder = rightFrame.transform.Find("Border")?.GetComponent<Image>();
            _rightPortImg = MakeIcon("BossHead", rightFrame.transform, KaraKilicAssetBank.Boss1Portrait ?? CyberArt.IconSkull, Color.white);
            NocturneUiKit.Stretch(_rightPortImg.rectTransform, 4f);

            _dialogueSpeaker = NocturneUiKit.Text("Speaker", box.transform, "ALPEREN", 28, NocturneConfig.NeonGold, TextAnchor.MiddleLeft, true);
            _dialogueSpeaker.rectTransform.anchorMin = new Vector2(0.20f, 0.68f);
            _dialogueSpeaker.rectTransform.anchorMax = new Vector2(0.64f, 0.92f);
            _dialogueSpeaker.rectTransform.offsetMin = Vector2.zero;
            _dialogueSpeaker.rectTransform.offsetMax = Vector2.zero;

            var skipHint = NocturneUiKit.Text("SkipHint", box.transform, Loc.Get("tap_skip"), 17, NocturneConfig.AcidGreen, TextAnchor.MiddleRight, true);
            skipHint.resizeTextForBestFit = true; skipHint.resizeTextMinSize = 11; skipHint.resizeTextMaxSize = 17;
            skipHint.rectTransform.anchorMin = new Vector2(0.62f, 0.68f);
            skipHint.rectTransform.anchorMax = new Vector2(0.80f, 0.92f);
            skipHint.rectTransform.offsetMin = Vector2.zero;
            skipHint.rectTransform.offsetMax = Vector2.zero;

            _dialogueBody = NocturneUiKit.Text("Body", box.transform, "", 23, Color.white, TextAnchor.UpperLeft, false);
            _dialogueBody.resizeTextForBestFit = true; _dialogueBody.resizeTextMinSize = 15; _dialogueBody.resizeTextMaxSize = 23;
            _dialogueBody.rectTransform.anchorMin = new Vector2(0.20f, 0.08f);
            _dialogueBody.rectTransform.anchorMax = new Vector2(0.80f, 0.66f);
            _dialogueBody.rectTransform.offsetMin = Vector2.zero;
            _dialogueBody.rectTransform.offsetMax = Vector2.zero;

            var btn = box.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(AdvanceDialogue);

            _dialogueRoot.SetActive(false);
        }

        // Natural, casual 1-sentence human dialogues (4 languages: EN / TR / DE / ZH!)
        public void ShowIntroStory()
        {
            Sprite enemyFace = KaraKilicAssetBank.Boss2Portrait ?? KaraKilicAssetBank.ScoutPortrait ?? CyberArt.IconSkull;
            StartDialogue(enemyFace, new[]
            {
                new DialogueLine { Speaker = Loc.Get("thug_name"), Text = Loc.Get("dlg_intro_1"), IsEnemySide = true, Accent = NocturneConfig.NeonPink },
                new DialogueLine { Speaker = Loc.Get("hero_name"), Text = Loc.Get("dlg_intro_2"), IsEnemySide = false, Accent = NocturneConfig.NeonGold }
            });
        }

        public void ShowBossBanter(EnemyArchetype bossType, int bossCycle)
        {
            bool isFirst = bossType == EnemyArchetype.BossDemirYeniceri;
            Sprite bossFace = isFirst
                ? (KaraKilicAssetBank.Boss1Portrait ?? CyberArt.IconCrown)
                : (KaraKilicAssetBank.Boss2Portrait ?? CyberArt.IconCrown);

            if (isFirst)
            {
                StartDialogue(bossFace, new[]
                {
                    new DialogueLine { Speaker = Loc.Get("boss1_name"), Text = Loc.Get("dlg_b1_1"), IsEnemySide = true, Accent = NocturneConfig.NeonGold },
                    new DialogueLine { Speaker = Loc.Get("hero_name"),  Text = Loc.Get("dlg_b1_2"), IsEnemySide = false, Accent = NocturneConfig.NeonCyan }
                });
            }
            else
            {
                StartDialogue(bossFace, new[]
                {
                    new DialogueLine { Speaker = Loc.Get("boss2_name"), Text = Loc.Get("dlg_b2_1"), IsEnemySide = true, Accent = NocturneConfig.NeonCyan },
                    new DialogueLine { Speaker = Loc.Get("hero_name"),  Text = Loc.Get("dlg_b2_2"), IsEnemySide = false, Accent = NocturneConfig.NeonPink }
                });
            }
        }

        private void StartDialogue(Sprite rightSprite, DialogueLine[] lines)
        {
            if (_dialogueRoot == null || lines == null || lines.Length == 0) return;
            _dialogueLines = lines;
            _dialogueIdx = 0;
            _dialogueVisibleChars = 0;
            _dialogueCharTimer = 0f;
            _dialogueAutoTimer = 0f;

            if (KaraKilicAssetBank.HeroPortrait != null) _leftPortImg.sprite = KaraKilicAssetBank.HeroPortrait;
            if (rightSprite != null) _rightPortImg.sprite = rightSprite;

            _dialogueRoot.SetActive(true);
            _dialogueRoot.transform.DOKill(false);
            _dialogueRoot.transform.localScale = new Vector3(0.92f, 0.85f, 1f);
            _dialogueRoot.transform.DOScale(Vector3.one, 0.22f).SetEase(Ease.OutBack).SetUpdate(true);
            ApplyDialogueSpeakerVisuals();
        }

        private void ApplyDialogueSpeakerVisuals()
        {
            if (_dialogueLines == null || _dialogueIdx >= _dialogueLines.Length) return;
            var cur = _dialogueLines[_dialogueIdx];
            NocturneUiKit.SetSmartText(_dialogueSpeaker, cur.Speaker, true);
            _dialogueSpeaker.color = cur.Accent;
            _dialogueSpeaker.alignment = cur.IsEnemySide ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
            NocturneUiKit.SetSmartText(_dialogueBody, "", false);

            _leftPortImg.color = cur.IsEnemySide ? new Color(0.42f, 0.44f, 0.50f, 0.85f) : Color.white;
            _rightPortImg.color = cur.IsEnemySide ? Color.white : new Color(0.42f, 0.44f, 0.50f, 0.85f);
            if (_leftPortBorder != null) _leftPortBorder.color = cur.IsEnemySide ? new Color(1, 1, 1, 0.16f) : cur.Accent;
            if (_rightPortBorder != null) _rightPortBorder.color = cur.IsEnemySide ? cur.Accent : new Color(1, 1, 1, 0.16f);

            var activeRt = cur.IsEnemySide ? _rightPortRt : _leftPortRt;
            activeRt.DOKill(false);
            activeRt.localScale = Vector3.one;
            activeRt.DOPunchScale(Vector3.one * 0.12f, 0.22f, 6, 0.7f).SetUpdate(true);
        }

        public void AdvanceDialogue()
        {
            if (!IsDialogueOpen || _dialogueLines == null) return;
            string full = _dialogueLines[_dialogueIdx].Text;
            if (_dialogueVisibleChars < full.Length)
            {
                _dialogueVisibleChars = full.Length;
                NocturneUiKit.SetSmartText(_dialogueBody, full, false);
                _dialogueAutoTimer = 0f;
                return;
            }

            _dialogueIdx++;
            if (_dialogueIdx >= _dialogueLines.Length)
            {
                _dialogueRoot.SetActive(false);
                NocturneAudio.Instance?.PlayKatanaSwing();
                return;
            }

            _dialogueVisibleChars = 0;
            _dialogueCharTimer = 0f;
            _dialogueAutoTimer = 0f;
            ApplyDialogueSpeakerVisuals();
            NocturneAudio.Instance?.PlayUiClick();
        }

        public void HideDialogue()
        {
            if (_dialogueRoot != null) _dialogueRoot.SetActive(false);
        }

        private void BuildCrosshair(RectTransform rootRt)
        {
            _crosshair = NocturneUiKit.Rect("Crosshair", rootRt);
            _crosshair.sizeDelta = new Vector2(44f, 44f);
            _crosshairImg = _crosshair.gameObject.AddComponent<Image>();
            _crosshairImg.sprite = CyberArt.Crosshair;
            _crosshairImg.color = NocturneConfig.NeonCyan;
            _crosshairImg.raycastTarget = false;
        }

        private void OnState(GameState s)
        {
            _root.SetActive(s == GameState.Playing || s == GameState.Paused);
            if (_crosshair != null) _crosshair.gameObject.SetActive(s == GameState.Playing);
            if (s != GameState.Playing)
            {
                HideDialogue();
                for (int i = 0; i < _offscreenArrows.Count; i++) _offscreenArrows[i].gameObject.SetActive(false);
            }
        }

        private void OnVitality(int hp, int max)
        {
            while (_hpHearts.Count < max)
            {
                var h = MakeIcon($"Heart_{_hpHearts.Count}", _hpRow, CyberArt.IconHeart, NocturneConfig.NeonPink);
                h.rectTransform.sizeDelta = new Vector2(40f, 40f);
                _hpHearts.Add(h);
            }
            for (int i = 0; i < _hpHearts.Count; i++)
            {
                _hpHearts[i].gameObject.SetActive(i < max);
                if (i < max)
                {
                    bool alive = i < hp;
                    _hpHearts[i].color = alive ? (i == 1 ? NocturneConfig.NeonCyan : NocturneConfig.NeonPink) : new Color(1, 1, 1, 0.14f);
                    if (alive)
                    {
                        _hpHearts[i].transform.DOKill(false);
                        _hpHearts[i].transform.localScale = Vector3.one;
                        _hpHearts[i].transform.DOPunchScale(Vector3.one * 0.22f, 0.18f, 5, 0.7f).SetUpdate(true);
                    }
                }
            }
        }

        private void OnStamina(float cur, int max)
        {
            // Stamina is now rendered cleanly underneath the hero's feet (world-space mini bar) when depleted!
        }

        private void OnAmmo(int cur, int max, float rel)
        {
            Sprite orbSp = (KaraKilicAssetBank.FireBall != null && KaraKilicAssetBank.FireBall.Length > 0)
                ? KaraKilicAssetBank.FireBall[0] : CyberArt.ArtPistov;
            while (_ammoOrbs.Count < max)
            {
                var sh = MakeIcon($"Orb_{_ammoOrbs.Count}", _ammoRow, orbSp, NocturneConfig.NeonGold);
                sh.rectTransform.sizeDelta = new Vector2(36f, 36f);
                _ammoOrbs.Add(sh);
            }
            for (int i = 0; i < _ammoOrbs.Count; i++)
            {
                _ammoOrbs[i].gameObject.SetActive(i < max);
                if (i < max)
                    _ammoOrbs[i].color = i < cur ? Color.white : new Color(0.8f, 0.45f, 0.15f, i == cur ? 0.25f + rel * 0.45f : 0.14f);
            }
        }

        private void OnSpecial(float val)
        {
            _targetSpecial = Mathf.Clamp(val, 0f, 3f);
            if (_specialFill == null) return;
            UpdateSpecialVisuals(_displayedSpecial);
        }

        private void UpdateSpecialVisuals(float val)
        {
            if (_specialFill == null) return;
            _specialFill.fillAmount = Mathf.Clamp01(val / 3f);

            bool qReady = _targetSpecial >= 1f;
            bool rReady = _targetSpecial >= 2.99f;

            Color baseFill = rReady ? NocturneConfig.NeonPink : (qReady ? NocturneConfig.HudBright : NocturneConfig.HudPrimary);
            _specialFill.color = Color.Lerp(baseFill, Color.white, _specialPulse * 0.65f);

            _qBadgeBg.color = qReady ? new Color(0.46f, 0.16f, 0.78f, 0.95f) : NocturneConfig.HudPanel;
            if (_qBadgeIcon != null) _qBadgeIcon.color = qReady ? Color.white : new Color(0.55f, 0.52f, 0.68f, 0.42f);

            _rBadgeBg.color = rReady ? new Color(0.68f, 0.14f, 0.42f, 0.95f) : NocturneConfig.HudPanel;
            if (_rBadgeIcon != null) _rBadgeIcon.color = rReady ? Color.white : new Color(0.55f, 0.52f, 0.68f, 0.42f);
        }

        // Launches a glowing Soul Wisp Orb from every slain enemy directly into the bottom Special Power Bar!
        private void OnSoulOrbSpawned(Vector2 worldPos, float amount)
        {
            if (!_root.activeSelf || _soulLayer == null || _specialBarRt == null) return;
            if (_cachedCam == null) _cachedCam = Camera.main;
            if (_cachedCam == null) return;

            Image orb;
            if (_soulPool.Count > 0)
            {
                orb = _soulPool.Pop();
                orb.gameObject.SetActive(true);
            }
            else
            {
                orb = MakeIcon("SoulOrb", _soulLayer, CyberArt.CircleSoft, NocturneConfig.HudBright);
                orb.rectTransform.sizeDelta = new Vector2(36f, 36f);
            }

            Vector3 startScr3 = _cachedCam.WorldToScreenPoint(new Vector3(worldPos.x, worldPos.y, 0f));
            Vector2 startScr = new Vector2(startScr3.x, startScr3.y);
            Vector2 endScr = _specialBarRt.position;
            Vector2 mid = (startScr + endScr) * 0.5f + new Vector2(Random.Range(-130f, 130f), Random.Range(70f, 160f));

            orb.rectTransform.position = startScr;
            orb.rectTransform.localScale = Vector3.one * 0.85f;
            orb.color = NocturneConfig.HudBright;
            _soulOrbs.Add(new SoulOrbFx { Img = orb, StartScr = startScr, CtrlScr = mid, Age = 0f, Dur = 0.44f });
        }

        private void OnWaveChanged(int wave, int killedInWave, int totalInWave)
        {
            if (_bossProgFill == null || _bossProgNum == null) return;
            bool isBossWave = (wave % 5) == 0;
            _bossProgFill.fillAmount = isBossWave ? 1f : Mathf.Clamp01((float)killedInWave / Mathf.Max(1, totalInWave));
            _bossProgFill.color = isBossWave ? NocturneConfig.NeonPink : NocturneConfig.HudPrimary;
            string waveLbl = isBossWave ? "BOSS!" : $"{Loc.Get("wave_short")} {wave}";
            NocturneUiKit.SetSmartText(_bossProgNum, waveLbl, true);
        }

        private void OnBlock(bool isBlocking, float readyNorm)
        {
            if (_blockRing == null) return;
            _blockRing.fillAmount = Mathf.Clamp01(readyNorm);
            if (isBlocking)
            {
                _blockRing.color = new Color(0.66f, 0.34f, 0.98f, 0.72f);
                _blockIcon.color = Color.white;
                _blockKeyTxt.color = Color.white;
                _blockIcon.transform.localScale = Vector3.one * 1.16f;
            }
            else
            {
                bool ready = readyNorm >= 0.99f;
                _blockRing.color = ready ? new Color(0.66f, 0.34f, 0.98f, 0.28f) : new Color(0.35f, 0.30f, 0.48f, 0.16f);
                _blockIcon.color = ready ? NocturneConfig.HudBright : new Color(0.50f, 0.46f, 0.62f, 0.55f);
                _blockKeyTxt.color = ready ? Color.white : new Color(0.60f, 0.58f, 0.72f, 0.60f);
                _blockIcon.transform.localScale = Vector3.one;
            }
        }

        private void OnKillCombo(int kills, int combo, int toBoss)
        {
            if (_killText != null)
            {
                _killText.text = kills.ToString("D3");
                _killText.transform.DOKill(false);
                _killText.transform.localScale = Vector3.one;
                _killText.transform.DOPunchScale(Vector3.one * 0.24f, 0.18f, 6, 0.7f).SetUpdate(true);
            }
            if (_totalKillsText != null)
                NocturneUiKit.SetSmartText(_totalKillsText, $"{Loc.Get("hud_total")}: {NocturneSave.Data.TotalKills}", true);

            if (_comboNumText != null && _comboLblText != null)
            {
                if (combo >= 2)
                {
                    _comboNumText.text = $"x{combo}";
                    _comboNumText.color = combo >= 10 ? NocturneConfig.NeonPink : NocturneConfig.HudBright;
                    _comboLblText.text = "";
                    _comboBoxRt.DOKill(false);
                    _comboBoxRt.localScale = Vector3.one;
                    _comboBoxRt.DOPunchScale(Vector3.one * 0.28f, 0.22f, 7, 0.8f).SetUpdate(true);
                }
                else
                {
                    _comboNumText.text = "";
                    _comboLblText.text = "";
                }
            }
        }

        private void OnBoss(float norm, string name)
        {
            if (_bossRoot == null) return;
            bool show = norm >= 0f;
            _bossRoot.SetActive(show);
            if (show)
            {
                _bossFill.fillAmount = Mathf.Clamp01(norm);
                NocturneUiKit.SetSmartText(_bossName, name, true);
                bool vulnerable = !string.IsNullOrEmpty(name) && name.Contains(Loc.Get("boss_tired"));
                _bossFill.color = vulnerable ? NocturneConfig.AcidGreen : NocturneConfig.NeonPink;
                _bossName.color = vulnerable ? NocturneConfig.AcidGreen : NocturneConfig.NeonGold;
            }
        }

        private void OnGold(int totalGold, int runGold)
        {
            if (_goldTxt == null) return;
            _goldTxt.text = $"{totalGold} G";
            _goldTxt.transform.DOKill(false);
            _goldTxt.transform.localScale = Vector3.one;
            _goldTxt.transform.DOPunchScale(Vector3.one * 0.22f, 0.16f, 5, 0.7f).SetUpdate(true);
        }

        private void ShowBanner(string title, string sub, Color col)
        {
            if (_bannerRoot == null) return;
            NocturneUiKit.SetSmartText(_bannerTitle, title, true);
            _bannerTitle.color = col;
            NocturneUiKit.SetSmartText(_bannerSub, sub, true);
            _bannerRoot.SetActive(true);
            _bannerTimer = 2.6f;
            _bannerCg.DOKill(false); _bannerCg.alpha = 0f; _bannerCg.DOFade(1f, 0.18f).SetUpdate(true);
            _bannerRoot.transform.DOKill(false);
            _bannerRoot.transform.localScale = new Vector3(1.12f, 0.86f, 1f);
            _bannerRoot.transform.DOScale(Vector3.one, 0.22f).SetEase(Ease.OutExpo).SetUpdate(true);
        }

        private void SpawnCallout(Vector2 worldPos, string text, Color col)
        {
            if (!_root.activeSelf) return;
            Text txt;
            if (_calloutPool.Count > 0)
            {
                txt = _calloutPool.Pop();
                txt.gameObject.SetActive(true);
                NocturneUiKit.SetSmartText(txt, text, true);
                txt.color = col;
            }
            else
            {
                txt = NocturneUiKit.Text("Callout", _calloutLayer, text, 28, col, TextAnchor.MiddleCenter, true);
                NocturneUiKit.AddShadow(txt, Color.black, 2f, -2f);
                txt.rectTransform.sizeDelta = new Vector2(300f, 52f);
            }
            txt.transform.DOKill(false);
            txt.transform.localScale = Vector3.one * 0.6f;
            txt.transform.DOScale(Vector3.one * 1.08f, 0.16f).SetEase(Ease.OutBack).SetUpdate(true);
            _callouts.Add(new CalloutItem { Txt = txt, WorldPos = new Vector3(worldPos.x, worldPos.y, 0f), Age = 0f });
        }

        private void UpdateOffscreenArrows(Camera cam)
        {
            int used = 0;
            var enemies = ArenaDirector.Instance?.ActiveEnemies;
            if (enemies != null && NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing)
            {
                float sw = Screen.width;
                float sh = Screen.height;
                float margin = Mathf.Min(sw, sh) * 0.055f;
                Vector2 center = new Vector2(sw * 0.5f, sh * 0.5f);

                for (int i = 0; i < enemies.Count && used < _offscreenArrows.Count; i++)
                {
                    var e = enemies[i];
                    if (e == null || !e.IsAlive) continue;
                    Vector3 vp = cam.WorldToViewportPoint(e.ChestCenter);
                    if (vp.x >= 0.03f && vp.x <= 0.97f && vp.y >= 0.03f && vp.y <= 0.97f && vp.z > 0f)
                        continue;

                    Vector2 dir = new Vector2(vp.x - 0.5f, vp.y - 0.5f);
                    if (vp.z < 0f) dir = -dir;
                    if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
                    dir.Normalize();

                    float maxX = sw * 0.5f - margin;
                    float maxY = sh * 0.5f - margin;
                    float tx = Mathf.Abs(dir.x) > 0.001f ? maxX / Mathf.Abs(dir.x) : 99999f;
                    float ty = Mathf.Abs(dir.y) > 0.001f ? maxY / Mathf.Abs(dir.y) : 99999f;
                    float t = Mathf.Min(tx, ty);

                    var arrow = _offscreenArrows[used++];
                    arrow.gameObject.SetActive(true);
                    arrow.rectTransform.position = center + dir * t;
                    arrow.rectTransform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

                    if (e.IsBoss)
                    {
                        float pulse = 1.45f + Mathf.Sin(Time.unscaledTime * 8f) * 0.22f;
                        arrow.rectTransform.localScale = Vector3.one * pulse;
                        arrow.color = NocturneConfig.NeonGold;
                    }
                    else
                    {
                        arrow.rectTransform.localScale = Vector3.one * 0.88f;
                        arrow.color = e.Archetype == EnemyArchetype.Shooter ? NocturneConfig.NeonGold : new Color(1f, 0.30f, 0.42f, 0.85f);
                    }
                }
            }

            for (int i = used; i < _offscreenArrows.Count; i++)
                _offscreenArrows[i].gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_root.activeSelf) return;
            float dt = Time.unscaledDeltaTime;

            if (IsDialogueOpen && _dialogueLines != null && _dialogueIdx < _dialogueLines.Length)
            {
                var cur = _dialogueLines[_dialogueIdx];
                string full = cur.Text;
                if (_dialogueVisibleChars < full.Length)
                {
                    _dialogueCharTimer += dt * 46f;
                    int next = Mathf.Min(full.Length, Mathf.FloorToInt(_dialogueCharTimer));
                    if (next != _dialogueVisibleChars)
                    {
                        _dialogueVisibleChars = next;
                        NocturneUiKit.SetSmartText(_dialogueBody, full.Substring(0, _dialogueVisibleChars), false);
                    }
                    var activeRt = cur.IsEnemySide ? _rightPortRt : _leftPortRt;
                    activeRt.anchoredPosition = new Vector2(0f, Mathf.Sin(Time.unscaledTime * 22f) * 5f);
                }
                else
                {
                    _leftPortRt.anchoredPosition = Vector2.zero;
                    _rightPortRt.anchoredPosition = Vector2.zero;
                    _dialogueAutoTimer += dt;
                    if (_dialogueAutoTimer >= 3.0f) AdvanceDialogue();
                }

                var kb = Keyboard.current;
                if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame))
                    AdvanceDialogue();
            }

            if (_crosshair != null && _crosshair.gameObject.activeSelf)
            {
                bool showCrosshair = !MobileControls.IsActive;
                _crosshairImg.enabled = showCrosshair;
                if (showCrosshair && Mouse.current != null)
                {
                    _crosshair.position = Mouse.current.position.ReadValue();
                    _crosshair.Rotate(0, 0, -45f * dt);
                }
            }

            if (_bannerTimer > 0f)
            {
                _bannerTimer -= dt;
                if (_bannerTimer <= 0.35f) _bannerCg.alpha = Mathf.Clamp01(_bannerTimer / 0.35f);
                if (_bannerTimer <= 0f) _bannerRoot.SetActive(false);
            }

            // Smooth animated Special Power Bar fill + Soul Orb impact glow!
            if (_specialFill != null)
            {
                _displayedSpecial = Mathf.Lerp(_displayedSpecial, _targetSpecial, 1f - Mathf.Exp(-9.5f * dt));
                if (Mathf.Abs(_displayedSpecial - _targetSpecial) < 0.002f) _displayedSpecial = _targetSpecial;
                if (_specialPulse > 0f) _specialPulse = Mathf.Max(0f, _specialPulse - dt * 3.8f);
                UpdateSpecialVisuals(_displayedSpecial);
            }

            // Animate flying Soul Orbs arcing from slain enemies directly into the Special Bar!
            if (_soulOrbs.Count > 0 && _specialBarRt != null)
            {
                Vector2 endScr = _specialBarRt.position;
                for (int i = _soulOrbs.Count - 1; i >= 0; i--)
                {
                    var o = _soulOrbs[i];
                    o.Age += dt;
                    float p = Mathf.Clamp01(o.Age / o.Dur);
                    float ep = p * p * (3f - 2f * p); // smoothstep arc
                    float inv = 1f - ep;
                    Vector2 pos = inv * inv * o.StartScr + 2f * inv * ep * o.CtrlScr + ep * ep * endScr;
                    o.Img.rectTransform.position = pos;
                    float sc = Mathf.Lerp(1.15f, 0.55f, ep);
                    o.Img.rectTransform.localScale = Vector3.one * sc;
                    o.Img.color = Color.Lerp(NocturneConfig.HudBright, Color.white, ep * 0.7f);

                    if (p >= 1f)
                    {
                        o.Img.gameObject.SetActive(false);
                        _soulPool.Push(o.Img);
                        _soulOrbs.RemoveAt(i);
                        _specialPulse = 1f;
                        _specialBarRt.DOKill(false);
                        _specialBarRt.localScale = Vector3.one;
                        _specialBarRt.DOPunchScale(new Vector3(0.05f, 0.14f, 0f), 0.18f, 4, 0.6f).SetUpdate(true);
                        continue;
                    }
                    _soulOrbs[i] = o;
                }
            }

            if (_cachedCam == null) _cachedCam = Camera.main;
            if (_cachedCam == null) return;

            UpdateOffscreenArrows(_cachedCam);

            for (int i = _callouts.Count - 1; i >= 0; i--)
            {
                var c = _callouts[i];
                c.Age += dt;
                if (c.Age >= 0.72f)
                {
                    c.Txt.gameObject.SetActive(false);
                    _calloutPool.Push(c.Txt);
                    _callouts.RemoveAt(i);
                    continue;
                }
                c.WorldPos.y += dt * 1.3f;
                c.Txt.rectTransform.position = _cachedCam.WorldToScreenPoint(c.WorldPos);
                Color col = c.Txt.color; col.a = 1f - (c.Age / 0.72f); c.Txt.color = col;
                _callouts[i] = c;
            }
        }
    }
}
