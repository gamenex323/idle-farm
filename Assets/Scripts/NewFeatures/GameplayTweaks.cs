using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // Small gameplay/UI behaviours added at runtime to every mart scene (see NewFeaturesBootstrap):
    //  - [Gates] Achievements and Daily Tasks HUD buttons appear only after the first achievement / daily task
    //    of that list is completed (then stay for good)
    //  - [Tutorial] the tutorial text shows ~4 s, hides for 15 s, then shows again (the arrow stays)
    //  - [Boosters] the old booster buttons no longer pop up asking for an ad; boosters now come from the
    //    pickups on the floor, and the button only appears (with its timer) while a claimed booster runs
    public class GameplayTweaks : MonoBehaviour
    {
        const float TutorialShow = 4f, TutorialHide = 15f;

        private Button _achBtn, _dailyBtn;
        private AcheivementsManager _am;

        private GameObject _tutorialMsg;
        private CanvasGroup _tutorialGroup;
        private string _lastTutorialText;
        private TMP_Text _tutorialText;
        private float _tutorialClock;

        public static bool Active => _inst;
        private static GameplayTweaks _inst;

        public static void Create()
        {
            if (FindFirstObjectByType<GameplayTweaks>()) return;
            new GameObject("GameplayTweaks").AddComponent<GameplayTweaks>();
        }

        private void Awake() { _inst = this; }

        private IEnumerator Start()
        {
            yield return null; // let the scene's own Start() run first
            SetupBoosters();
            SetupGates();
            SetupTutorial();
            SetupHud();
        }

        private void Update()
        {
            UpdateGates();
            UpdateTutorial();
            UpdateHud();
        }

        // ---------------- HUD ----------------
        // left column: settings, daily tasks, achievements, mart switch; right column: remove ads, shop.
        // Same tile size and the same distance from the screen edge on both sides. The gift (mini game) button is
        // gone, and Remove Ads only shows after the first interstitial.
        const float Tile = 106f, Edge = 26f, Gap = 32f, MartGap = 40f; // [HUD] bigger tiles, more room between them; mart switch sits further down
        private RectTransform _hudRoot;
        private readonly List<RectTransform> _left = new List<RectTransform>(), _right = new List<RectTransform>();
        private GameObject _removeAds;
        private RectTransform _mart;
        private float _hudCheck;

        void SetupHud()
        {
            Transform settings = null, quest = null, ach = null, mart = null, mini = null, noAds = null, shop = null, msg = null, alarm = null, adBreak = null;
            foreach (var t in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                switch (t.name)
                {
                    case "Settings_BTN": settings = t; break;
                    case "Quest": quest = t; break;
                    case "Achievements Opner": ach = t; break;
                    case "Mart Switch": mart = t; break;
                    case "MiniGame": if (t.GetComponent<Button>()) mini = t; break;
                    case "RemoveAds_BTN": noAds = t; break;
                    case "Shop_BTN": shop = t; break;
                    case "Onboarding Msg": msg = t; break;
                    case "Alarm": alarm = t; break;
                    case "Ad Break": adBreak = t; break;
                }
            }
            if (mini) mini.gameObject.SetActive(false); // [HUD] gift / mini game button removed
            // [Tutorial] smaller tutorial / alarm strips ("Unlock the field", "Pick burger" ...)
            // ("You are losing customers" alarm was too small: kept bigger)
            if (msg) msg.localScale = Vector3.one * .64f; // tutorial strip (.6 too small, .68 / .75 too big)
            if (alarm) alarm.localScale = Vector3.one * .88f;
            if (adBreak) adBreak.localScale = Vector3.one * .75f;
            if (!settings || !shop) return;
            _hudRoot = (RectTransform)settings.parent;
            foreach (var t in new[] { settings, quest, ach, mart }) if (t) { Reparent((RectTransform)t, 0); _left.Add((RectTransform)t); }
            foreach (var t in new[] { noAds, shop }) if (t) { Reparent((RectTransform)t, 1); _right.Add((RectTransform)t); }
            if (noAds) _removeAds = noAds.gameObject;
            if (mart) { _mart = (RectTransform)mart; MartBadge(_mart); }
            StorePanel.Hook(shop.GetComponent<Button>()); // [Store] RC "newShop"
            LayoutHud();
        }

        // [Mart2] the old white dot with a plain "2" -> a round blue badge with a white ring and the panel font
        void MartBadge(RectTransform mart)
        {
            if (!ABTestConfig.NewUI) return;
            string num = "2";
            foreach (var tx in mart.GetComponentsInChildren<Text>(true)) { if (!string.IsNullOrEmpty(tx.text)) num = tx.text.Trim(); tx.gameObject.SetActive(false); }
            foreach (var im in mart.GetComponentsInChildren<Image>(true)) if (im.transform != mart && im.sprite && im.sprite.name == "Knob") im.gameObject.SetActive(false);
            // the farm picture sits on a rounded candy tile like the other HUD buttons
            var mi = mart.GetComponent<Image>();
            if (mi && mi.sprite && !mart.Find("NewUI_MartIcon"))
            {
                var pic = UIKit.Img(mart, "NewUI_MartIcon", mi.sprite, Color.white);
                pic.preserveAspect = true; pic.rectTransform.Stretch(8, 8, 12, 16);
                pic.transform.SetAsFirstSibling();
                mi.sprite = UIKit.Rounded; mi.type = Image.Type.Sliced; mi.color = UIKit.Hex("FF8A3D");
                var lip = mart.gameObject.AddComponent<Shadow>(); lip.effectColor = UIKit.Hex("C2561C"); lip.effectDistance = new Vector2(0, -8);
            }
            var ring = UIKit.Img(mart, "NewUI_MartBadge", UIKit.Circle, Color.white);
            ring.rectTransform.Place(new Vector2(1, 0), new Vector2(-10, 12), new Vector2(54, 54));
            var sh = ring.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .35f); sh.effectDistance = new Vector2(0, -3);
            var dot = UIKit.Img(ring.transform, "Dot", UIKit.Circle, UIKit.Blue);
            dot.rectTransform.Stretch(5, 5, 5, 5);
            var l = UIKit.Label(dot.transform, num, 36, Color.white);
            l.rectTransform.Stretch(0, 0, 0, 2);
            var o = l.gameObject.AddComponent<Outline>(); o.effectColor = UIKit.BlueDark; o.effectDistance = new Vector2(2, -2);
        }

        void Reparent(RectTransform t, float side)
        {
            if (t.parent != _hudRoot) t.SetParent(_hudRoot, false);
            t.anchorMin = t.anchorMax = new Vector2(side, 1);
            t.pivot = new Vector2(.5f, .5f);
            t.sizeDelta = new Vector2(Tile, Tile);
            // [HUD] the old EnableScaleEffect (Shop_BTN) re-tweens to the scale it captured on enable; when that
            // tween finished after this setup the store button stayed smaller than the other tiles
            foreach (var e in t.GetComponents<EnableScaleEffect>()) e.enabled = false;
            t.DOKill();
            t.localScale = Vector3.one;
        }

        // [HUD] the right column starts under the real bottom edge of the gem counter (it was overlapping it)
        float RightColumnTop()
        {
            float top = 250f;
            var canvas = _hudRoot ? _hudRoot.GetComponentInParent<Canvas>() : null;
            if (!canvas) return -(top + 30f + Tile * .5f);
            canvas = canvas.rootCanvas;
            float sf = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f;
            var corners = new Vector3[4];
            foreach (var n in new[] { "GemBar", "CashBar" })
            {
                var bar = _hudRoot.Find(n) as RectTransform;
                if (!bar || !bar.gameObject.activeInHierarchy) continue;
                bar.GetWorldCorners(corners);
                float bottom = canvas.renderMode == RenderMode.ScreenSpaceOverlay
                    ? (Screen.height - corners[0].y) / sf
                    : top;
                if (bottom > 0 && bottom < 600) top = Mathf.Max(top, bottom);
            }
            return -(top + 30f + Tile * .5f);
        }

        void LayoutHud()
        {
            float y = -120f;  // left column starts under the top bar
            foreach (var t in _left)
            {
                if (!t || !t.gameObject.activeSelf) continue;
                if (t == _mart) y -= MartGap;
                t.anchoredPosition = new Vector2(Edge + Tile * .5f, y);
                y -= Tile + Gap;
            }
            y = RightColumnTop(); // right column starts under the cash / gem counters
            foreach (var t in _right)
            {
                if (!t || !t.gameObject.activeSelf) continue;
                t.anchoredPosition = new Vector2(-(Edge + Tile * .5f), y);
                y -= Tile + Gap;
            }
        }

        void UpdateHud()
        {
            if (!_hudRoot) return;
            _hudCheck -= Time.unscaledDeltaTime;
            if (_hudCheck > 0) return;
            _hudCheck = .5f;
            if (_removeAds)
            {
                bool bought = AdsManager.Instance && AdsManager.Instance.CheckIsRemoveAdsBought();
                bool show = !bought && PlayerPrefs.GetInt("NF_InterShown", 0) > 0;
                if (_removeAds.activeSelf != show)
                {
                    _removeAds.SetActive(show);
                    if (show) { _removeAds.transform.localScale = Vector3.zero; _removeAds.transform.DOScale(1f, .45f).SetEase(Ease.OutBack); }
                }
            }
            LayoutHud();
        }

        // ---------------- boosters ----------------
        void SetupBoosters()
        {
            foreach (var pc in FindObjectsByType<PowerUpController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                pc.enabled = false; // no more timed "watch ad" booster buttons
            foreach (var b in FindObjectsByType<BoosterButton>(FindObjectsSortMode.None))
                if (!IsInUse(b)) b.gameObject.SetActive(false);
        }

        static readonly FieldInfo InUseField = typeof(BoosterButton).GetField("inUse", BindingFlags.NonPublic | BindingFlags.Instance);
        static bool IsInUse(BoosterButton b) => InUseField != null && (bool)InUseField.GetValue(b);

        // shows the booster's button already running (timer + bar), used when a floor pickup is claimed
        public static bool RunBooster(GameEnums.Boosters type)
        {
            foreach (var b in FindObjectsByType<BoosterButton>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (b.boosterType != type) continue;
                if (b.gameObject.activeSelf && IsInUse(b)) return true; // already running
                for (var t = b.transform.parent; t; t = t.parent) if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
                b.gameObject.SetActive(true);
                b.EnableBooster();
                b.transform.DOKill();
                b.transform.localScale = Vector3.one * .4f;
                b.transform.DOScale(1f, .4f).SetEase(Ease.OutBack);
                return true;
            }
            return false;
        }

        // ---------------- achievement gates ----------------
        void SetupGates()
        {
            _am = FindFirstObjectByType<AcheivementsManager>(FindObjectsInactive.Include);
            foreach (var b in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (b.name == "Achievements Opner") _achBtn = b;
                if (b.name == "Quest") _dailyBtn = b;
            }
            if (_achBtn && !IdleChefGameData.GetBool("AchievementsButtonUnlocked")) _achBtn.gameObject.SetActive(false);
            if (_dailyBtn && !IdleChefGameData.GetBool("DailyButtonUnlocked")) _dailyBtn.gameObject.SetActive(false);
        }

        float _gateCheck;

        void UpdateGates()
        {
            if (!_am) return;
            _gateCheck -= Time.unscaledDeltaTime;
            if (_gateCheck > 0) return;
            _gateCheck = .5f;
            Gate(_achBtn, _am.achievements, "AchievementsButtonUnlocked");
            Gate(_dailyBtn, _am.dailyAchievements, "DailyButtonUnlocked");
        }

        static void Gate(Button btn, List<Acheivements> list, string key)
        {
            if (!btn || btn.gameObject.activeSelf) return;
            bool any = false;
            foreach (var a in list) if (a.isCompleted || a.IsCollected) { any = true; break; }
            if (!any) return;
            if (UIReskin.AnyPanelOpen()) return; // [Panels] one at a time: wait until the open panel is closed
            IdleChefGameData.SetBool(key, true);
            btn.gameObject.SetActive(true);
            bool daily = key.StartsWith("Daily");
            // the unlock popup comes first; closing it opens the panel itself
            UnlockPopup.Show(daily ? "DAILY TASKS UNLOCKED" : "ACHIEVEMENTS UNLOCKED",
                Resources.Load<Sprite>(daily ? "NewUI/Icons/quest" : "NewUI/Icons/Achievment_icon"),
                daily ? "COMPLETE DAILY TASKS\nTO EARN REWARDS" : "REACH GOALS\nTO EARN BIG REWARDS",
                () => { if (btn) btn.onClick.Invoke(); });
            btn.transform.DOKill();
            btn.transform.localScale = Vector3.zero;
            btn.transform.DOScale(1f, .5f).SetEase(Ease.OutBack);
        }

        // ---------------- tutorial text ----------------
        void SetupTutorial()
        {
            var ob = FindFirstObjectByType<IdleChefOnboarding>(FindObjectsInactive.Include);
            if (!ob) return;
            _tutorialMsg = typeof(IdleChefOnboarding).GetField("displayMsg", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(ob) as GameObject;
            _tutorialText = typeof(IdleChefOnboarding).GetField("onBoardingText", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(ob) as TMP_Text;
            if (!_tutorialMsg) return;
            _tutorialGroup = _tutorialMsg.GetComponent<CanvasGroup>() ? _tutorialMsg.GetComponent<CanvasGroup>() : _tutorialMsg.AddComponent<CanvasGroup>();
        }

        void UpdateTutorial()
        {
            if (!_tutorialGroup) return;
            if (!_tutorialMsg.activeInHierarchy) { _tutorialClock = 0; _tutorialGroup.alpha = 1; return; }

            var text = _tutorialText ? _tutorialText.text : null;
            if (text != _lastTutorialText) { _lastTutorialText = text; _tutorialClock = 0; } // new step: show it again

            _tutorialClock += Time.unscaledDeltaTime;
            float cycle = TutorialShow + TutorialHide;
            float t = _tutorialClock % cycle;
            float target = t < TutorialShow ? 1f : 0f;
            _tutorialGroup.alpha = Mathf.MoveTowards(_tutorialGroup.alpha, target, Time.unscaledDeltaTime * 4f);
        }
    }

    // "QUEST UNLOCKED" style popup: ribbon, showcase with the icon, one line, CONTINUE
    public class UnlockPopup : MonoBehaviour
    {
        public static bool IsOpen => _count > 0;
        private static int _count;

        public static void Show(string title, Sprite icon, string text, System.Action onClose = null)
        {
            var go = new GameObject("UnlockPopup");
            var p = go.AddComponent<UnlockPopup>();
            p._onClose = onClose;
            p.Build(title, icon, text);
        }

        private System.Action _onClose;
        private void OnEnable() { _count++; }
        private void OnDestroy() { _count--; }

        private RectTransform _root, _card;

        void Build(string title, Sprite icon, string text)
        {
            _root = UIKit.Rect("UnlockPopup", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>(); dim.color = UIKit.Dim;
            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 40), new Vector2(800, 900));
            var face = UIKit.Panel(_card);
            UIKit.Ribbon(_card, title, false, new Vector2(0, -6), new Vector2(840, 124));
            var show = UIKit.Showcase(face.transform);
            show.anchorMin = new Vector2(0, 1); show.anchorMax = new Vector2(1, 1); show.pivot = new Vector2(.5f, 1);
            show.offsetMin = new Vector2(48, -540); show.offsetMax = new Vector2(-48, -150);
            if (icon)
            {
                var tile = UIKit.Block(show, "Tile", Color.white, UIKit.CreamDark, 10f);
                ((RectTransform)tile.transform.parent).Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(250, 250));
                UIKit.Img(tile.transform, "Icon", icon, Color.white).rectTransform.Stretch(30, 30, 26, 34);
                tile.transform.parent.DOScale(1.06f, .8f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            }
            var l = UIKit.Label(face.transform, text, 44, UIKit.TextDark, TextAnchor.MiddleCenter, false);
            l.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 250), new Vector2(700, 140));
            var ok = UIKit.CandyButton(face.transform, "Continue", UIKit.Green, UIKit.GreenDark, "CONTINUE", null, 52);
            ((RectTransform)ok.transform).Place(new Vector2(.5f, 0), new Vector2(0, 110), new Vector2(380, 130));
            ok.onClick.AddListener(() =>
            {
                Destroy(_root.gameObject); Destroy(gameObject);
                var cb = _onClose; _onClose = null; cb?.Invoke();
            });
            _card.gameObject.AddComponent<KillTweensOnDestroy>();
            UIKit.Pop(_card, .6f, .45f);
            UIKit.StaggerPop(new Transform[] { show, l.transform, ok.transform }, .15f, .08f); // [Anim]
        }
    }
}
