using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [Loading] new look for the splash / loading screen (scene "Ad Splash"): chunky striped progress bar with
    // a glossy lime fill, "LOADING 45%" and rotating game tips in the panel font, a soft dark band behind the
    // text so it reads on the art, and a gentle bounce on the logo. The original bar keeps running underneath
    // (hidden) and drives the progress. Remote Config "newUI" = false keeps the old screen.
    public class LoadingScreenSkin : MonoBehaviour
    {
        static readonly string[] Tips =
        {
            "TIP: HIRE WORKERS TO RESTOCK YOUR SHELVES!",
            "TIP: GRAB THE GLOWING REWARDS ON THE FLOOR!",
            "TIP: UPGRADE YOUR KITCHEN TO COOK FASTER!",
            "TIP: SERVE CUSTOMERS FAST TO EARN MORE CASH!",
            "TIP: UNLOCK NEW FARMS TO SELL NEW FOOD!",
        };

        private Image _source;          // the game's own fill (fillAmount 0..1)
        private RectTransform _fill;
        private RawImage _stripes;
        private Text _percent, _tip;
        private float _shown, _fake, _tipTimer;
        private int _tipIndex;

        public static void TryApply()
        {
            if (!ABTestConfig.NewUI) return;
            Transform bar = null;
            foreach (var t in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "Loading Bar") { bar = t; break; }
            if (!bar || bar.GetComponent<LoadingScreenSkin>()) return;
            bar.gameObject.AddComponent<LoadingScreenSkin>().Build();
        }

        void Build()
        {
            var bar = (RectTransform)transform;
            var parent = (RectTransform)bar.parent; // full-screen "Loading"
            foreach (var img in bar.GetComponentsInChildren<Image>(true))
            {
                if (img.type == Image.Type.Filled) _source = img;
                img.color = new Color(img.color.r, img.color.g, img.color.b, 0); // keep running, hidden
            }
            foreach (var t in bar.GetComponentsInChildren<Text>(true)) t.enabled = false;

            // soft dark band at the bottom so the text reads on the picture
            var band = UIKit.Img(parent, "NewUI_Band", Gradient(), Color.white);
            band.raycastTarget = false;
            band.rectTransform.anchorMin = new Vector2(0, 0); band.rectTransform.anchorMax = new Vector2(1, 0);
            band.rectTransform.pivot = new Vector2(.5f, 0);
            band.rectTransform.anchoredPosition = Vector2.zero; band.rectTransform.sizeDelta = new Vector2(0, 560);
            band.transform.SetSiblingIndex(0);

            var root = UIKit.Rect("NewUI_Loading", parent);
            root.anchorMin = root.anchorMax = new Vector2(.5f, 0); root.pivot = new Vector2(.5f, 0);
            root.anchoredPosition = new Vector2(0, 170); root.sizeDelta = new Vector2(760, 260);

            _tip = UIKit.Label(root, Tips[0], 34, Color.white);
            _tip.rectTransform.anchorMin = new Vector2(0, 1); _tip.rectTransform.anchorMax = new Vector2(1, 1);
            _tip.rectTransform.pivot = new Vector2(.5f, 1); _tip.rectTransform.anchoredPosition = Vector2.zero;
            _tip.rectTransform.sizeDelta = new Vector2(0, 90);
            _tip.color = UIKit.Yellow;

            _percent = UIKit.Label(root, "LOADING 0%", 46, Color.white);
            _percent.rectTransform.anchorMin = new Vector2(0, 0); _percent.rectTransform.anchorMax = new Vector2(1, 0);
            _percent.rectTransform.pivot = new Vector2(.5f, 0); _percent.rectTransform.anchoredPosition = new Vector2(0, 92);
            _percent.rectTransform.sizeDelta = new Vector2(0, 64);

            // bar: white rim, navy track, glossy lime fill with moving stripes
            var frame = UIKit.Img(root, "Frame", UIKit.Rounded, Color.white);
            frame.rectTransform.anchorMin = new Vector2(0, 0); frame.rectTransform.anchorMax = new Vector2(1, 0);
            frame.rectTransform.pivot = new Vector2(.5f, 0); frame.rectTransform.anchoredPosition = Vector2.zero;
            frame.rectTransform.sizeDelta = new Vector2(0, 80); frame.pixelsPerUnitMultiplier = 1f;
            var sh = frame.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .35f); sh.effectDistance = new Vector2(0, -7);
            var track = UIKit.Img(frame.transform, "Track", UIKit.Rounded, UIKit.Hex("1D3B57"));
            track.rectTransform.Stretch(7, 7, 7, 7); track.pixelsPerUnitMultiplier = 1.2f;
            var mask = track.gameObject.AddComponent<Mask>(); mask.showMaskGraphic = true;

            var fillImg = UIKit.Img(track.transform, "Fill", UIKit.Rounded, UIKit.BarFill);
            fillImg.pixelsPerUnitMultiplier = 1.2f;
            _fill = fillImg.rectTransform;
            _fill.anchorMin = Vector2.zero; _fill.anchorMax = new Vector2(0, 1); _fill.offsetMin = Vector2.zero; _fill.offsetMax = Vector2.zero;
            _stripes = new GameObject("Stripes", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            _stripes.transform.SetParent(_fill, false);
            _stripes.texture = StripeTex(); _stripes.color = new Color(1, 1, 1, .22f); _stripes.raycastTarget = false;
            ((RectTransform)_stripes.transform).Stretch();
            var gloss = UIKit.Img(_fill, "Gloss", UIKit.Rounded, new Color(1, 1, 1, .35f));
            gloss.rectTransform.anchorMin = new Vector2(0, .55f); gloss.rectTransform.anchorMax = new Vector2(1, .92f);
            gloss.rectTransform.offsetMin = new Vector2(10, 0); gloss.rectTransform.offsetMax = new Vector2(-10, 0);
            gloss.pixelsPerUnitMultiplier = 3f;

            // logo bounce
            foreach (var t in FindObjectsByType<RectTransform>(FindObjectsSortMode.None))
                if (t.name == "logo") { t.DOScale(1.04f, 1.1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine); break; }
            gameObject.AddComponent<KillTweensOnDestroy>();
            Update();
        }

        void Update()
        {
            if (!_fill) return;
            // the scene loads in a blink sometimes: show a smooth, always-moving bar that never jumps backwards
            _fake = Mathf.MoveTowards(_fake, .9f, Time.unscaledDeltaTime * .35f);
            float target = Mathf.Max(_fake, _source ? _source.fillAmount : 0f);
            _shown = Mathf.MoveTowards(_shown, target, Time.unscaledDeltaTime * 1.2f);
            _fill.anchorMax = new Vector2(Mathf.Clamp01(_shown), 1);
            _fill.gameObject.SetActive(_shown > .02f);
            _percent.text = "LOADING " + Mathf.RoundToInt(_shown * 100f) + "%";
            var uv = _stripes.uvRect;
            float w = Mathf.Max(.05f, _fill.rect.width / 60f);
            _stripes.uvRect = new Rect(uv.x - Time.unscaledDeltaTime * .8f, 0, w, 1);

            _tipTimer += Time.unscaledDeltaTime;
            if (_tipTimer > 2.6f)
            {
                _tipTimer = 0;
                _tipIndex = (_tipIndex + 1) % Tips.Length;
                _tip.text = Tips[_tipIndex];
                _tip.transform.DOKill();
                _tip.transform.localScale = Vector3.one * .9f;
                _tip.transform.DOScale(1f, .3f).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        static Sprite Gradient()
        {
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) tex.SetPixel(0, y, new Color(0, 0, 0, Mathf.Lerp(.72f, 0f, y / 63f)));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(.5f, .5f));
        }

        static Texture2D StripeTex()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, ((x + y) % n) < n / 2 ? Color.white : new Color(1, 1, 1, 0));
            tex.Apply();
            return tex;
        }
    }
}
