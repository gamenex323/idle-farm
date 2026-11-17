using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [2x] Bottom-right "2X INCOME" rewarded offer.
    // Appears every 90 s for 30 s (Remote Config "2xReward" on/off, "placementTwoX" 1 left / 2 middle / 3 right). Watching the rewarded ad doubles customer payments for 60 s.
    public class DoubleIncomeButton : MonoBehaviour
    {
        public static DoubleIncomeButton Instance;

        [SerializeField] private float interval = 90f;     // time between offers
        [SerializeField] private float visibleTime = 30f;  // offer stays this long (30 s)
        [SerializeField] private float boostTime = 60f;    // 2x lasts this long
        [SerializeField] private Vector2 position = new Vector2(-215f, 400f); // from bottom-right, above the banner
        private Vector2 _anchor = new Vector2(1, 0), _hiddenOffset = new Vector2(460, 0);

        private RectTransform _offer, _active;
        private Image _ring, _activeFill;
        private Text _activeTime;
        private float _timer, _shownFor;
        private bool _showing, _waitingAd;
        private float _waitStarted;

        public static void Create()
        {
            if (Instance) return;
            var go = new GameObject("DoubleIncomeButton");
            Instance = go.AddComponent<DoubleIncomeButton>();
        }

        private void Awake()
        {
            Build();
            _offer.gameObject.SetActive(false);
            _active.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            StopAttract();
            if (_offer) Destroy(_offer.gameObject);
            if (_active) Destroy(_active.gameObject);
        }

        // Remote Config "placementTwoX": 1 = bottom left, 2 = bottom middle, 3 = bottom right (default)
        private void ApplyPlacement()
        {
            switch (ABTestConfig.TwoXPlacement)
            {
                case 1: _anchor = new Vector2(0, 0); position = new Vector2(215f, 400f); _hiddenOffset = new Vector2(-460, 0); break;
                case 2: _anchor = new Vector2(.5f, 0); position = new Vector2(0f, 400f); _hiddenOffset = new Vector2(0, -560); break;
                default: _anchor = new Vector2(1, 0); position = new Vector2(-215f, 400f); _hiddenOffset = new Vector2(460, 0); break;
            }
        }

        private void Build()
        {
            ApplyPlacement();
            var size = new Vector2(380, 140);

            // ---- offer: blue rounded button "2X / INCOME" + growth icon (reference design) ----
            _offer = UIKit.Rect("2x Offer", UIKit.Root).Place(_anchor, position, size);
            var face = BuildPill(_offer, UIKit.Hex("2FA6EE"), UIKit.Hex("1567B5"), "INCOME");
            _offerBody = (RectTransform)face.transform.parent;
            _offerFace = face;
            // no time bar (it covered the INCOME caption); the button simply slides away after 10 s

            // small "watch video" badge on the corner: white ring, deep blue face, white AD mark
            var badge = UIKit.Rect("AdBadge", _offer).Place(new Vector2(0, 1), new Vector2(18, -14), new Vector2(68, 68));
            var bRing = UIKit.Img(badge, "Ring", UIKit.Circle, Color.white); bRing.rectTransform.Stretch();
            var bsh = bRing.gameObject.AddComponent<Shadow>(); bsh.effectColor = new Color(0, 0, 0, .3f); bsh.effectDistance = new Vector2(0, -4);
            var bFace = UIKit.Img(badge, "Face", UIKit.Circle, UIKit.Hex("1567B5")); bFace.rectTransform.Stretch(6, 6, 6, 6);
            var ad = UIKit.Label(bFace.transform, "AD", 28, Color.white); ad.rectTransform.Stretch(0, 0, 0, 2);
            badge.DOScale(1.1f, 1.1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);

            var btn = _offer.gameObject.AddComponent<Button>();
            btn.targetGraphic = face;
            btn.onClick.AddListener(OnClickOffer);
            _offer.gameObject.AddComponent<PressScale>();

            // ---- active: same button in green with time left ----
            _active = UIKit.Rect("2x Active", UIKit.Root).Place(_anchor, position, size);
            var aFace = BuildPill(_active, UIKit.Hex("52C93A"), UIKit.Hex("2C8A22"), "INCOME");
            var icon = aFace.transform.Find("Growth");
            if (icon) icon.gameObject.SetActive(false); // the time left takes that spot while the boost runs
            _activeTime = UIKit.Label(aFace.transform, "1:00", 56, Color.white, TextAnchor.MiddleRight);
            _activeTime.rectTransform.Stretch(170, 30, 14, 34);
        }

        // rounded candy button with "2X" + caption on the left and a bars-and-arrow icon on the right
        private static Image BuildPill(RectTransform root, Color face, Color lip, string caption)
        {
            var img = UIKit.Block(root, "Body", face, lip, 10f, true);
            ((RectTransform)img.transform.parent).Stretch();
            // thin light border like the reference
            var border = img.gameObject.AddComponent<Outline>();
            border.effectColor = new Color(1, 1, 1, .55f);
            border.effectDistance = new Vector2(3, -3);

            // "2X" on top, "INCOME" on its own line below (they overlapped before)
            var big = UIKit.Label(img.transform, "2X", 64, Color.white, TextAnchor.MiddleLeft);
            big.rectTransform.Stretch(30, 170, 8, 62);
            var small = UIKit.Label(img.transform, caption, 27, Color.white, TextAnchor.MiddleLeft, false);
            small.rectTransform.Stretch(32, 170, 84, 16);
            small.color = new Color(1, 1, 1, .95f);

            // growth icon: 3 rising bars + arrow
            var g = UIKit.Rect("Growth", img.transform).Place(new Vector2(1, .5f), new Vector2(-92, 4), new Vector2(120, 80));
            float[] h = { 26, 42, 58 };
            for (int i = 0; i < 3; i++)
            {
                var bar = UIKit.Img(g, "Bar", UIKit.Rounded, Color.white);
                bar.rectTransform.anchorMin = bar.rectTransform.anchorMax = new Vector2(0, 0);
                bar.rectTransform.pivot = new Vector2(0, 0);
                bar.rectTransform.anchoredPosition = new Vector2(4 + i * 24, 2);
                bar.rectTransform.sizeDelta = new Vector2(17, h[i]);
            }
            var shaft = UIKit.Img(g, "Arrow", UIKit.Rounded, Color.white);
            shaft.rectTransform.Place(new Vector2(0, 0), new Vector2(98, 48), new Vector2(54, 10));
            shaft.transform.localEulerAngles = new Vector3(0, 0, 45);
            var headA = UIKit.Img(g, "HeadA", UIKit.Rounded, Color.white);
            headA.rectTransform.Place(new Vector2(0, 0), new Vector2(109, 70), new Vector2(26, 10));
            var headB = UIKit.Img(g, "HeadB", UIKit.Rounded, Color.white);
            headB.rectTransform.Place(new Vector2(0, 0), new Vector2(118, 61), new Vector2(26, 10));
            headB.transform.localEulerAngles = new Vector3(0, 0, 90);
            return img;
        }

        // slim time bar along the bottom of the button
        private static Image BuildTimeBar(Transform face, Color color)
        {
            var bg = UIKit.Img(face, "TimeBg", UIKit.Rounded, new Color(0, 0, 0, .22f));
            bg.rectTransform.anchorMin = new Vector2(0, 0); bg.rectTransform.anchorMax = new Vector2(1, 0);
            bg.rectTransform.offsetMin = new Vector2(30, 12); bg.rectTransform.offsetMax = new Vector2(-30, 22);
            var fill = UIKit.Img(bg.transform, "Fill", UIKit.Rounded, color);
            fill.rectTransform.Stretch();
            fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 1;
            return fill;
        }

        private void Update()
        {
            if (IncomeBoost.IsActive)
            {
                if (_showing) Hide();
                if (!_active.gameObject.activeSelf)
                {
                    _active.gameObject.SetActive(true);
                    UIKit.Pop(_active);
                }
                float r = IncomeBoost.Remaining;
                _activeTime.text = $"{(int)r / 60}:{(int)r % 60:00}";
                if (_activeFill) _activeFill.fillAmount = Mathf.Clamp01(r / boostTime);
                return;
            }

            if (_active.gameObject.activeSelf)
            {
                _active.DOKill();
                _active.gameObject.SetActive(false);
                _timer = 0;
            }

            if (_waitingAd)
            {
                // safety: an ad SDK that never calls back must not lock the button forever
                _waitStarted += Time.unscaledDeltaTime;
                if (_waitStarted > 2f && Time.timeScale > 0f) { _waitingAd = false; Hide(); }
                return;
            }

            if (_showing)
            {
                _shownFor += Time.unscaledDeltaTime;
                if (_ring) _ring.fillAmount = 1f - Mathf.Clamp01(_shownFor / visibleTime);
                if (_shownFor >= visibleTime) Hide();
                return;
            }

            if (IdleChefOnboarding.Instance && !IdleChefOnboarding.Instance.onboardingIsCompleted) return;
            if (!ABTestConfig.DoubleRewardEnabled) return; // Remote Config "2xReward"

            _timer += Time.deltaTime;
            if (_timer >= interval)
            {
                // only offer when a rewarded ad can actually play; otherwise check again shortly
                if (AdsManager.Instance && AdsManager.Instance.CheckRewardIsAvailable()) Show();
                else _timer = interval - 5f;
            }
        }

        private RectTransform _offerBody;
        private Image _offerFace;
        private Sequence _attract;

        // [2X] clearly visible but smooth "look at me": breathing pulse, a small wiggle every few seconds and a
        // light sweep across the button (on the inner body, so the slide in / out is never disturbed)
        private void StartAttract()
        {
            StopAttract();
            if (!_offerBody) return;
            _offerBody.localScale = Vector3.one;
            _offerBody.localEulerAngles = Vector3.zero;
            _offerBody.DOScale(1.08f, .85f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            _attract = DOTween.Sequence().SetUpdate(true).SetLoops(-1)
                .AppendInterval(2.2f)
                .Append(_offerBody.DOPunchRotation(new Vector3(0, 0, 7f), .6f, 7, .6f))
                .AppendCallback(Sweep);
        }

        private void StopAttract()
        {
            if (_attract != null) { _attract.Kill(); _attract = null; }
            if (_offerBody) { _offerBody.DOKill(); _offerBody.localScale = Vector3.one; _offerBody.localEulerAngles = Vector3.zero; }
        }

        private void Sweep()
        {
            if (!_offerFace) return;
            var mask = _offerFace.GetComponent<RectMask2D>() ? _offerFace.GetComponent<RectMask2D>() : _offerFace.gameObject.AddComponent<RectMask2D>();
            var sh = UIKit.Img(_offerFace.transform, "Sweep", UIKit.Rounded, new Color(1, 1, 1, .35f));
            sh.raycastTarget = false;
            var r = sh.rectTransform;
            r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(0, 1);
            r.sizeDelta = new Vector2(46, 60); r.localEulerAngles = new Vector3(0, 0, -20);
            r.anchoredPosition = new Vector2(-60, 0);
            r.DOAnchorPosX(_offerFace.rectTransform.rect.width + 60, .55f).SetEase(Ease.InOutSine).SetUpdate(true)
                .OnComplete(() => { if (sh) Destroy(sh.gameObject); });
        }

        private void Show()
        {
            _showing = true;
            _shownFor = 0;
            if (_ring) _ring.fillAmount = 1;
            _offer.gameObject.SetActive(true);
            _offer.DOKill();
            _offer.anchoredPosition = position + _hiddenOffset;
            _offer.localScale = Vector3.one;
            _offer.DOAnchorPos(position, .8f).SetEase(Ease.OutBack, 1.1f).SetUpdate(true).OnComplete(StartAttract);
            SoundsHandler.Instance?.PlaySfx("cashcollect");
        }

        private void Hide()
        {
            _showing = false;
            _timer = 0;
            _offer.DOKill();
            StopAttract();
            _offer.localEulerAngles = Vector3.zero;
            _offer.localScale = Vector3.one;
            _offer.DOAnchorPos(position + _hiddenOffset, .7f).SetEase(Ease.InCubic).SetUpdate(true)
                .OnComplete(() => _offer.gameObject.SetActive(false));
        }

        private void OnClickOffer()
        {
            if (!_showing || _waitingAd || !AdsManager.Instance) return;
            _waitingAd = true;
            _waitStarted = 0;
            AdsManager.Instance.ShowRewardAd(_ =>
                {
                    _waitingAd = false;
                    IncomeBoost.Activate(boostTime);
                    UIKit.ResumeGameAfterRewarded();
                    IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UsePowerUp, 1);
                    GameProgressTrackingEvents.Instance?.LogProgressionEvent("RV_DoubleIncome", 1, 1);
                    Hide();
                },
                _ => { _waitingAd = false; },
                _ => { _waitingAd = false; });
        }
    }
}
