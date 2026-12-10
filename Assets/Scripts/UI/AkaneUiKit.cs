using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AkaneGame
{
    [RequireComponent(typeof(CanvasScaler))]
    public class CyberResponsiveScaler : MonoBehaviour
    {
        private CanvasScaler _sc;
        private int _w, _h;

        private void Awake() { _sc = GetComponent<CanvasScaler>(); Apply(); }
        private void Update() { if (Screen.width != _w || Screen.height != _h) Apply(); }

        private void Apply()
        {
            if (_sc == null || Screen.width <= 0 || Screen.height <= 0) return;
            _w = Screen.width; _h = Screen.height;
            float aspect = (float)_w / _h;
            // Balanced 1600x900 mobile reference: comfortably bigger than 1920x1080 without feeling oversized!
            _sc.referenceResolution = new Vector2(1600f, 900f);
            _sc.matchWidthOrHeight = aspect < 1.65f ? 0.35f : 0.72f;
        }
    }

    // Dynamically fits UI root inside Screen.safeArea so notched iPhones / Dynamic Island / Home Indicator never overlap HUD or menus!
    public class CyberSafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rt;
        private Rect _lastSafe;
        private int _lastW, _lastH;

        private void Awake()
        {
            _rt = GetComponent<RectTransform>();
            Apply();
        }

        private void Update()
        {
            if (Screen.width != _lastW || Screen.height != _lastH || Screen.safeArea != _lastSafe)
                Apply();
        }

        private void Apply()
        {
            if (_rt == null || Screen.width <= 0 || Screen.height <= 0) return;
            _lastW = Screen.width;
            _lastH = Screen.height;
            _lastSafe = Screen.safeArea;

            Vector2 min = _lastSafe.position;
            Vector2 max = _lastSafe.position + _lastSafe.size;
            min.x = Mathf.Clamp01(min.x / _lastW);
            min.y = Mathf.Clamp01(min.y / _lastH);
            max.x = Mathf.Clamp01(max.x / _lastW);
            max.y = Mathf.Clamp01(max.y / _lastH);

            _rt.anchorMin = min;
            _rt.anchorMax = max;
            _rt.offsetMin = Vector2.zero;
            _rt.offsetMax = Vector2.zero;
        }
    }

    public static class AkaneUiKit
    {
        private static Font _body;
        private static Font _bold;

        public static Font BodyFont => _body ??= LoadOsFont(new[] { "Roboto", "Droid Sans", "Noto Sans", "Segoe UI", "Arial", "Microsoft YaHei", "PingFang SC" }, 24);
        public static Font BoldFont => _bold ??= LoadOsFont(new[] { "Roboto-Bold", "Roboto", "Droid Sans Bold", "Segoe UI Bold", "Arial Bold", "Microsoft YaHei Bold", "Arial" }, 28);

        private static Font LoadOsFont(string[] names, int size)
        {
            try { var f = Font.CreateDynamicFontFromOSFont(names, size); if (f != null) return f; }
            catch { }
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // Consistent crisp Unicode OS font across ALL 4 languages (prevents mismatched heights/widths between ASCII & Turkish rows!)
        public static Font ResolveFontFor(string content, bool bold)
        {
            return bold ? BoldFont : BodyFont;
        }

        public static RectTransform CreateRootCanvas()
        {
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }
            else if (EventSystem.current.GetComponent<InputSystemUIInputModule>() == null)
            {
                var old = EventSystem.current.GetComponent<StandaloneInputModule>();
                if (old != null) UnityEngine.Object.Destroy(old);
                EventSystem.current.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            var go = new GameObject("AkaneCanvas");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1600f, 900f);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            go.AddComponent<CyberResponsiveScaler>();
            go.AddComponent<GraphicRaycaster>();

            var safeGo = new GameObject("SafeAreaRoot");
            safeGo.transform.SetParent(go.transform, false);
            var safeRt = safeGo.AddComponent<RectTransform>();
            Stretch(safeRt);
            safeGo.AddComponent<CyberSafeAreaFitter>();

            return safeRt;
        }

        public static RectTransform Rect(string n, Transform p)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            return go.AddComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
        }

        public static void SetHeight(GameObject go, float h)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = h; le.preferredHeight = h; le.flexibleHeight = 0f;
            var rt = go.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
        }

        public static Image SharpPanel(string n, Transform p, Color fill, Color border, bool raycast = true, bool leftAccentStripe = false)
        {
            var rt = Rect(n, p);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = fill;
            img.raycastTarget = raycast;

            if (border.a > 0.01f)
            {
                var bRt = Rect("Border", rt);
                Stretch(bRt);
                var b = bRt.gameObject.AddComponent<Image>();
                b.sprite = CyberArt.SharpBorder;
                b.type = Image.Type.Sliced;
                b.color = border;
                b.raycastTarget = false;
            }

            if (leftAccentStripe)
            {
                var st = Rect("AccentStripe", rt);
                st.anchorMin = new Vector2(0, 0); st.anchorMax = new Vector2(0, 1);
                st.pivot = new Vector2(0, 0.5f);
                st.sizeDelta = new Vector2(7f, 0f);
                var stImg = st.gameObject.AddComponent<Image>();
                stImg.color = border;
                stImg.raycastTarget = false;
            }
            return img;
        }

        public static Image SlantedBar(string n, Transform p, Color fill, Color border)
        {
            var rt = Rect(n, p);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = CyberArt.SlantFill;
            img.type = Image.Type.Sliced;
            img.color = fill;
            img.raycastTarget = false;

            if (border.a > 0.01f)
            {
                var bRt = Rect("Border", rt);
                Stretch(bRt);
                var b = bRt.gameObject.AddComponent<Image>();
                b.sprite = CyberArt.SlantBorder;
                b.type = Image.Type.Sliced;
                b.color = border;
                b.raycastTarget = false;
            }
            return img;
        }

        public static Text Text(string n, Transform p, string content, int size, Color col,
            TextAnchor align = TextAnchor.MiddleCenter, bool bold = false, bool italic = false)
        {
            var rt = Rect(n, p);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = ResolveFontFor(content, bold);
            t.text = content;
            t.fontSize = size;
            t.fontStyle = bold && italic ? FontStyle.BoldAndItalic : (bold ? FontStyle.Bold : (italic ? FontStyle.Italic : FontStyle.Normal));
            t.color = col;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;
            return t;
        }

        public static void SetSmartText(Text t, string content, bool bold = true)
        {
            if (t == null) return;
            t.font = ResolveFontFor(content, bold);
            t.text = content;
        }

        public static void AddShadow(Graphic g, Color col, float x = 2f, float y = -2f)
        {
            var sh = g.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(col.r, col.g, col.b, 0.72f);
            sh.effectDistance = new Vector2(x, y);
        }

        // Clean zero-clip CyberButton: BestFit with VerticalWrapMode.Truncate so Unity actually shrinks text to fit cleanly!
        public static Button CyberButton(string n, Transform p, string label, Color accent, Action onClick, int fontSize = 24, TextAnchor align = TextAnchor.MiddleCenter, float leftTextPad = 14f, bool leftStripe = true)
        {
            var bg = SharpPanel(n, p, new Color(0.05f, 0.04f, 0.09f, 0.92f), accent, true, leftStripe);
            var btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            var cols = btn.colors;
            cols.normalColor = Color.white;
            cols.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            cols.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            btn.colors = cols;

            var lbl = Text("Lbl", bg.transform, label, fontSize, Color.white, align, true, false);
            lbl.resizeTextForBestFit = true;
            lbl.resizeTextMinSize = 10;
            lbl.resizeTextMaxSize = fontSize;
            lbl.horizontalOverflow = HorizontalWrapMode.Wrap;
            lbl.verticalOverflow = VerticalWrapMode.Truncate;
            AddShadow(lbl, accent, 1.5f, -1.5f);
            lbl.rectTransform.anchorMin = Vector2.zero; lbl.rectTransform.anchorMax = Vector2.one;
            float rightPad = align == TextAnchor.MiddleCenter ? leftTextPad : 16f;
            lbl.rectTransform.offsetMin = new Vector2(leftTextPad, 6f); lbl.rectTransform.offsetMax = new Vector2(-rightPad, -6f);

            btn.onClick.AddListener(() =>
            {
                AkaneAudio.Instance?.PlayUiClick();
                bg.transform.DOKill(false);
                bg.transform.localScale = Vector3.one;
                bg.transform.DOPunchScale(new Vector3(0.04f, -0.05f, 0f), 0.16f, 5, 0.7f).SetUpdate(true);
                onClick?.Invoke();
            });
            return btn;
        }

        // Mobile-Friendly Volume Slider inside a clean padded card — zero left/right overflow!
        public static void SliderRow(Transform parent, string title, float min, float max, float initial, Action<float> onChanged)
        {
            var card = SharpPanel($"Sl_{title}", parent, new Color(0.06f, 0.05f, 0.10f, 0.86f), new Color(1f, 1f, 1f, 0.10f), false, false);
            var row = card.rectTransform;
            SetHeight(row.gameObject, 96f);

            var lbl = Text("T", row, title, 20, new Color(0.94f, 0.94f, 0.98f), TextAnchor.MiddleLeft, true);
            lbl.resizeTextForBestFit = true; lbl.resizeTextMinSize = 11; lbl.resizeTextMaxSize = 20;
            lbl.verticalOverflow = VerticalWrapMode.Truncate;
            lbl.rectTransform.anchorMin = new Vector2(0.03f, 0.54f); lbl.rectTransform.anchorMax = new Vector2(0.76f, 0.94f);
            lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;

            var valTxt = Text("V", row, $"{Mathf.RoundToInt(initial * 100)}%", 20, AkaneConfig.AcidGreen, TextAnchor.MiddleRight, true);
            valTxt.resizeTextForBestFit = true; valTxt.resizeTextMinSize = 11; valTxt.resizeTextMaxSize = 20;
            valTxt.verticalOverflow = VerticalWrapMode.Truncate;
            valTxt.rectTransform.anchorMin = new Vector2(0.78f, 0.54f); valTxt.rectTransform.anchorMax = new Vector2(0.97f, 0.94f);
            valTxt.rectTransform.offsetMin = Vector2.zero; valTxt.rectTransform.offsetMax = Vector2.zero;

            Slider sl = null;
            var minusBtn = CyberButton("Minus", row, "-", AkaneConfig.CyberPurple, () =>
            {
                if (sl != null) sl.value = Mathf.Clamp(sl.value - 0.1f, min, max);
            }, 24, TextAnchor.MiddleCenter, 4f, false);
            var mr = minusBtn.GetComponent<RectTransform>();
            mr.anchorMin = new Vector2(0.03f, 0.10f); mr.anchorMax = new Vector2(0.11f, 0.50f);
            mr.offsetMin = Vector2.zero; mr.offsetMax = Vector2.zero;

            var plusBtn = CyberButton("Plus", row, "+", AkaneConfig.AcidGreen, () =>
            {
                if (sl != null) sl.value = Mathf.Clamp(sl.value + 0.1f, min, max);
            }, 24, TextAnchor.MiddleCenter, 4f, false);
            var pr = plusBtn.GetComponent<RectTransform>();
            pr.anchorMin = new Vector2(0.89f, 0.10f); pr.anchorMax = new Vector2(0.97f, 0.50f);
            pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;

            var sRt = Rect("Sl", row);
            sRt.anchorMin = new Vector2(0.135f, 0.14f); sRt.anchorMax = new Vector2(0.865f, 0.46f);
            sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;

            var bg = SharpPanel("Bg", sRt, new Color(0.12f, 0.10f, 0.18f, 0.95f), AkaneConfig.CyberPurple, true); Stretch(bg.rectTransform);
            var fa = Rect("FA", sRt); Stretch(fa, 4f);
            var fill = SharpPanel("Fill", fa, AkaneConfig.AcidGreen, Color.clear, false); Stretch(fill.rectTransform);
            var ha = Rect("HA", sRt); Stretch(ha, 12f);
            var hRt = Rect("H", ha); hRt.sizeDelta = new Vector2(32f, 32f);
            var hImg = hRt.gameObject.AddComponent<Image>(); hImg.sprite = CyberArt.CircleSharp; hImg.color = Color.white;

            sl = sRt.gameObject.AddComponent<Slider>();
            sl.minValue = min; sl.maxValue = max; sl.value = initial;
            sl.fillRect = fill.rectTransform; sl.handleRect = hRt; sl.targetGraphic = hImg;
            sl.onValueChanged.AddListener(v =>
            {
                valTxt.text = $"{Mathf.RoundToInt(v * 100)}%";
                onChanged?.Invoke(v);
            });
        }

        public static void ToggleRow(Transform parent, string title, bool initial, Action<bool> onChanged)
        {
            var card = SharpPanel($"Tg_{title}", parent, new Color(0.06f, 0.05f, 0.10f, 0.86f), new Color(1f, 1f, 1f, 0.10f), false, false);
            var row = card.rectTransform;
            SetHeight(row.gameObject, 66f);

            var lbl = Text("T", row, title, 20, new Color(0.94f, 0.94f, 0.98f), TextAnchor.MiddleLeft, true);
            lbl.resizeTextForBestFit = true; lbl.resizeTextMinSize = 11; lbl.resizeTextMaxSize = 20;
            lbl.verticalOverflow = VerticalWrapMode.Truncate;
            lbl.rectTransform.anchorMin = new Vector2(0.03f, 0.08f); lbl.rectTransform.anchorMax = new Vector2(0.68f, 0.92f);
            lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;

            bool st = initial;
            string onTxt = Loc.Current == GameLanguage.Turkish ? "AÇIK" : (Loc.Current == GameLanguage.German ? "AN" : (Loc.Current == GameLanguage.Chinese ? "开" : "ON"));
            string offTxt = Loc.Current == GameLanguage.Turkish ? "KAPALI" : (Loc.Current == GameLanguage.German ? "AUS" : (Loc.Current == GameLanguage.Chinese ? "关" : "OFF"));

            var box = SharpPanel("Box", row, st ? new Color(0.10f, 0.65f, 0.35f, 0.45f) : new Color(1, 1, 1, 0.06f),
                st ? AkaneConfig.AcidGreen : new Color(1, 1, 1, 0.25f), true);
            box.rectTransform.anchorMin = new Vector2(0.72f, 0.14f); box.rectTransform.anchorMax = new Vector2(0.97f, 0.86f);
            box.rectTransform.offsetMin = Vector2.zero; box.rectTransform.offsetMax = Vector2.zero;

            var stTxt = Text("St", box.transform, st ? onTxt : offTxt, 19, st ? Color.white : new Color(0.65f, 0.68f, 0.75f), TextAnchor.MiddleCenter, true);
            stTxt.resizeTextForBestFit = true; stTxt.resizeTextMinSize = 11; stTxt.resizeTextMaxSize = 19;
            stTxt.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(stTxt.rectTransform, 6f);

            var btn = box.gameObject.AddComponent<Button>();
            btn.targetGraphic = box;
            btn.onClick.AddListener(() =>
            {
                st = !st;
                AkaneAudio.Instance?.PlayUiClick();
                box.color = st ? new Color(0.10f, 0.65f, 0.35f, 0.45f) : new Color(1, 1, 1, 0.06f);
                SetSmartText(stTxt, st ? onTxt : offTxt, true);
                stTxt.color = st ? Color.white : new Color(0.65f, 0.68f, 0.75f);
                onChanged?.Invoke(st);
            });
        }
    }
}
