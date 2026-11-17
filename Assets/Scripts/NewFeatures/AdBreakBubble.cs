using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [AdBreak] Crop to Craft style ad-break notice: a pill at the top of the screen,
    // "AD BREAK in 5", with a red cross. The cross pauses the countdown and opens the Remove Ads offer.
    // Closing the offer resumes the countdown; buying it cancels the ad.
    public class AdBreakBubble : MonoBehaviour
    {
        private static AdBreakBubble _instance;

        public static bool IsShowing => _instance && _instance._running;

        private RectTransform _pill;
        private Text _count;
        private float _total, _left;
        private bool _running, _paused;
        private Action _onDone;

        public static void Show(float seconds, Action onDone)
        {
            if (!_instance) _instance = new GameObject("AdBreakBubble").AddComponent<AdBreakBubble>();
            _instance.Begin(seconds, onDone);
        }

        public static void Cancel()
        {
            if (_instance) _instance.End(false);
        }

        private void Awake() => Build();

        // the Remove Ads panel's Close button ad is held only while the panel is open from the "AD IN" cross
        private bool _holdingCloseAd;
        private float _oldSuppress;

        private void ReleaseCloseAd()
        {
            if (!_holdingCloseAd) return;
            _holdingCloseAd = false;
            ShowInterstitalADOnButton.SuppressUntil = _oldSuppress;
        }

        private void OnDestroy()
        {
            ReleaseCloseAd();
            LockButtons(false);
            if (_pill) Destroy(_pill.gameObject);
            if (_instance == this) _instance = null;
        }

        private void Build()
        {
            // same style as the 2X INCOME button, smaller: blue rounded button, ad icon, "AD LOADING...", red cross
            _pill = UIKit.Rect("AdBreak", UIKit.Root).Place(new Vector2(.5f, 1f), new Vector2(0, -600), new Vector2(420, 104));

            var face = UIKit.Block(_pill, "Body", UIKit.Hex("2FA6EE"), UIKit.Hex("1567B5"), 8f, true);
            ((RectTransform)face.transform.parent).Stretch();
            var border = face.gameObject.AddComponent<Outline>();
            border.effectColor = new Color(1, 1, 1, .55f);
            border.effectDistance = new Vector2(3, -3);

            if (UIKit.AdIcon)
                UIKit.Img(face.transform, "Icon", UIKit.AdIcon, Color.white).rectTransform.Place(new Vector2(0, .5f), new Vector2(52, 0), new Vector2(56, 56));
            else
                UIKit.Label(face.transform, "AD", 34, Color.white).rectTransform.Place(new Vector2(0, .5f), new Vector2(52, 0), new Vector2(70, 60));

            _count = UIKit.Label(face.transform, "AD IN 5", 44, Color.white, TextAnchor.MiddleLeft);
            _count.rectTransform.Stretch(94, 92, 4, 4);
            _count.horizontalOverflow = HorizontalWrapMode.Overflow;

            // red cross on the right -> Remove Ads
            var close = UIKit.CloseButton(face.transform, 70);
            ((RectTransform)close.transform).Place(new Vector2(1, .5f), new Vector2(-48, 0), new Vector2(70, 70));
            close.onClick.AddListener(OnCross);

            _pill.gameObject.SetActive(false);
        }

        private void Begin(float seconds, Action onDone)
        {
            _total = _left = Mathf.Max(1f, seconds);
            _onDone = onDone;
            _running = true;
            _paused = false;
            _pill.gameObject.SetActive(true);
            _pill.DOKill();
            _pill.anchoredPosition = new Vector2(0, 40);
            _pill.DOAnchorPos(new Vector2(0, -600), .45f).SetEase(Ease.OutBack).SetUpdate(true);
            LockButtons(true);
            Refresh();
        }

        // [AdBreak] while "AD IN 5..1" runs, the game's buttons can't open panels (the joystick still works)
        private readonly System.Collections.Generic.List<Button> _locked = new System.Collections.Generic.List<Button>();

        private void LockButtons(bool on)
        {
            if (on)
            {
                _locked.Clear();
                foreach (var b in FindObjectsByType<Button>(FindObjectsSortMode.None))
                {
                    if (!b.enabled || b.transform.IsChildOf(_pill)) continue;
                    var c = b.GetComponentInParent<Canvas>();
                    if (c && c.rootCanvas && c.rootCanvas.transform == UIKit.Root) continue; // our own popups
                    b.enabled = false;
                    _locked.Add(b);
                }
            }
            else
            {
                foreach (var b in _locked) if (b) b.enabled = true;
                _locked.Clear();
            }
        }

        private void Update()
        {
            if (!_running || _paused) return;
            _left -= Time.unscaledDeltaTime;
            Refresh();
            if (_left <= 0f) End(true);
        }

        private void Refresh()
        {
            // "AD IN 5", 4, 3, 2, 1 (the number pops on each change)
            var txt = "AD IN " + Mathf.Clamp(Mathf.CeilToInt(_left), 1, 9);
            if (_count.text != txt)
            {
                _count.text = txt;
                _count.transform.DOKill();
                _count.transform.localScale = Vector3.one * 1.18f;
                _count.transform.DOScale(1f, .25f).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        private void End(bool showAd)
        {
            if (!_running) return;
            _running = false;
            _paused = false;
            LockButtons(false);
            RemoveAdsOffer.CloseIfOpen();
            _pill.DOKill();
            _pill.DOAnchorPos(new Vector2(0, 40), .25f).SetEase(Ease.InBack).SetUpdate(true)
                .OnComplete(() => _pill.gameObject.SetActive(false));
            var cb = _onDone;
            _onDone = null;
            if (showAd && !AdsManager.Instance.CheckIsRemoveAdsBought()) cb?.Invoke();
        }

        private void OnCross()
        {
            if (!_running) return;
            _paused = true;
            // [AdBreak] the "AD IN" pill hides while the Remove Ads panel is open
            _pill.DOKill();
            _pill.gameObject.SetActive(false);
            // the panel's Close button must not show its own ad here: the countdown continues instead
            if (!_holdingCloseAd) { _oldSuppress = ShowInterstitalADOnButton.SuppressUntil; _holdingCloseAd = true; }
            ShowInterstitalADOnButton.SuppressUntil = float.MaxValue;
            RemoveAdsOffer.Open(bought =>
            {
                ReleaseCloseAd();
                if (bought) End(false);
                else
                {
                    // back in the game: the pill comes back and the seconds continue from where they stopped
                    _paused = false;
                    _pill.gameObject.SetActive(true);
                    _pill.anchoredPosition = new Vector2(0, 40);
                    _pill.DOAnchorPos(new Vector2(0, -600), .35f).SetEase(Ease.OutBack).SetUpdate(true);
                    Refresh();
                }
            });
        }
    }
}
