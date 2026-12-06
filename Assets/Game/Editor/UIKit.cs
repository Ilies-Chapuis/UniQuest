using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UniQuest.UI;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Fabrique d'éléments d'UI
    public static class UIKit
    {
        public const float RefWidth = 960f;
        public const float RefHeight = 540f;

        public static TMP_FontAsset Font;
        public static UITheme Theme;
        public static Sprite Panel, Highlight, BarBack, White, Cursor, Arrow;

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        // Place un élément
        public static RectTransform Place(RectTransform rt, float ax, float ay, float px, float py, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
            rt.pivot = new Vector2(px, py);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        // Étire sur le parent
        public static RectTransform Fill(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Canvas Canvas(string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.layer = 5;
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static void EventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        public static Image Image(Transform parent, string name, Sprite sprite, Color color, bool sliced = false, bool raycast = false)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycast;
            if (sliced) img.type = UnityEngine.UI.Image.Type.Sliced;
            return img;
        }

        // Un cadre de panneau
        public static Image PanelBox(Transform parent, string name)
        {
            return Image(parent, name, Panel, Color.white, sliced: true, raycast: true);
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size = 16, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, Color? color = null)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font != null) t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color ?? Theme.text;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        // Un bouton de menu
        public static Button MenuButton(Transform parent, string name, string label, float height = 28, float fontSize = 18,
                                        TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, float labelPadding = 12)
        {
            var rt = Rect(name, parent);
            var hit = rt.gameObject.AddComponent<Image>();
            hit.sprite = White;
            hit.color = new Color(1f, 1f, 1f, 0f);
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.transition = Selectable.Transition.None;

            var highlight = Image(rt, "Highlight", Highlight, Color.white, sliced: true);
            Fill(highlight.rectTransform);
            highlight.enabled = false;

            var text = Text(rt, "Label", label, fontSize, align);
            Fill(text.rectTransform, labelPadding, 0, 6, 0);

            var mb = rt.gameObject.AddComponent<UniQuest.UI.MenuButton>();
            Set(mb, "theme", Theme);
            Set(mb, "labels", new UnityEngine.Object[] { text });
            Set(mb, "selectedBackground", highlight);

            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            return button;
        }

        public static TextMeshProUGUI LabelOf(Button b)
        {
            return b.transform.Find("Label").GetComponent<TextMeshProUGUI>();
        }

        public static VerticalLayoutGroup VerticalList(RectTransform rt, float spacing = 2, int padding = 0)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.childAlignment = TextAnchor.UpperLeft;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HorizontalList(RectTransform rt, float spacing = 8)
        {
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            return h;
        }

        // Barre PV / PM / XP
        public static StatBar Bar(Transform parent, string name, StatBar.BarKind kind, bool withText)
        {
            var back = Image(parent, name, BarBack, Color.white, sliced: true);
            var root = back.rectTransform;

            var trail = Filled(root, "Trail", new Color(1f, 1f, 1f, 0.55f));
            var fill = Filled(root, "Fill", Color.white);

            var bar = root.gameObject.AddComponent<StatBar>();
            Set(bar, "fill", fill);
            Set(bar, "trail", trail);
            Set(bar, "kind", kind);
            Set(bar, "theme", Theme);

            if (withText)
            {
                var t = Text(root.parent, name + "Value", "0/0", 14, TextAlignmentOptions.MidlineRight);
                Set(bar, "valueText", t);
            }
            return bar;
        }

        private static Image Filled(RectTransform parent, string name, Color color)
        {
            var img = Image(parent, name, White, color);
            img.type = UnityEngine.UI.Image.Type.Filled;
            img.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            img.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;
            img.fillAmount = 1f;
            Fill(img.rectTransform, 4, 4, 4, 4);
            return img;
        }

        // Range une barre et son texte sur une ligne
        public static StatBar BarRow(Transform parent, string label, StatBar.BarKind kind, float y, float width, float barHeight = 12, bool withText = true)
        {
            var row = Rect(label + "Row", parent);
            Place(row, 0f, 1f, 0f, 1f, 12, y, width, barHeight + 4);
            var l = Text(row, "Label", label, 14, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            Place(l.rectTransform, 0f, 0.5f, 0f, 0.5f, 0, 0, 28, barHeight + 4);
            var bar = Bar(row, "Bar", kind, withText);
            // La place du texte « 12/40 » à droite
            float barWidth = width - 30;
            if (withText)
            {
                barWidth -= 62;
            }
            Place(bar.GetComponent<RectTransform>(), 0f, 0.5f, 0f, 0.5f, 30, 0, barWidth, barHeight);
            if (withText)
            {
                var t = row.Find("BarValue").GetComponent<RectTransform>();
                Place(t, 1f, 0.5f, 1f, 0.5f, 0, 0, 60, barHeight + 4);
            }
            return bar;
        }

        // Le curseur doré qui suit la sélection
        public static void SelectionCursor(Transform canvas)
        {
            var img = Image(canvas, "Cursor", Cursor, Color.white);
            var rt = img.rectTransform;
            rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(12, 14);
            img.preserveAspect = true;
            img.gameObject.AddComponent<UniQuest.UI.SelectionCursor>();
        }
    }
}
