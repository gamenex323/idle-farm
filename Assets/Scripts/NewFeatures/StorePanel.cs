using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IdleChef
{
    // [Store] new shop page (Remote Config "newShop", needs "newUI" too). Our cream panel with three sections:
    //   1) BEST OFFER FOR YOU  - Remove Ads (hidden once bought)
    //   2) SPECIAL PACKS       - the three existing IAP packs (cash + gems), "POPULAR" / "BEST VALUE" tags
    //   3) CASH OFFERS         - trade gems for cash
    // Purchases go through the game's own IAPManager (same products, same reward code). Items pop in one by
    // one, the best items pulse and a light sweep runs over the offer cards.
    // With newShop = false the HUD shop button opens the original shop exactly as before.
    public class StorePanel : MonoBehaviour
    {
        // gems -> cash offers (cash amounts to be tuned with the economy pass)
        static readonly int[] OfferGems = { 5, 20, 50 };
        static readonly int[] OfferCash = { 500, 2500, 7500 };

        const int NoAdsIndex = 3;                       // IAP catalog index of com.idlechef.noads
        static readonly int[] PackIndex = { 0, 1, 2 };  // gems1, gems2, gems3

        static StorePanel _open;
        static Button _oldShopButton;
        public static bool IsOpen => _open;

        RectTransform _root, _card, _noAdsCard;
        readonly List<Button> _gemOffers = new List<Button>();
        float _refresh;

        // called once from the HUD setup: the shop button opens the new store when it is switched on
        public static void Hook(Button shopBtn)
        {
            if (!shopBtn || _oldShopButton == shopBtn) return;
            _oldShopButton = shopBtn;
            if (!(ABTestConfig.NewShop && ABTestConfig.NewUI)) return;
            for (int i = 0; i < shopBtn.onClick.GetPersistentEventCount(); i++)
                shopBtn.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
            shopBtn.onClick.RemoveAllListeners();
            shopBtn.onClick.AddListener(() => Open());
        }

        // open whichever store is live (used by "not enough cash / gems" too)
        public static void OpenStore()
        {
            if (ABTestConfig.NewShop && ABTestConfig.NewUI) { Open(); return; }
            if (_oldShopButton) _oldShopButton.onClick.Invoke();
        }

        public static void Open()
        {
            if (_open || !UIKit.Root) return;
            _open = new GameObject("StorePanel").AddComponent<StorePanel>();
            _open.Build();
            GameProgressTrackingEvents.Instance?.LogProgressionEvent("Store_Open", 1, EconomyManager.Instance ? EconomyManager.Instance.GameEconomy : 0);
        }

        static IAPManager Iap => IAPManager.Instance ? IAPManager.Instance : FindFirstObjectByType<IAPManager>();

        static string OldPrice(int productIndex, string fallback)
        {
            foreach (var h in FindObjectsByType<InAppBtnHandler>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (h.productIndex == productIndex)
                {
                    var t = h.GetComponentInChildren<Text>(true);
                    if (t && !string.IsNullOrEmpty(t.text)) return t.text;
                }
            return fallback;
        }

        static void Buy(int productIndex)
        {
            var iap = Iap;
            if (!iap || iap.InAppProduct == null || productIndex >= iap.InAppProduct.products.Count) return;
            iap.PurchaseProduct(iap.InAppProduct.products[productIndex]);
        }

        void Build()
        {
            _root = UIKit.Rect("StorePanel", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>(); dim.color = UIKit.Dim;
            var cg = _root.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; cg.DOFade(1, .2f).SetUpdate(true);

            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 10), new Vector2(980, 1660));
            var face = UIKit.Panel(_card);
            UIKit.Ribbon(_card, "SHOP", false, new Vector2(0, -4), new Vector2(1000, 136));
            var close = UIKit.CloseButton(_card, 108);
            ((RectTransform)close.transform).Place(new Vector2(1, 1), new Vector2(-24, -22), new Vector2(108, 108));
            close.onClick.AddListener(Close);

            // scrolling content
            var view = UIKit.Rect("View", face.transform).Stretch(26, 26, 130, 30);
            view.gameObject.AddComponent<RectMask2D>();
            var vimg = view.gameObject.AddComponent<Image>(); vimg.color = new Color(0, 0, 0, 0);
            var content = UIKit.Rect("Content", view);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(.5f, 1);
            content.anchoredPosition = Vector2.zero;
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.horizontal = false; sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;

            var items = new List<Transform>();
            float y = -10;
            bool showNoAds = !(AdsManager.Instance && AdsManager.Instance.CheckIsRemoveAdsBought());

            if (showNoAds)
            {
                items.Add(Header(content, "BEST OFFER FOR YOU", ref y));
                _noAdsCard = NoAdsCard(content, ref y);
                items.Add(_noAdsCard);
                y -= 26;
            }

            items.Add(Header(content, "SPECIAL PACKS", ref y));
            var packRow = UIKit.Rect("Packs", content).Place(new Vector2(.5f, 1), new Vector2(0, y - 236), new Vector2(880, 440));
            var arts = new[] { "NewUI/Shop/Pack1", "NewUI/Shop/Pack2", "NewUI/Shop/Pack3" };
            var labels = new string[3];
            for (int k = 0; k < 3; k++) labels[k] = IAPManager.PackCash(k).ToString("F0") + " CASH\n+" + ((k + 1) * 10) + " GEMS";
            var prices = new[] { "$5.99", "$7.99", "$9.99" };
            var tags = new[] { "", "POPULAR", "BEST VALUE" };
            for (int i = 0; i < 3; i++)
                items.Add(PackCard(packRow, i, arts[i], labels[i], OldPrice(PackIndex[i], prices[i]), tags[i]));
            y -= 482;

            items.Add(Header(content, "CASH OFFERS", ref y));
            var offerRow = UIKit.Rect("Offers", content).Place(new Vector2(.5f, 1), new Vector2(0, y - 170), new Vector2(880, 340));
            _gemOffers.Clear();
            for (int i = 0; i < OfferGems.Length; i++) items.Add(CashOffer(offerRow, i));
            y -= 370;

            content.sizeDelta = new Vector2(0, -y + 10);

            _card.gameObject.AddComponent<KillTweensOnDestroy>();
            UIKit.Pop(_card, .75f, .35f);
            UIKit.StaggerPop(items, .15f, .05f);
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(false);
            Refresh();
        }

        static Transform Header(RectTransform content, string title, ref float y)
        {
            var h = UIKit.Rect("Header_" + title, content).Place(new Vector2(.5f, 1), new Vector2(0, y - 34), new Vector2(880, 64));
            var l = UIKit.Label(h, title, 46, UIKit.Brown, TextAnchor.MiddleCenter, false);
            l.rectTransform.Stretch();
            foreach (var side in new[] { -1, 1 })
            {
                var line = UIKit.Img(h, "Line", UIKit.Rounded, UIKit.RowEdge);
                line.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(side * 330, 0), new Vector2(170, 8));
            }
            y -= 78;
            return h;
        }

        RectTransform NoAdsCard(RectTransform content, ref float y)
        {
            var face = UIKit.Block(content, "NoAds", UIKit.Purple, UIKit.PurpleDark, 10f);
            var rt = (RectTransform)face.transform.parent;
            rt.Place(new Vector2(.5f, 1), new Vector2(0, y - 160), new Vector2(880, 320));
            face.gameObject.AddComponent<RectMask2D>();

            var glow = UIKit.Img(face.transform, "Glow", UIKit.SoftGlow, new Color(1f, .9f, .5f, .55f));
            glow.rectTransform.Place(new Vector2(0, .5f), new Vector2(160, 0), new Vector2(360, 360));
            glow.transform.DOScale(1.12f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            var art = Resources.Load<Sprite>("NewUI/Shop/NoAdsArt");
            if (art)
            {
                var a = UIKit.Img(face.transform, "Art", art, Color.white);
                a.preserveAspect = true;
                a.rectTransform.Place(new Vector2(0, .5f), new Vector2(160, 4), new Vector2(250, 250));
                a.transform.DOLocalMoveY(a.transform.localPosition.y + 10, 1.1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            }
            var t = UIKit.Label(face.transform, "REMOVE ADS", 58, Color.white, TextAnchor.UpperLeft, true);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(585, -66), new Vector2(530, 74));
            var d = UIKit.Label(face.transform, "No forced ads and no banners.\nFree rewards still there!", 32, UIKit.Yellow, TextAnchor.UpperLeft, false);
            d.rectTransform.Place(new Vector2(0, 1), new Vector2(585, -146), new Vector2(530, 90));
            d.resizeTextForBestFit = true; d.resizeTextMaxSize = 32; d.resizeTextMinSize = 22;

            var buy = UIKit.CandyButton(face.transform, "Buy", UIKit.Green, UIKit.GreenDark, OldPrice(NoAdsIndex, "$2.99"), null, 46);
            ((RectTransform)buy.transform).Place(new Vector2(0, 0), new Vector2(585, 70), new Vector2(300, 108));
            buy.onClick.AddListener(() => Buy(NoAdsIndex));
            UIKit.Pulse(buy.transform, 1.06f, .55f);

            Sweep(face.rectTransform);
            y -= 330;
            return rt;
        }

        Transform PackCard(RectTransform row, int i, string artPath, string label, string price, string tag)
        {
            float w = 278, x = (i - 1) * 294f;
            var face = UIKit.Block(row, "Pack" + i, i == 2 ? UIKit.Hex("FFF6D8") : UIKit.RowBlue, i == 2 ? UIKit.Gold : UIKit.RowEdge, 8f);
            var rt = (RectTransform)face.transform.parent;
            rt.Place(new Vector2(.5f, .5f), new Vector2(x, 0), new Vector2(w, 440));
            face.gameObject.AddComponent<RectMask2D>();

            var art = Resources.Load<Sprite>(artPath);
            if (art)
            {
                var a = UIKit.Img(face.transform, "Art", art, Color.white);
                a.preserveAspect = true;
                a.rectTransform.Place(new Vector2(.5f, 1), new Vector2(0, -112), new Vector2(240, 190));
                a.transform.DOScale(1.05f, .9f + i * .15f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            }
            var l = UIKit.Label(face.transform, label, 34, UIKit.Brown, TextAnchor.MiddleCenter, false);
            l.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 170), new Vector2(w - 20, 90));
            var buy = UIKit.CandyButton(face.transform, "Buy", UIKit.Green, UIKit.GreenDark, price, null, 40);
            ((RectTransform)buy.transform).Place(new Vector2(.5f, 0), new Vector2(0, 66), new Vector2(w - 50, 96));
            int idx = PackIndex[i];
            buy.onClick.AddListener(() => Buy(idx));

            if (!string.IsNullOrEmpty(tag))
            {
                var tg = UIKit.Block(rt, "Tag", i == 2 ? UIKit.Red : UIKit.Blue, i == 2 ? UIKit.RedDark : UIKit.BlueDark, 6f);
                var trt = (RectTransform)tg.transform.parent;
                trt.Place(new Vector2(.5f, 1), new Vector2(0, 6), new Vector2(i == 2 ? 230 : 190, 54));
                UIKit.Label(tg.transform, tag, 30, Color.white).rectTransform.Stretch(0, 0, 0, 4);
                trt.localRotation = Quaternion.Euler(0, 0, i == 2 ? -4 : 4);
                if (i == 2) { UIKit.Pulse(trt, 1.08f, .5f); Sweep(face.rectTransform); }
            }
            return rt;
        }

        Transform CashOffer(RectTransform row, int i)
        {
            float w = 278, x = (i - 1) * 294f;
            var face = UIKit.Block(row, "Offer" + i, UIKit.RowBlue, UIKit.RowEdge, 8f);
            var rt = (RectTransform)face.transform.parent;
            rt.Place(new Vector2(.5f, .5f), new Vector2(x, 0), new Vector2(w, 340));

            var tile = UIKit.Img(face.transform, "Tile", UIKit.Circle, Color.white);
            tile.rectTransform.Place(new Vector2(.5f, 1), new Vector2(0, -92), new Vector2(140, 140));
            if (UIKit.CashIcon)
            {
                for (int k = 0; k <= i; k++) // more bills for the bigger offers
                {
                    var c = UIKit.Img(tile.transform, "Cash", UIKit.CashIcon, Color.white);
                    c.preserveAspect = true;
                    c.rectTransform.Place(new Vector2(.5f, .5f), new Vector2((k - i * .5f) * 22f, (k - i * .5f) * 10f), new Vector2(104, 104));
                }
            }
            var amount = UIKit.Label(face.transform, "+" + UIKit.Short(ABTestConfig.Price(OfferCash[i])), 50, UIKit.Brown, TextAnchor.MiddleCenter, false);
            amount.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(w - 20, 64));

            int gems = OfferGems[i], cash = ABTestConfig.Price(OfferCash[i]);
            var buy = UIKit.CandyButton(face.transform, "Gems", UIKit.Gold, UIKit.GoldDark, gems.ToString(), UIKit.GemIcon, 42);
            ((RectTransform)buy.transform).Place(new Vector2(.5f, 0), new Vector2(0, 64), new Vector2(w - 60, 96));
            buy.onClick.AddListener(() => TradeGems(gems, cash, rt));
            _gemOffers.Add(buy);
            return rt;
        }

        void TradeGems(int gems, int cash, RectTransform from)
        {
            var eco = EconomyManager.Instance;
            if (!eco) return;
            if (!eco.PlayerHasGems(gems))
            {
                // not enough gems: point at the packs
                IdleChefEventController.PlayAlarm?.Invoke("Not enough gems");
                var packs = _card.GetComponentsInChildren<RectTransform>(true);
                foreach (var p in packs) if (p.name == "Packs") { p.DOKill(); p.DOPunchScale(Vector3.one * .06f, .4f, 6, .6f).SetUpdate(true); }
                return;
            }
            eco.RemoveGems(gems);
            if (CashTweener.Instance) CashTweener.Instance.SpawnCash(from, () => { }, cash);
            else eco.AddCash(cash);
            from.DOKill(); from.localScale = Vector3.one;
            from.DOPunchScale(Vector3.one * .08f, .35f, 6, .6f).SetUpdate(true);
            GameProgressTrackingEvents.Instance?.LogProgressionEvent("Store_GemsToCash", cash, eco.GameEconomy);
            Refresh();
        }

        // soft white light that sweeps across a card every few seconds
        static void Sweep(RectTransform area)
        {
            var s = UIKit.Img(area, "Sweep", UIKit.Rounded, new Color(1, 1, 1, .28f));
            s.rectTransform.anchorMin = new Vector2(0, 0); s.rectTransform.anchorMax = new Vector2(0, 1);
            s.rectTransform.pivot = new Vector2(.5f, .5f); s.rectTransform.sizeDelta = new Vector2(70, 160);
            s.rectTransform.localRotation = Quaternion.Euler(0, 0, -18);
            float w = Mathf.Max(300, area.rect.width);
            s.rectTransform.anchoredPosition = new Vector2(-120, 0);
            DOTween.Sequence().SetUpdate(true).SetLoops(-1)
                .Append(s.rectTransform.DOAnchorPosX(w + 120, .8f).SetEase(Ease.InOutSine))
                .AppendInterval(2.2f)
                .AppendCallback(() => { if (s) s.rectTransform.anchoredPosition = new Vector2(-120, 0); })
                .SetLink(s.gameObject);
        }

        void Update()
        {
            if (!_root) return;
            _refresh -= Time.unscaledDeltaTime;
            if (_refresh <= 0) { _refresh = .3f; Refresh(); }
        }

        void Refresh()
        {
            var eco = EconomyManager.Instance;
            for (int i = 0; i < _gemOffers.Count; i++)
            {
                bool can = eco && eco.PlayerHasGems(OfferGems[i]);
                UIKit.Paint(_gemOffers[i], can ? UIKit.Gold : UIKit.Grey, can ? UIKit.GoldDark : UIKit.GreyDark);
            }
            if (_noAdsCard && AdsManager.Instance && AdsManager.Instance.CheckIsRemoveAdsBought())
                _noAdsCard.gameObject.SetActive(false);
        }

        void Close()
        {
            if (_open == this) _open = null;
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(true);
            _card.DOKill();
            _card.DOScale(.75f, .18f).SetEase(Ease.InBack).SetUpdate(true);
            _root.GetComponent<CanvasGroup>().DOFade(0, .18f).SetUpdate(true).OnComplete(() => { if (_root) Destroy(_root.gameObject); Destroy(gameObject); });
        }

        void OnDestroy()
        {
            if (_open == this) _open = null;
            if (_root) _root.DOKill();
        }
    }
}
