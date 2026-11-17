using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleChef
{
    // Small runtime UI toolkit for the new features (2x button, ad break bubble, popups).
    // Builds clean rounded UI from code so no scene/prefab wiring is needed; reuses the game's own font and icons.
    public static class UIKit
    {
        // ---- palette: our cream panels, everything on them in the Crop to Craft colours ----
        public static readonly Color Cream      = Hex("FFF1D6"); // panel body (kept as ours)
        public static readonly Color PanelRim   = Hex("FFFBF1"); // light inner rim of the panel
        public static readonly Color PanelEdge  = Hex("D9B77C"); // thin outer edge of the panel
        public static readonly Color CreamDark  = Hex("C9EAF8"); // light blue tiles / dots (C2C)
        public static readonly Color Brown      = Hex("1D4A6B"); // main text: C2C navy
        public static readonly Color BrownSoft  = Hex("3F7499"); // secondary text
        public static readonly Color Navy       = Hex("123C5C"); // text outlines
        public static readonly Color Green      = Hex("84D82C"); // C2C lime button
        public static readonly Color GreenDark  = Hex("4E9817");
        public static readonly Color Blue       = Hex("38B6EC"); // C2C ribbon blue
        public static readonly Color BlueDark   = Hex("1B80BC");
        public static readonly Color Gold       = Hex("FFC530");
        public static readonly Color GoldDark   = Hex("D58C14");
        public static readonly Color Purple     = Hex("9B5CE6");
        public static readonly Color PurpleDark = Hex("6534B4");
        public static readonly Color Red        = Hex("FF4F4F");
        public static readonly Color RedDark    = Hex("B8262B");
        public static readonly Color Grey       = Hex("C3CBD1");
        public static readonly Color GreyDark   = Hex("8D979F");
        public static readonly Color RowBlue    = Hex("D9F1FB"); // task rows
        public static readonly Color RowEdge    = Hex("A9D6EC");
        public static readonly Color BarTrack   = Hex("4B6B84"); // progress bar track (slate)
        public static readonly Color BarFill    = Hex("8BE03A"); // progress bar fill (lime)
        public static readonly Color Yellow     = Hex("FFE45A"); // ribbon title on purple
        public static readonly Color Dim        = new Color(0f, 0f, 0f, 0.62f);

        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out var c);
            return c;
        }

        // ---- sprites (generated once, anti-aliased, 9-sliced) ----
        private static Sprite _rounded, _circle, _softGlow;

        public static Sprite Rounded => _rounded ? _rounded : (_rounded = MakeRounded(128, 40));
        public static Sprite Circle => _circle ? _circle : (_circle = MakeRounded(128, 64, false));
        public static Sprite SoftGlow => _softGlow ? _softGlow : (_softGlow = MakeGlow(128));

        private static Sprite MakeRounded(int size, int radius, bool slice = true)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float a = Mathf.Clamp01(radius - d + 0.5f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            var border = slice ? new Vector4(radius, radius, radius, radius) : Vector4.zero;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, border);
        }

        private static Sprite MakeGlow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(r, r)) / r;
                float a = Mathf.Clamp01(1f - d);
                a = a * a;
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100);
        }

        // ---- game assets lookup ----
        private static Font _font;

        public static Font Font
        {
            get
            {
                if (_font) return _font;
                _font = Resources.Load<Font>("NewUI/Fonts/LilitaOne-Regular"); // chunky C2C-style font (OFL)
                if (!_font) _font = Resources.Load<Font>("NewUI/Fonts/Lato-Black");
                if (_font) return _font;
                var texts = Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                // the most used font in the scene is the game's UI font
                _font = texts.Where(t => t.font).GroupBy(t => t.font).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
                if (!_font) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        public static Sprite CashIcon => InconsHandler.Instance ? InconsHandler.Instance.GetSprite("cash") : null;
        public static Sprite GemIcon  => InconsHandler.Instance ? InconsHandler.Instance.GetSprite("gems") : null;

        private static Sprite _adIcon;
        private static bool _adIconSearched;

        // The game's own "video ad" icon (used on the booster buttons)
        public static Sprite AdIcon
        {
            get
            {
                if (_adIconSearched) return _adIcon;
                _adIconSearched = true;
                var boosters = Object.FindObjectsByType<BoosterButton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (var b in boosters)
                {
                    var f = typeof(BoosterButton).GetField("adIcon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var go = f?.GetValue(b) as GameObject;
                    var img = go ? go.GetComponentInChildren<Image>(true) : null;
                    if (img && img.sprite) { _adIcon = img.sprite; break; }
                }
                return _adIcon;
            }
        }

        // ---- canvas ----
        private static Canvas _canvas;

        public static Canvas Canvas
        {
            get
            {
                if (_canvas) return _canvas;
                var go = new GameObject("NewFeatures Canvas", typeof(RectTransform));
                _canvas = go.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _canvas.sortingOrder = 120;
                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080, 1920);
                // phones (taller than 9:16) scale by width so popups never run off the sides; tablets by height
                scaler.matchWidthOrHeight = (float)Screen.width / Screen.height < 1080f / 1920f ? 0f : 1f;
                go.AddComponent<GraphicRaycaster>();
                if (!EventSystem.current)
                {
                    var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                    Object.DontDestroyOnLoad(es);
                }
                return _canvas;
            }
        }

        public static RectTransform Root => (RectTransform)Canvas.transform;

        // ---- builders ----
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(this RectTransform rt, float l = 0, float r = 0, float t = 0, float b = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Img(Transform parent, string name, Sprite sprite, Color color, bool raycast = false)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycast;
            if (sprite && sprite.border != Vector4.zero) img.type = Image.Type.Sliced;
            else img.preserveAspect = sprite && sprite != Circle && sprite != SoftGlow;
            return img;
        }

        // Rounded "candy" block: dark bottom lip + face + soft top highlight
        public static Image Block(Transform parent, string name, Color face, Color lip, float lipHeight = 10f, bool raycast = false)
        {
            var root = Rect(name, parent);
            var lipImg = Img(root, "Lip", Rounded, lip);
            lipImg.rectTransform.Stretch();
            var faceImg = Img(root, "Face", Rounded, face, raycast);
            faceImg.rectTransform.Stretch(0, 0, 0, lipHeight);
            var hi = Img(faceImg.transform, "Shine", Rounded, new Color(1, 1, 1, .22f));
            hi.rectTransform.anchorMin = new Vector2(0, .55f); hi.rectTransform.anchorMax = Vector2.one;
            hi.rectTransform.offsetMin = new Vector2(10, 0); hi.rectTransform.offsetMax = new Vector2(-10, -6);
            return faceImg;
        }

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter, bool outline = true)
        {
            var rt = Rect("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Max(10, size / 2);
            t.resizeTextMaxSize = size;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = Navy;
                o.effectDistance = new Vector2(3f, -3f);
            }
            rt.Stretch();
            return t;
        }

        // A full 3D-style button: lip + face, icon on the left, label. Returns the Button (on the root).
        public static Button CandyButton(Transform parent, string name, Color face, Color lip, string label, Sprite icon, int fontSize = 46)
        {
            var root = Rect(name, parent);
            var img = root.gameObject.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0); // raycast target for the whole button
            var faceImg = Block(root, "Body", face, lip, 12f);
            ((RectTransform)faceImg.transform.parent).Stretch();
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = faceImg;
            var colors = btn.colors;
            colors.disabledColor = new Color(.75f, .75f, .75f, 1f);
            colors.pressedColor = new Color(.9f, .9f, .9f, 1f);
            btn.colors = colors;
            btn.transition = Selectable.Transition.ColorTint;
            root.gameObject.AddComponent<PressScale>();

            var content = Rect("Content", faceImg.transform).Stretch(14, 14, 6, 8);
            var h = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = 10;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = true;
            if (icon)
            {
                var ic = Img(content, "Icon", icon, Color.white);
                ic.preserveAspect = true;
                var le = ic.gameObject.AddComponent<LayoutElement>();
                le.preferredWidth = fontSize * 1.25f; le.flexibleWidth = 0;
            }
            if (!string.IsNullOrEmpty(label))
            {
                var t = Label(content, label, fontSize, Color.white);
                t.name = "Label";
                var le = t.gameObject.AddComponent<LayoutElement>();
                le.flexibleWidth = 1;
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
            return btn;
        }

        // ---- C2C panel: soft shadow, thin edge, light rim, cream body. Fills parent; returns the body. ----
        public static Image Panel(Transform parent, bool raycast = true)
        {
            var root = Rect("Body", parent).Stretch();
            var shadow = Img(root, "Shadow", Rounded, new Color(0, 0, 0, .28f));
            shadow.rectTransform.Stretch(-4, -4, 10, -16);
            shadow.pixelsPerUnitMultiplier = .9f;
            var edge = Img(root, "Edge", Rounded, PanelEdge, raycast);
            edge.rectTransform.Stretch();
            edge.pixelsPerUnitMultiplier = .9f;
            var rim = Img(root, "Rim", Rounded, PanelRim);
            rim.rectTransform.Stretch(5, 5, 5, 5);
            rim.pixelsPerUnitMultiplier = .95f;
            var face = Img(root, "Face", Rounded, Cream, raycast);
            face.rectTransform.Stretch(18, 18, 18, 18);
            face.pixelsPerUnitMultiplier = 1.2f;
            return face;
        }

        private static Sprite _tail;
        public static Sprite RibbonTail => _tail ? _tail : (_tail = MakeTail(64, 24));

        // ribbon end with a V notch on the left side
        private static Sprite MakeTail(int size, int depth)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cut = depth * (1f - Mathf.Abs(y + .5f - size * .5f) / (size * .5f));
                float a = Mathf.Clamp01(x + .5f - cut);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100);
        }

        // C2C title ribbon: band with folded, notched tails behind both ends; blue with white text or purple
        // with yellow text. Anchored to the top centre of parent at pos; size is the band (tails stick out).
        public static RectTransform Ribbon(Transform parent, string title, bool purple, Vector2 pos, Vector2 size)
        {
            var face = purple ? Purple : Blue;
            var dark = purple ? PurpleDark : BlueDark;
            var deep = Color.Lerp(dark, Color.black, .3f);
            var textCol = purple ? Yellow : Color.white;
            var outline = purple ? Hex("3E1A78") : Navy;
            float h = size.y;

            var rib = Rect("Ribbon", parent);
            rib.anchorMin = rib.anchorMax = new Vector2(.5f, 1f);
            rib.pivot = new Vector2(.5f, .5f);
            rib.anchoredPosition = pos; rib.sizeDelta = size;

            for (int side = -1; side <= 1; side += 2)
            {
                // tail (notched end) and the dark fold that connects it to the band
                var tail = Img(rib, "Tail", RibbonTail, dark);
                tail.preserveAspect = false;
                tail.rectTransform.anchorMin = tail.rectTransform.anchorMax = new Vector2(side < 0 ? 0 : 1, .5f);
                tail.rectTransform.sizeDelta = new Vector2(h * .95f, h * .78f);
                tail.rectTransform.anchoredPosition = new Vector2(side * h * .12f, -h * .2f);
                if (side > 0) tail.rectTransform.localScale = new Vector3(-1, 1, 1);
                var fold = Img(rib, "Fold", Rounded, deep);
                fold.rectTransform.anchorMin = fold.rectTransform.anchorMax = new Vector2(side < 0 ? 0 : 1, .5f);
                fold.rectTransform.sizeDelta = new Vector2(h * .5f, h * .62f);
                fold.rectTransform.anchoredPosition = new Vector2(side * h * .1f, -h * .32f);
                fold.pixelsPerUnitMultiplier = 6f;
            }

            var band = Block(rib, "Band", face, dark, h * .1f);
            ((RectTransform)band.transform.parent).Stretch();
            band.pixelsPerUnitMultiplier = 4f;
            band.transform.parent.Find("Lip").GetComponent<Image>().pixelsPerUnitMultiplier = 4f;
            var shine = band.transform.Find("Shine").GetComponent<Image>();
            shine.color = new Color(1, 1, 1, .28f); shine.pixelsPerUnitMultiplier = 6f;
            var edgeTop = Img(band.transform, "TopEdge", Rounded, new Color(1, 1, 1, .45f));
            edgeTop.rectTransform.anchorMin = new Vector2(0, 1); edgeTop.rectTransform.anchorMax = new Vector2(1, 1);
            edgeTop.rectTransform.offsetMin = new Vector2(8, -6); edgeTop.rectTransform.offsetMax = new Vector2(-8, -2);
            edgeTop.pixelsPerUnitMultiplier = 10f;

            var t = Label(band.transform, title, Mathf.RoundToInt(h * .56f), textCol);
            t.rectTransform.Stretch(h * .3f, h * .3f, 2, 6);
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextMinSize = Mathf.RoundToInt(h * .25f);
            var o = t.GetComponent<Outline>(); o.effectColor = outline; o.effectDistance = new Vector2(3.5f, -3.5f);
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = outline; sh.effectDistance = new Vector2(0, -6f);
            return rib;
        }

        // ---- Crop to Craft style "showcase": light box, sunburst shine, glow and twinkling sparkles ----
        private static Sprite _rays;
        public static Sprite Rays => _rays ? _rays : (_rays = MakeRays(256, 14));
        public static readonly Color ShowcaseBg = Hex("7FCBEE"); // C2C blue showcase box
        public static readonly Color TextDark = Hex("1D4A6B");

        private static Sprite MakeRays(int size, int count)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + .5f - r, dy = y + .5f - r;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / r;
                float ang = Mathf.Atan2(dy, dx);
                float ray = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * count * .5f)), 6f);
                float a = ray * Mathf.Clamp01(1f - d) * Mathf.Clamp01(d * 4f) * .9f;
                a = Mathf.Max(a, Mathf.Pow(Mathf.Clamp01(1f - d * 1.6f), 2f) * .9f); // soft centre glow
                px[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100);
        }

        // light rounded box with rotating rays and sparkles; returns the box (put the hero image inside it)
        public static RectTransform Showcase(Transform parent, string name = "Showcase")
        {
            var box = Img(parent, name, Rounded, ShowcaseBg);
            var rt = box.rectTransform;
            var mask = box.gameObject.AddComponent<RectMask2D>();
            mask.padding = new Vector4(6, 6, 6, 6);
            var inner = box.gameObject.AddComponent<Outline>();
            inner.effectColor = Hex("B9E5F8"); inner.effectDistance = new Vector2(3, -3);

            var rays = Img(rt, "Rays", Rays, new Color(1f, 1f, 1f, .6f));
            rays.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(900, 900));
            rays.transform.DORotate(new Vector3(0, 0, -360), 30f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear).SetUpdate(true);
            var glow = Img(rt, "Glow", SoftGlow, new Color(1f, 1f, 1f, .85f));
            glow.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(420, 420));
            glow.transform.DOScale(1.12f, 1.2f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            Sparkles(rt, 7);
            box.gameObject.AddComponent<KillTweensOnDestroy>();
            return rt;
        }

        // little 4-point stars that twinkle in and out at random spots
        public static void Sparkles(RectTransform area, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var star = Rect("Sparkle", area);
                star.anchorMin = star.anchorMax = new Vector2(Random.Range(.08f, .92f), Random.Range(.1f, .9f));
                star.sizeDelta = Vector2.one * Random.Range(22f, 40f);
                for (int k = 0; k < 2; k++)
                {
                    var bar = Img(star, "B", Rounded, Color.white);
                    bar.rectTransform.Stretch();
                    bar.rectTransform.anchorMin = new Vector2(k == 0 ? .42f : 0f, k == 0 ? 0f : .42f);
                    bar.rectTransform.anchorMax = new Vector2(k == 0 ? .58f : 1f, k == 0 ? 1f : .58f);
                    bar.pixelsPerUnitMultiplier = 12f;
                }
                star.localScale = Vector3.zero;
                star.localEulerAngles = new Vector3(0, 0, 45);
                var seq = DOTween.Sequence().SetUpdate(true).SetLoops(-1).SetTarget(star);
                seq.AppendInterval(Random.Range(0f, 2f));
                seq.Append(star.DOScale(1f, .35f).SetEase(Ease.OutBack));
                seq.Join(star.DORotate(new Vector3(0, 0, 135), .7f));
                seq.Append(star.DOScale(0f, .35f).SetEase(Ease.InBack));
                seq.AppendInterval(Random.Range(.6f, 1.6f));
                star.gameObject.AddComponent<KillTweensOnDestroy>();
            }
        }

        // small green tag with a clock, e.g. "1 min", for the top-left of a showcase
        public static RectTransform TimeTag(Transform parent, string text)
        {
            var tag = Rect("TimeTag", parent);
            var face = Block(tag, "Body", Green, GreenDark, 6f);
            ((RectTransform)face.transform.parent).Stretch();
            var l = Label(face.transform, text, 34, Color.white);
            l.rectTransform.Stretch(14, 10, 4, 8);
            return tag;
        }

        public static readonly Color Disabled = Hex("C3CBD1");
        public static readonly Color DisabledDark = Hex("8D979F");

        public static Text GetLabel(this Button b) => b.transform.Find("Body/Face/Content/Label")?.GetComponent<Text>();
        public static Image GetIcon(this Button b) => b.transform.Find("Body/Face/Content/Icon")?.GetComponent<Image>();

        // Round close button (✕ drawn with two bars so it never depends on a font glyph)
        public static Button CloseButton(Transform parent, float size = 84)
        {
            var rt = Rect("Close", parent);
            rt.sizeDelta = new Vector2(size, size);
            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = Circle; bg.color = RedDark;
            var ring = Img(rt, "Ring", Circle, Color.white); // C2C: red button with a white ring
            ring.rectTransform.Stretch(-size * .06f, -size * .06f, -size * .06f, -size * .02f);
            ring.transform.SetAsFirstSibling();
            var face = Img(rt, "Face", Circle, Red);
            face.rectTransform.Stretch(0, 0, 0, size * .08f);
            for (int i = 0; i < 2; i++)
            {
                var bar = Img(face.transform, "Bar", Rounded, Color.white);
                bar.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(size * .56f, size * .14f));
                bar.rectTransform.localEulerAngles = new Vector3(0, 0, i == 0 ? 45 : -45);
            }
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = face;
            rt.gameObject.AddComponent<PressScale>();
            return b;
        }

        public static void Pop(Transform t, float from = .6f, float dur = .35f)
        {
            t.DOKill();
            t.localScale = Vector3.one * from;
            t.DOScale(1f, dur).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public static string Short(float v)
        {
            if (v >= 1_000_000_000f) return (v / 1_000_000_000f).ToString(v >= 10_000_000_000f ? "0" : "0.#") + "B";
            if (v >= 1_000_000f) return (v / 1_000_000f).ToString(v >= 10_000_000f ? "0" : "0.#") + "M";
            if (v >= 10_000f) return (v / 1_000f).ToString(v >= 100_000f ? "0" : "0.#") + "K";
            return v.ToString("F0");
        }

        // "$1.2K" / "2,500" / "3" -> number (for price labels)
        public static float ParseAmount(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            s = s.Replace("$", "").Replace(",", "").Trim().ToUpperInvariant();
            float mul = 1;
            if (s.EndsWith("K")) { mul = 1e3f; s = s.Substring(0, s.Length - 1); }
            else if (s.EndsWith("M")) { mul = 1e6f; s = s.Substring(0, s.Length - 1); }
            else if (s.EndsWith("B")) { mul = 1e9f; s = s.Substring(0, s.Length - 1); }
            float v;
            return float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v * mul : 0;
        }

        // recolour a CandyButton
        public static void Paint(Button b, Color face, Color lip)
        {
            if (!b) return;
            var f = b.transform.Find("Body/Face")?.GetComponent<Image>();
            var l = b.transform.Find("Body/Lip")?.GetComponent<Image>();
            if (f) f.color = face;
            if (l) l.color = lip;
        }

        // [Anim] items of a panel pop in one after the other (small, quick, unscaled time)
        public static void StaggerPop(System.Collections.Generic.IList<Transform> items, float delay = .12f, float step = .06f)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var t = items[i];
                if (!t) continue;
                t.DOKill();
                t.localScale = Vector3.one * .82f;
                var cg = t.GetComponent<CanvasGroup>() ? t.GetComponent<CanvasGroup>() : t.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0;
                cg.DOFade(1, .2f).SetDelay(delay + i * step).SetUpdate(true);
                t.DOScale(1f, .32f).SetDelay(delay + i * step).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        // [Anim] gentle "look at me" pulse; returns the tween so it can be killed
        public static Tween Pulse(Transform t, float to = 1.06f, float dur = .6f)
        {
            return t.DOScale(to, dur).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
        }

        public static void ResumeGameAfterRewarded()
        {
            // same as BoosterButton: no interstitial right after a rewarded ad
            if (InGameInterstitialLoader.Instance)
            {
                InGameInterstitialLoader.Instance.ResetAdTimer();
                InGameInterstitialLoader.Instance.CancelLoadInterstitial();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _font = null; _adIcon = null; _adIconSearched = false; _canvas = null;
        }
    }

    public class KillTweensOnDestroy : MonoBehaviour
    {
        private void OnDestroy()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.DOKill();
            transform.DOKill();
        }
    }

    // Juicy press feedback for any button
    public class PressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private Vector3 _base = Vector3.one;
        private bool _hasBase;

        public void OnPointerDown(PointerEventData e)
        {
            if (!_hasBase) { _base = transform.localScale; _hasBase = true; }
            var sel = GetComponent<Selectable>();
            if (sel && !sel.interactable) return;
            transform.DOKill();
            transform.DOScale(_base * .92f, .08f).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!_hasBase) return;
            transform.DOKill();
            transform.DOScale(_base, .22f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
}
