using System.Reflection;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [Harvester] new "hire a harvester" panel (Crop to Craft image 3 style): our cream card, harvester picture in
    // the blue showcase, crop name, and three ways to hire: GEMS, CASH or FREE (rewarded video).
    // Hiring runs the game's own hire event (same as the old cash button), so the harvester logic is untouched.
    // Not enough cash / gems opens the store. Remote Config "newUI" = false keeps the old panel.
    public class HarvesterPanelSkin : MonoBehaviour
    {
        static float CashPrice => ABTestConfig.Price(200f);   // the old panel's price, in the active economy
        const int GemPrice = 3;

        static HarvesterPanelSkin _shown;
        public static bool IsOpen => _shown && _shown._root;

        CropsHarvesterHiringPanel _panel;
        CanvasGroup _oldGroup;
        RectTransform _root, _card;
        Button _gem, _cash, _free;
        bool _waitingAd;
        float _waitT, _refresh;

        public static void AttachAll()
        {
            foreach (var p in FindObjectsByType<CropsHarvesterHiringPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (!p.GetComponent<HarvesterPanelSkin>()) p.gameObject.AddComponent<HarvesterPanelSkin>();
        }

        string CropName()
        {
            var n = name;
            int i = n.LastIndexOf('-');
            return (i >= 0 ? n.Substring(i + 1) : "CROPS").Trim().ToUpperInvariant();
        }

        void OnEnable()
        {
            if (!ABTestConfig.NewUI || !UIKit.Root) return;
            _panel = GetComponent<CropsHarvesterHiringPanel>();
            if (!_panel) return;
            if (!_oldGroup) _oldGroup = GetComponent<CanvasGroup>() ? GetComponent<CanvasGroup>() : gameObject.AddComponent<CanvasGroup>();
            _oldGroup.alpha = 0; _oldGroup.blocksRaycasts = false;
            Build();
            _shown = this;
        }

        void OnDisable()
        {
            if (_root) Destroy(_root.gameObject);
            _root = null;
            if (_shown == this) _shown = null;
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(true);
        }

        void Build()
        {
            if (_root) Destroy(_root.gameObject);
            var crop = CropName();
            _root = UIKit.Rect("HarvesterPanel", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>(); dim.color = UIKit.Dim;

            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 30), new Vector2(880, 1080));
            var face = UIKit.Panel(_card);
            UIKit.Ribbon(_card, "HARVESTER", false, new Vector2(0, -6), new Vector2(900, 132));
            var close = UIKit.CloseButton(_card, 104);
            ((RectTransform)close.transform).Place(new Vector2(1, 1), new Vector2(-26, -20), new Vector2(104, 104));
            close.onClick.AddListener(Close);

            // showcase: harvester picture, rays + sparkles, crop tag
            var show = UIKit.Showcase(face.transform);
            show.anchorMin = new Vector2(0, 1); show.anchorMax = new Vector2(1, 1); show.pivot = new Vector2(.5f, 1);
            show.offsetMin = new Vector2(46, -560); show.offsetMax = new Vector2(-46, -140);
            var pic = Resources.Load<Sprite>("NewUI/Portraits/Harvester");
            if (pic)
            {
                var img = UIKit.Img(show, "Harvester", pic, Color.white);
                img.preserveAspect = true;
                img.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(0, -4), new Vector2(440, 440));
                img.transform.DOScale(1.04f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            }
            var tag = UIKit.TimeTag(show, crop);
            tag.anchorMin = tag.anchorMax = new Vector2(0, 1); tag.pivot = new Vector2(0, 1);
            tag.anchoredPosition = new Vector2(12, -12); tag.sizeDelta = new Vector2(220, 64);

            var d = UIKit.Label(face.transform, "Harvests " + crop + " for you\nall day long!", 44, UIKit.TextDark, TextAnchor.MiddleCenter, false);
            d.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 405), new Vector2(760, 120));

            // CASH on top in the middle, GEMS and FREE side by side below it
            _gem = UIKit.CandyButton(face.transform, "Gems", UIKit.Gold, UIKit.GoldDark, GemPrice.ToString(), UIKit.GemIcon, 46);
            ((RectTransform)_gem.transform).Place(new Vector2(.5f, 0), new Vector2(-170, 98), new Vector2(300, 118));
            _gem.onClick.AddListener(PayGems);
            _cash = UIKit.CandyButton(face.transform, "Cash", UIKit.Green, UIKit.GreenDark, UIKit.Short(CashPrice), UIKit.CashIcon, 54);
            ((RectTransform)_cash.transform).Place(new Vector2(.5f, 0), new Vector2(0, 258), new Vector2(360, 132));
            _cash.onClick.AddListener(PayCash);
            _free = UIKit.CandyButton(face.transform, "Free", UIKit.Blue, UIKit.BlueDark, "FREE", UIKit.AdIcon, 46);
            ((RectTransform)_free.transform).Place(new Vector2(.5f, 0), new Vector2(170, 98), new Vector2(300, 118));
            _free.onClick.AddListener(WatchAd);
            UIKit.Pulse(_free.transform, 1.06f, .6f);

            _card.gameObject.AddComponent<KillTweensOnDestroy>();
            UIKit.Pop(_card, .75f, .35f);
            UIKit.StaggerPop(new Transform[] { show, d.transform, _gem.transform, _cash.transform }, .12f, .06f);
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(false);
            Refresh();
        }

        void Update()
        {
            if (_waitingAd)
            {
                _waitT += Time.unscaledDeltaTime;
                if (_waitT > 2f && Time.timeScale > 0f) _waitingAd = false; // video closed without a callback
            }
            if (!_root) return;
            _refresh -= Time.unscaledDeltaTime;
            if (_refresh <= 0) { _refresh = .25f; Refresh(); }
        }

        void Refresh()
        {
            var eco = EconomyManager.Instance;
            bool canGem = eco && eco.PlayerHasGems(GemPrice), canCash = eco && eco.PlayerHasCash(CashPrice);
            // still tappable when short: the tap opens the store
            UIKit.Paint(_gem, canGem ? UIKit.Gold : UIKit.Grey, canGem ? UIKit.GoldDark : UIKit.GreyDark);
            UIKit.Paint(_cash, canCash ? UIKit.Green : UIKit.Grey, canCash ? UIKit.GreenDark : UIKit.GreyDark);
            _free.interactable = !_waitingAd;
        }

        void PayCash()
        {
            var eco = EconomyManager.Instance;
            if (!eco) return;
            if (!eco.PlayerHasCash(CashPrice)) { StorePanel.OpenStore(); return; }
            eco.RemoveCash(CashPrice);
            Hire("Cash");
        }

        void PayGems()
        {
            var eco = EconomyManager.Instance;
            if (!eco) return;
            if (!eco.PlayerHasGems(GemPrice)) { StorePanel.OpenStore(); return; }
            eco.RemoveGems(GemPrice);
            Hire("Gems");
        }

        void WatchAd()
        {
            if (_waitingAd || !AdsManager.Instance) return;
            _waitingAd = true; _waitT = 0;
            AdsManager.Instance.ShowRewardAd(_ =>
                {
                    _waitingAd = false;
                    UIKit.ResumeGameAfterRewarded();
                    Hire("RV");
                },
                _ => { _waitingAd = false; },
                _ => { _waitingAd = false; IdleChefEventController.PlayAlarm?.Invoke("No video available right now"); });
        }

        // same steps as the old cash button, minus the payment we already took
        void Hire(string how)
        {
            var f = typeof(CropsHarvesterHiringPanel).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);
            int id = f != null ? (int)f.GetValue(_panel) : 0;
            GameProgressTrackingEvents.Instance?.LogProgressionEvent("Harvester_Hire_" + how, id, EconomyManager.Instance ? EconomyManager.Instance.GameEconomy : 0);
            gameObject.SetActive(false);
            IdleChefEventController.OnHarvesterHire?.Invoke(id);
            IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.HireHarvesters, 1);
        }

        void Close()
        {
            // the old close button does any extra work the game needs
            foreach (var b in GetComponentsInChildren<Button>(true))
                if (b.name.StartsWith("Close")) { b.onClick.Invoke(); if (!gameObject.activeSelf) return; }
            gameObject.SetActive(false);
        }
    }
}
