using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [AdBreak] Remove Ads offer opened from the cross on the ad-break bubble.
    // The purchase itself goes through the game's existing Remove Ads IAP button (PurchaseUIManager.removeAdsBtn),
    // so the store flow, receipt handling and the "RemoveAds" save stay exactly as they are.
    public class RemoveAdsOffer : MonoBehaviour
    {
        private static RemoveAdsOffer _open;
        public static bool IsOpen => _open;

        private Action<bool> _onClose;
        private RectTransform _root, _card;
        private bool _waitingPurchase;
        private float _waitTime;

        private GameObject _shop;   // the game's own shop panel (No Ads page), when used

        // true when the last offer was the game's own shop panel. Its Close button already shows an
        // interstitial, so the ad break must not show a second one after it.
        public static bool LastUsedShop { get; private set; }

        public static void Open(Action<bool> onClose)
        {
            if (_open) { _open._onClose = onClose; return; }
            _open = new GameObject("RemoveAdsOffer").AddComponent<RemoveAdsOffer>();
            _open._onClose = onClose;
            // preferred: the game's existing Remove Ads panel (same button as the shop's Remove Ads icon)
            var btn = ShopRemoveAdsButton();
            if (btn && btn.onClick.GetPersistentEventCount() > 0 && btn.onClick.GetPersistentTarget(0) is GameObject shop)
            {
                LastUsedShop = true;
                _open._shop = shop;
                btn.onClick.Invoke();
                GameProgressTrackingEvents.Instance?.LogProgressionEvent("RemoveAds_Offer_Shown", 1, 1);
                return;
            }
            LastUsedShop = false;
            _open.Build();
        }

        // [NoAdsOffer] the game's Remove Ads page on its own (after every N interstitials)
        public static void OpenShopPage()
        {
            if (_open || AdsManager.Instance == null || AdsManager.Instance.CheckIsRemoveAdsBought()) return;
            Open(null);
        }

        private static Button ShopRemoveAdsButton()
        {
            var ui = PurchaseUIManager.ins ? PurchaseUIManager.ins : FindFirstObjectByType<PurchaseUIManager>(FindObjectsInactive.Include);
            return ui && ui.removeAdsBtn ? ui.removeAdsBtn.GetComponent<Button>() : null;
        }

        public static void CloseIfOpen()
        {
            if (_open) _open.Close(false);
        }

        private void Build()
        {
            _root = UIKit.Rect("RemoveAdsOffer", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>();
            dim.color = UIKit.Dim;
            dim.raycastTarget = true;
            var cg = _root.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0; cg.DOFade(1, .2f).SetUpdate(true);

            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 40), new Vector2(860, 1020));
            var face = UIKit.Panel(_card);

            // header ribbon
            UIKit.Ribbon(_card, "BEST OFFER FOR YOU", true, new Vector2(0, -6), new Vector2(880, 140));

            // big icon: ad badge with a red "no" ring
            var icon = UIKit.Rect("Icon", face.transform).Place(new Vector2(.5f, 1f), new Vector2(0, -360), new Vector2(300, 300));
            var glow = UIKit.Img(icon, "Glow", UIKit.SoftGlow, new Color(1f, .85f, .35f, .9f));
            glow.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(520, 520));
            glow.transform.DOScale(1.1f, .9f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            var lip = UIKit.Img(icon, "Lip", UIKit.Circle, UIKit.BlueDark); lip.rectTransform.Stretch(20, 20, 20, 20);
            var disc = UIKit.Img(icon, "Disc", UIKit.Circle, UIKit.Blue); disc.rectTransform.Stretch(20, 20, 20, 32);
            if (UIKit.AdIcon) UIKit.Img(disc.transform, "Ad", UIKit.AdIcon, Color.white).rectTransform.Stretch(60, 60, 60, 60);
            else UIKit.Label(disc.transform, "AD", 110, Color.white);
            var slash = UIKit.Img(icon, "Slash", UIKit.Rounded, UIKit.Red);
            slash.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(300, 34));
            slash.transform.localEulerAngles = new Vector3(0, 0, -40);
            slash.gameObject.AddComponent<Outline>().effectColor = Color.white;

            // perks
            var perks = UIKit.Rect("Perks", face.transform);
            perks.anchorMin = new Vector2(0, 0); perks.anchorMax = new Vector2(1, 0);
            perks.offsetMin = new Vector2(80, 260); perks.offsetMax = new Vector2(-80, 470);
            var v = perks.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 12; v.childControlHeight = true; v.childControlWidth = true; v.childForceExpandHeight = true;
            Perk(perks, "No ad breaks while you play");
            Perk(perks, "No banner at the bottom");
            Perk(perks, "Free boosts from videos stay available");

            // buy button
            var buy = UIKit.CandyButton(face.transform, "Buy", UIKit.Green, UIKit.GreenDark, PriceText(), null, 58);
            ((RectTransform)buy.transform).Place(new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(560, 150));
            buy.onClick.AddListener(Buy);
            // [Anim] the buy button pops in last, then keeps a soft pulse
            buy.transform.localScale = Vector3.zero;
            DOTween.Sequence().SetUpdate(true).SetLink(buy.gameObject)
                .AppendInterval(.55f)
                .Append(buy.transform.DOScale(1f, .35f).SetEase(Ease.OutBack))
                .AppendCallback(() => buy.transform.DOScale(1.05f, .6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true));

            var later = UIKit.Label(face.transform, "Watch the ad", 38, UIKit.BrownSoft, TextAnchor.MiddleCenter, false);
            later.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 50), new Vector2(500, 60));
            var laterBtn = later.gameObject.AddComponent<Button>();
            later.raycastTarget = true;
            laterBtn.onClick.AddListener(() => Close(false));

            var close = UIKit.CloseButton(_card, 110);
            ((RectTransform)close.transform).Place(new Vector2(1, 1), new Vector2(-20, -20), new Vector2(110, 110));
            close.onClick.AddListener(() => Close(false));

            UIKit.Pop(_card, .7f, .4f);
            // [Anim] icon, perk rows and the "watch the ad" link come in one by one; the red slash strikes through
            var items = new System.Collections.Generic.List<Transform> { icon };
            foreach (Transform r in perks) items.Add(r);
            items.Add(later.transform);
            UIKit.StaggerPop(items, .15f, .08f);
            slash.transform.localScale = new Vector3(0, 1, 1);
            slash.transform.DOScaleX(1f, .3f).SetDelay(.45f).SetEase(Ease.OutBack).SetUpdate(true);
            GameProgressTrackingEvents.Instance?.LogProgressionEvent("RemoveAds_Offer_Shown", 1, 1);
        }

        private static void Perk(Transform parent, string text)
        {
            var row = UIKit.Rect("Perk", parent);
            var tick = UIKit.Img(row, "Tick", UIKit.Circle, UIKit.Green);
            tick.rectTransform.Place(new Vector2(0, .5f), new Vector2(30, 0), new Vector2(52, 52));
            // tick drawn from two bars (no font glyph needed)
            var s1 = UIKit.Img(tick.transform, "A", UIKit.Rounded, Color.white);
            s1.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(-8, -4), new Vector2(20, 9));
            s1.transform.localEulerAngles = new Vector3(0, 0, -45);
            var s2 = UIKit.Img(tick.transform, "B", UIKit.Rounded, Color.white);
            s2.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(5, 2), new Vector2(32, 9));
            s2.transform.localEulerAngles = new Vector3(0, 0, 50);
            var t = UIKit.Label(row, text, 40, UIKit.Brown, TextAnchor.MiddleLeft, false);
            t.rectTransform.Stretch(80, 0, 0, 0);
        }

        private static Button ExistingRemoveAdsButton()
        {
            var ui = PurchaseUIManager.ins ? PurchaseUIManager.ins : FindFirstObjectByType<PurchaseUIManager>(FindObjectsInactive.Include);
            if (!ui || !ui.removeAdsBtn) return null;
            return ui.removeAdsBtn.GetComponentInChildren<Button>(true);
        }

        // localized store price from the existing IAP button's label, if it shows one
        private static string PriceText()
        {
            var b = ExistingRemoveAdsButton();
            if (b)
            {
                foreach (var t in b.GetComponentsInChildren<Text>(true))
                    if (!string.IsNullOrEmpty(t.text) && System.Text.RegularExpressions.Regex.IsMatch(t.text, @"\d"))
                        return t.text;
                foreach (var t in b.GetComponentsInChildren<TMPro.TMP_Text>(true))
                    if (!string.IsNullOrEmpty(t.text) && System.Text.RegularExpressions.Regex.IsMatch(t.text, @"\d"))
                        return t.text;
            }
            return "REMOVE ADS";
        }

        private void Buy()
        {
            var shopBtn = ShopRemoveAdsButton();
            if (shopBtn && shopBtn.onClick.GetPersistentEventCount() > 0 && shopBtn.onClick.GetPersistentTarget(0) is GameObject shop)
            {
                // hand over to the game's own Remove Ads page (it owns the store purchase)
                _shop = shop;
                LastUsedShop = true;
                shopBtn.onClick.Invoke();
                if (_root) Destroy(_root.gameObject);
                _root = null;
                return;
            }
            var b = ExistingRemoveAdsButton();
            if (!b)
            {
                Debug.LogWarning("[RemoveAdsOffer] Remove Ads IAP button not found in this scene.");
                return;
            }
            _waitingPurchase = true;
            _waitTime = 0;
            b.onClick.Invoke(); // same path as tapping the shop's Remove Ads button
        }

        private void Update()
        {
            if (AdsManager.Instance && AdsManager.Instance.CheckIsRemoveAdsBought())
            {
                Close(true);
                return;
            }
            if (_shop && !_shop.activeInHierarchy)
            {
                Close(false); // player closed the shop
                return;
            }
            if (_waitingPurchase)
            {
                _waitTime += Time.unscaledDeltaTime;
                if (_waitTime > 120f) _waitingPurchase = false;
            }
        }

        private void Close(bool bought)
        {
            if (_open == this) _open = null;
            var cb = _onClose;
            _onClose = null;
            if (_root)
            {
                _card.DOKill();
                _card.DOScale(.7f, .18f).SetEase(Ease.InBack).SetUpdate(true);
                _root.GetComponent<CanvasGroup>().DOFade(0, .18f).SetUpdate(true).OnComplete(() =>
                {
                    if (_root) Destroy(_root.gameObject);
                    Destroy(gameObject);
                });
            }
            else Destroy(gameObject);
            if (!bought && _shop && _shop.activeInHierarchy) _shop.SetActive(false);
            if (bought) GameProgressTrackingEvents.Instance?.LogProgressionEvent("RemoveAds_Offer_Bought", 1, 1);
            cb?.Invoke(bought);
        }
    }
}
