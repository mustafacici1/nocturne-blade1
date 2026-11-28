using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NocturneBlade
{
    // Full Multi-Touch Mobile Control Suite + Live Drag-and-Drop & Individual/Global Resize HUD Layout Editor!
    // Every button's normalized (x, y) position and individual + global scale persists permanently in NocturneSave!
    public class MobileControls : MonoBehaviour
    {
        public static MobileControls Instance { get; private set; }
        public static bool IsActive => true;
        public bool IsLayoutEditorOpen => _editorOpen;

        public Vector2 MoveInput => (_editorOpen || _joystick == null) ? Vector2.zero : _joystick.Direction;

        private class EditableSlot
        {
            public string Id;
            public RectTransform Rt;
            public Image SelectRing;
            public Image HitImg;
            public float DefX, DefY, BaseSize;
            public float CurX, CurY, CurScale;
            public bool IsJoystick;
        }

        private GameObject _root;
        private RectTransform _rootRt;
        private Image _joystickZoneImg;
        private VirtualJoystick _joystick;
        private RectTransform _joyRingRt;
        private RectTransform _joyKnobRt;
        private GameObject _pauseGo;

        private Image _qBg;
        private Image _qIcon;
        private Image _rBg;
        private Image _rIcon;
        private Image _blockBg;
        private Image _ammoRing;
        private Text _pauseTxt;

        // Live Interactive HUD Layout Editor state
        private readonly List<EditableSlot> _slots = new List<EditableSlot>(8);
        private int _selectedSlotIdx = 2; // Default select Block/Shield button when opening editor!
        private bool _editorOpen;
        private Action _onEditorClosed;
        private GameObject _editorBackdrop;
        private GameObject _editorToolbar;
        private Text _edHintTxt;
        private Text _edSelTxt;
        private Text _edAllTxt;
        private Text _edResetTxt;
        private Text _edSaveTxt;

        public void Initialize(RectTransform rootCanvas)
        {
            Instance = this;

            _rootRt = NocturneUiKit.Rect("MobileControls", rootCanvas);
            NocturneUiKit.Stretch(_rootRt);
            _root = _rootRt.gameObject;

            BuildEditorBackdrop(_rootRt);
            BuildLeftJoystick(_rootRt);
            BuildRightActionButtons(_rootRt);
            BuildMobilePauseButton(_rootRt);
            BuildEditorToolbar(_rootRt);

            ApplySavedLayout();

            NocturneEvents.OnStateChanged += OnState;
            NocturneEvents.OnSettingsChanged += RefreshVisibility;
            NocturneEvents.OnSpecialChanged += OnSpecial;
            NocturneEvents.OnBlockChanged += OnBlock;
            NocturneEvents.OnAmmoChanged += OnAmmo;
            NocturneEvents.OnLanguageChanged += RefreshLabels;

            RefreshLabels();
            RefreshVisibility();
        }

        private void OnDestroy()
        {
            NocturneEvents.OnStateChanged -= OnState;
            NocturneEvents.OnSettingsChanged -= RefreshVisibility;
            NocturneEvents.OnSpecialChanged -= OnSpecial;
            NocturneEvents.OnBlockChanged -= OnBlock;
            NocturneEvents.OnAmmoChanged -= OnAmmo;
            NocturneEvents.OnLanguageChanged -= RefreshLabels;
        }

        public void RefreshLabels()
        {
            if (_pauseTxt != null) NocturneUiKit.SetSmartText(_pauseTxt, "||", true);
            if (_edHintTxt != null) NocturneUiKit.SetSmartText(_edHintTxt, Loc.Get("hud_ed_hint"), true);
            if (_edResetTxt != null) NocturneUiKit.SetSmartText(_edResetTxt, Loc.Get("hud_ed_reset"), true);
            if (_edSaveTxt != null) NocturneUiKit.SetSmartText(_edSaveTxt, Loc.Get("hud_ed_save"), true);
            RefreshEditorReadout();
        }

        private void OnState(GameState s)
        {
            if (_editorOpen && s == GameState.Playing) CloseLayoutEditor(false);
            RefreshVisibility();
        }

        public void RefreshVisibility()
        {
            if (_root == null) return;
            if (_editorOpen)
            {
                _root.SetActive(true);
                _root.transform.SetAsLastSibling();
                return;
            }
            bool playing = NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing;
            bool dlgOpen = NocturneHud.Instance != null && NocturneHud.Instance.IsDialogueOpen;
            bool show = IsActive && playing && !dlgOpen;
            _root.SetActive(show);
            if (!show && _joystick != null) _joystick.ResetStick();
        }

        private void Update()
        {
            if (!IsActive || _root == null) return;
            if (_editorOpen)
            {
                if (!_root.activeSelf) _root.SetActive(true);
                return;
            }
            bool playing = NocturneBladeManager.Instance != null && NocturneBladeManager.Instance.State == GameState.Playing;
            bool dlgOpen = NocturneHud.Instance != null && NocturneHud.Instance.IsDialogueOpen;
            bool want = playing && !dlgOpen;
            if (_root.activeSelf != want)
            {
                _root.SetActive(want);
                if (!want && _joystick != null) _joystick.ResetStick();
            }
        }

        // =========================================================================
        // BUILD CONTROLS (NORMALIZED RESOLUTION-INDEPENDENT LAYOUT!)
        // =========================================================================
        private void BuildLeftJoystick(RectTransform rootRt)
        {
            // Invisible full left-side touch catcher (disabled while editing HUD layout)
            var padRt = NocturneUiKit.Rect("JoystickZone", rootRt);
            padRt.anchorMin = new Vector2(0f, 0f);
            padRt.anchorMax = new Vector2(0.42f, 0.58f);
            padRt.offsetMin = Vector2.zero;
            padRt.offsetMax = Vector2.zero;
            _joystickZoneImg = padRt.gameObject.AddComponent<Image>();
            _joystickZoneImg.color = new Color(0f, 0f, 0f, 0.004f);
            _joystickZoneImg.raycastTarget = true;

            _joyRingRt = NocturneUiKit.Rect("Joystick", rootRt);
            _joyRingRt.pivot = new Vector2(0.5f, 0.5f);
            _joyRingRt.sizeDelta = new Vector2(188f, 188f);

            var ringBg = _joyRingRt.gameObject.AddComponent<Image>();
            ringBg.sprite = CyberArt.CircleSharp;
            ringBg.color = new Color(0.05f, 0.04f, 0.09f, 0.52f);
            ringBg.raycastTarget = false;

            var ringRim = NocturneUiKit.Rect("JoyRim", _joyRingRt).gameObject.AddComponent<Image>();
            NocturneUiKit.Stretch(ringRim.rectTransform);
            ringRim.sprite = CyberArt.ShockRing;
            ringRim.color = NocturneConfig.HudBorder;
            ringRim.raycastTarget = false;

            _joyKnobRt = NocturneUiKit.Rect("JoyKnob", _joyRingRt);
            _joyKnobRt.anchorMin = new Vector2(0.5f, 0.5f);
            _joyKnobRt.anchorMax = new Vector2(0.5f, 0.5f);
            _joyKnobRt.sizeDelta = new Vector2(76f, 76f);
            var knobImg = _joyKnobRt.gameObject.AddComponent<Image>();
            knobImg.sprite = CyberArt.CircleSharp;
            knobImg.color = new Color(0.85f, 0.72f, 1.0f, 0.88f);
            knobImg.raycastTarget = false;

            _joystick = padRt.gameObject.AddComponent<VirtualJoystick>();
            _joystick.Setup(rootRt, _joyRingRt, _joyKnobRt, 76f);

            RegisterEditableSlot("Joystick", _joyRingRt, ringBg, 0.115f, 0.19f, 188f, true);
        }

        private void BuildRightActionButtons(RectTransform rootRt)
        {
            Color theme = NocturneConfig.HudPrimary;
            Color bright = NocturneConfig.HudBright;
            Color crimson = NocturneConfig.NeonPink;

            // 1) Primary SLASH button
            CreateIconButton(rootRt, "BtnSlash", 0.915f, 0.165f, 132f, CyberArt.ArtYatagan, crimson,
                () => NocturnePlayer.Instance?.TryKatanaSlash(), out _);

            // 2) BLOCK / SHIELD button
            _blockBg = CreateIconButton(rootRt, "BtnBlock", 0.822f, 0.145f, 104f, CyberArt.IconShield, theme,
                () => NocturnePlayer.Instance?.TryActivateBlock(), out _);

            // 3) DASH / EVADE button
            CreateIconButton(rootRt, "BtnDash", 0.838f, 0.295f, 96f, CyberArt.IconBolt, theme,
                () => NocturnePlayer.Instance?.TryMobileDash(), out _);

            // 4) FIREBALL CAST button
            Sprite fireIcon = (KaraKilicAssetBank.FireBall != null && KaraKilicAssetBank.FireBall.Length > 0)
                ? KaraKilicAssetBank.FireBall[0] : CyberArt.ArtPistov;
            _ammoRing = CreateIconButton(rootRt, "BtnFire", 0.922f, 0.345f, 106f, fireIcon, theme,
                () => NocturnePlayer.Instance?.TryCastFireball(), out _);

            // 5) 1-Bar Special Dash & 3-Bar Ultimate Buttons
            _qBg = CreateIconButton(rootRt, "BtnSpec1", 0.775f, 0.395f, 84f, CyberArt.IconCrescent, bright,
                () => NocturnePlayer.Instance?.TryDragonSlash(), out _qIcon);

            _rBg = CreateIconButton(rootRt, "BtnSpec3", 0.845f, 0.455f, 86f, CyberArt.IconCrown, bright,
                () => NocturnePlayer.Instance?.TryDragonSlayer(), out _rIcon);
        }

        private void BuildMobilePauseButton(RectTransform rootRt)
        {
            var pRt = NocturneUiKit.Rect("MobilePause", rootRt);
            pRt.anchorMin = new Vector2(0.5f, 1f);
            pRt.anchorMax = new Vector2(0.5f, 1f);
            pRt.pivot = new Vector2(0.5f, 1f);
            pRt.anchoredPosition = new Vector2(0f, -18f);
            pRt.sizeDelta = new Vector2(68f, 48f);
            _pauseGo = pRt.gameObject;

            var bg = NocturneUiKit.SharpPanel("PauseBg", pRt, NocturneConfig.HudPanel, NocturneConfig.HudBorder, false, false);
            NocturneUiKit.Stretch(bg.rectTransform);
            _pauseTxt = NocturneUiKit.Text("PT", bg.transform, "||", 22, Color.white, TextAnchor.MiddleCenter, true);
            NocturneUiKit.Stretch(_pauseTxt.rectTransform);

            var trigger = bg.gameObject.AddComponent<InstantTouchButton>();
            trigger.Initialize(bg.transform, () => NocturneBladeManager.Instance?.SetPaused(true));
        }

        private Image CreateIconButton(RectTransform parent, string name, float defX, float defY, float size, Sprite icon, Color accent, Action onPress, out Image iconImg)
        {
            var rt = NocturneUiKit.Rect(name, parent);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);

            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = CyberArt.CircleSharp;
            bg.color = new Color(0.06f, 0.05f, 0.09f, 0.68f);
            bg.raycastTarget = true;

            var rim = NocturneUiKit.Rect("Rim", rt).gameObject.AddComponent<Image>();
            NocturneUiKit.Stretch(rim.rectTransform);
            rim.sprite = CyberArt.ShockRing;
            rim.color = new Color(accent.r, accent.g, accent.b, 0.85f);
            rim.raycastTarget = false;

            iconImg = null;
            if (icon != null)
            {
                var icRt = NocturneUiKit.Rect("Icon", rt);
                icRt.anchorMin = new Vector2(0.18f, 0.18f);
                icRt.anchorMax = new Vector2(0.82f, 0.82f);
                icRt.offsetMin = Vector2.zero; icRt.offsetMax = Vector2.zero;
                var ic = icRt.gameObject.AddComponent<Image>();
                ic.sprite = icon;
                ic.color = Color.white;
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                iconImg = ic;
            }

            var trigger = rt.gameObject.AddComponent<InstantTouchButton>();
            trigger.Initialize(rt, onPress);

            RegisterEditableSlot(name, rt, bg, defX, defY, size, false);
            return bg;
        }

        private void RegisterEditableSlot(string id, RectTransform rt, Image hitImg, float defX, float defY, float baseSize, bool isJoy)
        {
            var selRt = NocturneUiKit.Rect("EditRing", rt);
            NocturneUiKit.Stretch(selRt, -8f);
            var selImg = selRt.gameObject.AddComponent<Image>();
            selImg.sprite = CyberArt.ShockRing;
            selImg.color = new Color(0.82f, 0.72f, 1f, 0.7f);
            selImg.raycastTarget = false;
            selImg.enabled = false;

            int idx = _slots.Count;
            var slot = new EditableSlot
            {
                Id = id,
                Rt = rt,
                SelectRing = selImg,
                HitImg = hitImg,
                DefX = defX,
                DefY = defY,
                BaseSize = baseSize,
                CurX = defX,
                CurY = defY,
                CurScale = 1f,
                IsJoystick = isJoy
            };
            _slots.Add(slot);

            var drag = rt.gameObject.AddComponent<HudDragHandle>();
            drag.Setup(this, idx);
        }

        // =========================================================================
        // INTERACTIVE LIVE DRAG & RESIZE HUD LAYOUT EDITOR
        // =========================================================================
        private void BuildEditorBackdrop(RectTransform rootRt)
        {
            var bgRt = NocturneUiKit.Rect("HudEditorBackdrop", rootRt);
            NocturneUiKit.Stretch(bgRt);
            var bg = bgRt.gameObject.AddComponent<Image>();
            bg.color = new Color(0.02f, 0.015f, 0.05f, 0.72f);
            bg.raycastTarget = true;
            _editorBackdrop = bgRt.gameObject;
            _editorBackdrop.SetActive(false);
        }

        private void BuildEditorToolbar(RectTransform rootRt)
        {
            var bar = NocturneUiKit.SharpPanel("HudEditorBar", rootRt, new Color(0.05f, 0.04f, 0.10f, 0.96f), NocturneConfig.HudPrimary, true, false);
            bar.rectTransform.anchorMin = new Vector2(0.05f, 0.80f);
            bar.rectTransform.anchorMax = new Vector2(0.95f, 0.985f);
            bar.rectTransform.offsetMin = Vector2.zero;
            bar.rectTransform.offsetMax = Vector2.zero;
            _editorToolbar = bar.gameObject;

            _edHintTxt = NocturneUiKit.Text("EdHint", bar.transform, Loc.Get("hud_ed_hint"), 18, NocturneConfig.HudBright, TextAnchor.MiddleCenter, true);
            _edHintTxt.resizeTextForBestFit = true; _edHintTxt.resizeTextMinSize = 11; _edHintTxt.resizeTextMaxSize = 18;
            _edHintTxt.rectTransform.anchorMin = new Vector2(0.02f, 0.66f); _edHintTxt.rectTransform.anchorMax = new Vector2(0.98f, 0.96f);
            _edHintTxt.rectTransform.offsetMin = Vector2.zero; _edHintTxt.rectTransform.offsetMax = Vector2.zero;

            var row = NocturneUiKit.Rect("EdControls", bar.transform);
            row.anchorMin = new Vector2(0.02f, 0.10f); row.anchorMax = new Vector2(0.98f, 0.62f);
            row.offsetMin = Vector2.zero; row.offsetMax = Vector2.zero;
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f; hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            // Individual Selected Button Size [-] [SEÇİLİ 100%] [+]
            BuildMiniStepper(row, "SelStep", out _edSelTxt,
                () => AdjustSelectedScale(-0.10f),
                () => AdjustSelectedScale(+0.10f), NocturneConfig.AcidGreen);

            // Global All Buttons Size [-] [TOPLU 100%] [+]
            BuildMiniStepper(row, "AllStep", out _edAllTxt,
                () => AdjustGlobalScale(-0.05f),
                () => AdjustGlobalScale(+0.05f), NocturneConfig.HudPrimary);

            var resetBtn = NocturneUiKit.CyberButton("EdReset", row, Loc.Get("hud_ed_reset"), NocturneConfig.NeonGold, ResetLayoutToDefaults, 19, TextAnchor.MiddleCenter, 8f, false);
            _edResetTxt = resetBtn.GetComponentInChildren<Text>();

            var saveBtn = NocturneUiKit.CyberButton("EdSave", row, Loc.Get("hud_ed_save"), NocturneConfig.AcidGreen, () => CloseLayoutEditor(true), 20, TextAnchor.MiddleCenter, 8f, false);
            _edSaveTxt = saveBtn.GetComponentInChildren<Text>();

            _editorToolbar.SetActive(false);
        }

        private static void BuildMiniStepper(Transform parent, string name, out Text valTxt, Action onMinus, Action onPlus, Color accent)
        {
            var box = NocturneUiKit.SharpPanel(name, parent, new Color(0.08f, 0.06f, 0.14f, 0.92f), accent, false, false);

            var mBtn = NocturneUiKit.CyberButton("M", box.transform, "-", accent, onMinus, 24, TextAnchor.MiddleCenter, 4f, false);
            var mr = mBtn.GetComponent<RectTransform>();
            mr.anchorMin = new Vector2(0.02f, 0.08f); mr.anchorMax = new Vector2(0.24f, 0.92f);
            mr.offsetMin = Vector2.zero; mr.offsetMax = Vector2.zero;

            valTxt = NocturneUiKit.Text("V", box.transform, "100%", 18, Color.white, TextAnchor.MiddleCenter, true);
            valTxt.resizeTextForBestFit = true; valTxt.resizeTextMinSize = 10; valTxt.resizeTextMaxSize = 18;
            valTxt.rectTransform.anchorMin = new Vector2(0.25f, 0.05f); valTxt.rectTransform.anchorMax = new Vector2(0.75f, 0.95f);
            valTxt.rectTransform.offsetMin = Vector2.zero; valTxt.rectTransform.offsetMax = Vector2.zero;

            var pBtn = NocturneUiKit.CyberButton("P", box.transform, "+", accent, onPlus, 24, TextAnchor.MiddleCenter, 4f, false);
            var pr = pBtn.GetComponent<RectTransform>();
            pr.anchorMin = new Vector2(0.76f, 0.08f); pr.anchorMax = new Vector2(0.98f, 0.92f);
            pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;
        }

        public void OpenLayoutEditor(Action onClosed = null)
        {
            _editorOpen = true;
            _onEditorClosed = onClosed;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();

            if (_editorBackdrop != null) _editorBackdrop.SetActive(true);
            if (_editorToolbar != null) { _editorToolbar.SetActive(true); _editorToolbar.transform.SetAsLastSibling(); }
            if (_pauseGo != null) _pauseGo.SetActive(false);
            if (_joystickZoneImg != null) _joystickZoneImg.raycastTarget = false;
            if (_joystick != null) _joystick.ResetStick();

            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].HitImg != null) _slots[i].HitImg.raycastTarget = true;
                if (_slots[i].SelectRing != null) _slots[i].SelectRing.enabled = true;
            }
            ApplySlotTransforms();
            SelectSlot(Mathf.Clamp(_selectedSlotIdx, 0, _slots.Count - 1));
        }

        public void CloseLayoutEditor(bool saveChanges)
        {
            if (saveChanges)
            {
                for (int i = 0; i < _slots.Count; i++)
                {
                    var s = _slots[i];
                    NocturneSave.SetControlLayout(s.Id, s.CurX, s.CurY, s.CurScale);
                }
                NocturneSave.Save();
            }
            else
            {
                ApplySavedLayout();
            }

            _editorOpen = false;
            if (_editorBackdrop != null) _editorBackdrop.SetActive(false);
            if (_editorToolbar != null) _editorToolbar.SetActive(false);
            if (_pauseGo != null) _pauseGo.SetActive(true);
            if (_joystickZoneImg != null) _joystickZoneImg.raycastTarget = true;

            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].SelectRing != null) _slots[i].SelectRing.enabled = false;
                if (_slots[i].IsJoystick && _slots[i].HitImg != null) _slots[i].HitImg.raycastTarget = false;
            }
            ApplySlotTransforms();
            RefreshVisibility();

            var cb = _onEditorClosed;
            _onEditorClosed = null;
            cb?.Invoke();
        }

        private void SelectSlot(int idx)
        {
            _selectedSlotIdx = Mathf.Clamp(idx, 0, _slots.Count - 1);
            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].SelectRing == null) continue;
                bool sel = (i == _selectedSlotIdx);
                _slots[i].SelectRing.color = sel ? NocturneConfig.AcidGreen : new Color(0.80f, 0.70f, 1f, 0.45f);
            }
            RefreshEditorReadout();
        }

        private void AdjustSelectedScale(float delta)
        {
            if (_selectedSlotIdx < 0 || _selectedSlotIdx >= _slots.Count) return;
            var s = _slots[_selectedSlotIdx];
            s.CurScale = Mathf.Clamp(Mathf.Round((s.CurScale + delta) * 20f) / 20f, 0.60f, 1.60f);
            ApplySlotTransforms();
            RefreshEditorReadout();
        }

        private void AdjustGlobalScale(float delta)
        {
            float g = NocturneSave.Data.Settings.HudGlobalScale;
            NocturneSave.Data.Settings.HudGlobalScale = Mathf.Clamp(Mathf.Round((g + delta) * 20f) / 20f, 0.70f, 1.40f);
            ApplySlotTransforms();
            RefreshEditorReadout();
        }

        private void ResetLayoutToDefaults()
        {
            NocturneSave.ResetControlLayouts();
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].CurX = _slots[i].DefX;
                _slots[i].CurY = _slots[i].DefY;
                _slots[i].CurScale = 1f;
            }
            ApplySlotTransforms();
            RefreshEditorReadout();
        }

        private void RefreshEditorReadout()
        {
            if (_edSelTxt != null && _selectedSlotIdx >= 0 && _selectedSlotIdx < _slots.Count)
            {
                int pct = Mathf.RoundToInt(_slots[_selectedSlotIdx].CurScale * 100f);
                NocturneUiKit.SetSmartText(_edSelTxt, $"{Loc.Get("hud_ed_sel")}: {pct}%", true);
            }
            if (_edAllTxt != null)
            {
                int gPct = Mathf.RoundToInt(NocturneSave.Data.Settings.HudGlobalScale * 100f);
                NocturneUiKit.SetSmartText(_edAllTxt, $"{Loc.Get("hud_ed_all")}: {gPct}%", true);
            }
        }

        public void ApplySavedLayout()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                var s = _slots[i];
                var saved = NocturneSave.GetControlLayout(s.Id);
                if (saved != null)
                {
                    s.CurX = Mathf.Clamp(saved.NormX, 0.05f, 0.95f);
                    s.CurY = Mathf.Clamp(saved.NormY, 0.07f, 0.78f);
                    s.CurScale = Mathf.Clamp(saved.Scale, 0.60f, 1.60f);
                }
                else
                {
                    s.CurX = s.DefX;
                    s.CurY = s.DefY;
                    s.CurScale = 1f;
                }
            }
            ApplySlotTransforms();
        }

        private void ApplySlotTransforms()
        {
            float global = Mathf.Clamp(NocturneSave.Data.Settings.HudGlobalScale, 0.70f, 1.40f);
            for (int i = 0; i < _slots.Count; i++)
            {
                var s = _slots[i];
                if (s.Rt == null) continue;
                s.Rt.anchorMin = new Vector2(s.CurX, s.CurY);
                s.Rt.anchorMax = new Vector2(s.CurX, s.CurY);
                s.Rt.anchoredPosition = Vector2.zero;
                float finalSize = s.BaseSize * s.CurScale * global;
                s.Rt.sizeDelta = new Vector2(finalSize, finalSize);

                if (s.IsJoystick && _joystick != null)
                {
                    float scaleFactor = s.CurScale * global;
                    if (_joyKnobRt != null) _joyKnobRt.sizeDelta = new Vector2(76f * scaleFactor, 76f * scaleFactor);
                    _joystick.SetRestNormalized(new Vector2(s.CurX, s.CurY), 76f * scaleFactor);
                }
            }
        }

        private void OnDragSlot(int idx, PointerEventData e)
        {
            if (!_editorOpen || idx < 0 || idx >= _slots.Count) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rootRt, e.position, e.pressEventCamera, out Vector2 local))
            {
                Vector2 sz = _rootRt.rect.size;
                if (sz.x <= 1f || sz.y <= 1f) return;
                float nx = Mathf.Clamp((local.x + sz.x * 0.5f) / sz.x, 0.05f, 0.95f);
                float ny = Mathf.Clamp((local.y + sz.y * 0.5f) / sz.y, 0.07f, 0.78f);
                _slots[idx].CurX = nx;
                _slots[idx].CurY = ny;
                ApplySlotTransforms();
            }
        }

        private void OnSpecial(float val)
        {
            bool qReady = val >= 1f;
            bool rReady = val >= 2.99f;
            if (_qBg != null) _qBg.color = qReady ? new Color(0.46f, 0.16f, 0.78f, 0.90f) : new Color(0.05f, 0.04f, 0.09f, 0.42f);
            if (_qIcon != null) _qIcon.color = qReady ? Color.white : new Color(0.55f, 0.55f, 0.65f, 0.42f);
            if (_rBg != null) _rBg.color = rReady ? new Color(0.68f, 0.14f, 0.42f, 0.92f) : new Color(0.05f, 0.04f, 0.09f, 0.42f);
            if (_rIcon != null) _rIcon.color = rReady ? Color.white : new Color(0.55f, 0.55f, 0.65f, 0.42f);
        }

        private void OnBlock(bool isBlocking, float readyNorm)
        {
            if (_blockBg == null) return;
            _blockBg.color = isBlocking
                ? new Color(0.48f, 0.22f, 0.80f, 0.90f)
                : (readyNorm >= 0.99f ? new Color(0.06f, 0.05f, 0.09f, 0.68f) : new Color(0.04f, 0.04f, 0.06f, 0.38f));
        }

        private void OnAmmo(int cur, int max, float rel)
        {
            if (_ammoRing == null) return;
            _ammoRing.color = cur > 0 ? new Color(0.08f, 0.05f, 0.09f, 0.72f) : new Color(0.04f, 0.03f, 0.06f, 0.36f);
        }

        // Drag handle active ONLY while HUD Layout Editor is open
        private class HudDragHandle : MonoBehaviour, IPointerDownHandler, IDragHandler
        {
            private MobileControls _owner;
            private int _slotIdx;

            public void Setup(MobileControls owner, int idx)
            {
                _owner = owner;
                _slotIdx = idx;
            }

            public void OnPointerDown(PointerEventData e)
            {
                if (_owner != null && _owner.IsLayoutEditorOpen)
                    _owner.SelectSlot(_slotIdx);
            }

            public void OnDrag(PointerEventData e)
            {
                if (_owner != null && _owner.IsLayoutEditorOpen)
                    _owner.OnDragSlot(_slotIdx, e);
            }
        }

        // Instant zero-latency press trigger for action buttons (ignored while HUD Layout Editor is open!)
        private class InstantTouchButton : MonoBehaviour, IPointerDownHandler
        {
            private Transform _target;
            private Action _cb;

            public void Initialize(Transform target, Action cb)
            {
                _target = target;
                _cb = cb;
            }

            public void OnPointerDown(PointerEventData eventData)
            {
                if (MobileControls.Instance != null && MobileControls.Instance.IsLayoutEditorOpen) return;
                if (_target != null)
                {
                    _target.DOKill(false);
                    _target.localScale = Vector3.one;
                    _target.DOPunchScale(Vector3.one * -0.16f, 0.14f, 4, 0.6f).SetUpdate(true);
                }
                _cb?.Invoke();
            }
        }

        // Buttery-Smooth Dynamic-Follow Multi-Touch Virtual Joystick (works with any custom resting position!)
        private class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            public Vector2 Direction { get; private set; }

            private RectTransform _canvasRoot;
            private RectTransform _ring;
            private RectTransform _knob;
            private float _radius;
            private int _activePointerId = int.MinValue;
            private Vector2 _restNorm = new Vector2(0.115f, 0.19f);
            private Vector2 _activeCenterLocal; // in _canvasRoot local coords
            private Vector2 _targetDir;
            private Vector2 _targetKnob;
            private bool _isDragging;

            public void Setup(RectTransform canvasRoot, RectTransform ring, RectTransform knob, float radius)
            {
                _canvasRoot = canvasRoot;
                _ring = ring;
                _knob = knob;
                _radius = radius;
            }

            public void SetRestNormalized(Vector2 norm, float radius)
            {
                _restNorm = norm;
                _radius = Mathf.Max(40f, radius);
                if (!_isDragging && _ring != null)
                {
                    _ring.anchorMin = _restNorm;
                    _ring.anchorMax = _restNorm;
                    _ring.anchoredPosition = Vector2.zero;
                }
            }

            public void ResetStick()
            {
                _activePointerId = int.MinValue;
                _isDragging = false;
                _targetDir = Vector2.zero;
                _targetKnob = Vector2.zero;
                Direction = Vector2.zero;
                if (_knob != null) _knob.anchoredPosition = Vector2.zero;
                if (_ring != null)
                {
                    _ring.anchorMin = _restNorm;
                    _ring.anchorMax = _restNorm;
                    _ring.anchoredPosition = Vector2.zero;
                }
            }

            private void Update()
            {
                float dt = Time.unscaledDeltaTime;
                float smooth = 1f - Mathf.Exp(-26f * dt);
                Direction = Vector2.Lerp(Direction, _targetDir, smooth);
                if (Direction.sqrMagnitude < 0.0004f && _targetDir.sqrMagnitude < 0.0004f) Direction = Vector2.zero;

                if (_knob != null)
                    _knob.anchoredPosition = Vector2.Lerp(_knob.anchoredPosition, _targetKnob, 1f - Mathf.Exp(-30f * dt));

                if (!_isDragging && _ring != null && (MobileControls.Instance == null || !MobileControls.Instance.IsLayoutEditorOpen))
                {
                    _ring.anchoredPosition = Vector2.Lerp(_ring.anchoredPosition, Vector2.zero, 1f - Mathf.Exp(-18f * dt));
                }
            }

            private Vector2 RestLocalPos()
            {
                Vector2 sz = _canvasRoot.rect.size;
                return new Vector2((_restNorm.x - 0.5f) * sz.x, (_restNorm.y - 0.5f) * sz.y);
            }

            public void OnPointerDown(PointerEventData e)
            {
                if (_activePointerId != int.MinValue || (MobileControls.Instance != null && MobileControls.Instance.IsLayoutEditorOpen)) return;
                _activePointerId = e.pointerId;
                _isDragging = true;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRoot, e.position, e.pressEventCamera, out Vector2 local))
                {
                    Vector2 sz = _canvasRoot.rect.size;
                    float minX = -sz.x * 0.5f + 96f;
                    float maxX = -sz.x * 0.08f;
                    float minY = -sz.y * 0.5f + 96f;
                    float maxY = sz.y * 0.12f;
                    _activeCenterLocal = new Vector2(Mathf.Clamp(local.x, minX, maxX), Mathf.Clamp(local.y, minY, maxY));
                    _ring.anchoredPosition = _activeCenterLocal - RestLocalPos();
                }
                _targetKnob = Vector2.zero;
                _targetDir = Vector2.zero;
                OnDrag(e);
            }

            public void OnDrag(PointerEventData e)
            {
                if (e.pointerId != _activePointerId || !_isDragging) return;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRoot, e.position, e.pressEventCamera, out Vector2 local))
                {
                    Vector2 delta = local - _activeCenterLocal;
                    float dist = delta.magnitude;

                    // Dynamic-follow ring: smoothly follows when thumb extends past radius so reversing direction is instant!
                    if (dist > _radius)
                    {
                        Vector2 pullDir = delta / dist;
                        Vector2 sz = _canvasRoot.rect.size;
                        Vector2 nextCenter = local - pullDir * _radius;
                        nextCenter.x = Mathf.Clamp(nextCenter.x, -sz.x * 0.5f + 96f, -sz.x * 0.08f);
                        nextCenter.y = Mathf.Clamp(nextCenter.y, -sz.y * 0.5f + 96f, sz.y * 0.12f);
                        _activeCenterLocal = nextCenter;
                        _ring.anchoredPosition = _activeCenterLocal - RestLocalPos();
                        delta = local - _activeCenterLocal;
                        dist = delta.magnitude;
                    }

                    Vector2 clamped = dist > _radius ? (delta / dist) * _radius : delta;
                    _targetKnob = clamped;

                    float rawMag = Mathf.Clamp01(dist / _radius);
                    const float dead = 0.07f;
                    if (rawMag <= dead)
                    {
                        _targetDir = Vector2.zero;
                    }
                    else
                    {
                        float t = (rawMag - dead) / (1f - dead);
                        float curved = Mathf.Pow(t, 1.15f);
                        _targetDir = (delta / dist) * curved;
                    }
                }
            }

            public void OnPointerUp(PointerEventData e)
            {
                if (e.pointerId != _activePointerId) return;
                _activePointerId = int.MinValue;
                _isDragging = false;
                _targetDir = Vector2.zero;
                _targetKnob = Vector2.zero;
            }
        }
    }
}
