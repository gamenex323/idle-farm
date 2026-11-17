using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [WorkerPanel] New look for the worker panel (hire / speed / capacity) plus "try a worker free" rewarded options.
    // It sits on top of the old WorkerUpgradesPanel: the old panel still opens/closes the same way (trigger zone) and
    // still runs all the purchase logic; this panel only draws a cleaner UI and presses the old buttons.
    public class WorkerPanelSkin : MonoBehaviour
    {
        [SerializeField] private float shortTrial = 120f;  // 2 minutes, 1 ad
        [SerializeField] private float longTrial = 300f;   // 5 minutes, 2 ads

        private WorkerHiringManager _hire;
        private CharactersUpgrades _ai, _pl;
        private RectTransform _workersTab, _playerTab;
        private Button _tabWorkers, _tabPlayer;
        private Row _plSpeedRow, _plCapRow;
        private static bool _showPlayer;
        private Text _ribbonText;
        private CanvasGroup _oldGroup;

        private RectTransform _root, _card;
        private static WorkerPanelSkin _shown;
        public static bool IsOpen => _shown && _shown._root;
        private Row _hireRow, _speedRow, _capRow;
        private Text _teamText, _trialText;
        private readonly List<Image> _teamDots = new List<Image>();
        private Button _try2, _try5;
        private Text _try5Label;
        private int _longAdsWatched;
        private bool _waitingAd;
        private float _refresh;

        class Row
        {
            public RectTransform root;
            public Button cash, gem;
            public Text cashText, gemText, level;
            public RectTransform pips;
            public GameObject max;
            public Button oldCash, oldGem;
            public Text oldCashText, oldGemText;
        }

        public static void AttachAll()
        {
            foreach (var t in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "WorkerUpgradesPanel" && !t.GetComponent<WorkerPanelSkin>())
                    t.gameObject.AddComponent<WorkerPanelSkin>();
        }

        private void OnEnable()
        {
            if (!ABTestConfig.NewUI) return; // Remote Config "NewUI" = false -> original panel
            if (!Bind()) return; // unexpected scene setup: leave the old panel as it is
            if (!_oldGroup) _oldGroup = gameObject.GetComponent<CanvasGroup>() ? gameObject.GetComponent<CanvasGroup>() : gameObject.AddComponent<CanvasGroup>();
            _oldGroup.alpha = 0;
            _oldGroup.blocksRaycasts = false;
            Build();
            _shown = this;
            Refresh();
            UIKit.Pop(_card, .75f, .35f);
            // [Anim] rows pop in one by one
            var rows = new List<Transform>();
            foreach (var r in new[] { _hireRow, _speedRow, _capRow, _plSpeedRow, _plCapRow })
                if (r != null && r.root && r.root.gameObject.activeInHierarchy) rows.Add(r.root);
            UIKit.StaggerPop(rows, .14f, .07f);
        }

        private void OnDisable()
        {
            if (_root) Destroy(_root.gameObject);
            _root = null;
        }

        private bool Bind()
        {
            if (!_hire) _hire = FindFirstObjectByType<WorkerHiringManager>(FindObjectsInactive.Include);
            if (!_ai)
                foreach (var c in FindObjectsByType<CharactersUpgrades>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (c.playerType == CharactersUpgrades.PlayerType.AiPlayer) _ai = c;
                    if (c.playerType == CharactersUpgrades.PlayerType.MainPlayer) _pl = c;
                }
            return _hire && _ai && UIKit.Root;
        }

        static T Field<T>(object o, string name) where T : class =>
            o.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)?.GetValue(o) as T;

        static int ListCount(object o, string name) =>
            (o.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(o) as IList)?.Count ?? 0;

        // icon from the old card that owns this button
        static Sprite OldIcon(Button b)
        {
            var icon = b ? b.transform.parent.Find("icon") : null;
            var img = icon ? icon.GetComponent<Image>() : null;
            return img ? img.sprite : null;
        }

        private void Build()
        {
            if (_root) Destroy(_root.gameObject);
            _root = UIKit.Rect("WorkerPanel", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>();
            dim.color = UIKit.Dim;
            // [WorkerPanel] tapping outside the card no longer closes the panel (only the X does)

            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 20), new Vector2(960, 1570));
            var panelFace = UIKit.Panel(_card);
            var rib = UIKit.Ribbon(_card, "WORKERS", false, new Vector2(0, -4), new Vector2(980, 136));
            _ribbonText = rib.GetComponentInChildren<Text>();

            // [PlayerTab] WORKERS / PLAYER tabs (player speed + stack capacity live here too)
            // small tabs in the gap between the ribbon and the showcase: the worker side keeps its layout
            _tabWorkers = UIKit.CandyButton(panelFace.transform, "TabWorkers", UIKit.Blue, UIKit.BlueDark, "WORKERS", null, 32);
            ((RectTransform)_tabWorkers.transform).Place(new Vector2(.5f, 1f), new Vector2(-160, -112), new Vector2(300, 68));
            _tabWorkers.onClick.AddListener(() => ShowTab(false));
            _tabPlayer = UIKit.CandyButton(panelFace.transform, "TabPlayer", UIKit.Grey, UIKit.GreyDark, "PLAYER", null, 32);
            ((RectTransform)_tabPlayer.transform).Place(new Vector2(.5f, 1f), new Vector2(160, -112), new Vector2(300, 68));
            _tabPlayer.onClick.AddListener(() => ShowTab(true));
            _workersTab = UIKit.Rect("WorkersTab", panelFace.transform).Stretch();
            _playerTab = UIKit.Rect("PlayerTab", panelFace.transform).Stretch();
            var face = _workersTab.gameObject.AddComponent<Image>(); face.color = new Color(0, 0, 0, 0); face.raycastTarget = false;

            var close = UIKit.CloseButton(_card, 112);
            ((RectTransform)close.transform).Place(new Vector2(1, 1), new Vector2(-24, -24), new Vector2(112, 112));
            close.onClick.AddListener(Close);

            // showcase: our worker, rays + sparkles (Crop to Craft style), team strip at its bottom
            var show = UIKit.Showcase(face.transform);
            show.anchorMin = new Vector2(.5f, 1); show.anchorMax = new Vector2(.5f, 1); show.pivot = new Vector2(.5f, 1);
            show.anchoredPosition = new Vector2(0, -160); show.sizeDelta = new Vector2(900, 330);
            var portrait = Resources.Load<Sprite>("NewUI/Portraits/Worker");
            if (portrait)
            {
                var pi = UIKit.Img(show, "Worker", portrait, Color.white);
                pi.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(0, 6), new Vector2(290, 290)); pi.preserveAspect = true;
            }
            var team = UIKit.Rect("Team", show).Place(new Vector2(.5f, 0f), new Vector2(0, 44), new Vector2(860, 70));
            _teamText = UIKit.Label(team, "TEAM 0/3", 44, UIKit.TextDark, TextAnchor.MiddleLeft, false);
            _teamText.rectTransform.Stretch(10, 400, 0, 0);
            var dots = UIKit.Rect("Dots", team);
            dots.anchorMin = new Vector2(1, 0); dots.anchorMax = new Vector2(1, 1); dots.pivot = new Vector2(1, .5f);
            dots.sizeDelta = new Vector2(380, 0); dots.anchoredPosition = new Vector2(-10, 0);
            var hl = dots.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleRight; hl.spacing = 14; hl.childControlWidth = false; hl.childControlHeight = false;
            _teamDots.Clear();
            for (int i = 0; i < Mathf.Max(1, _hire.MaxWorkers); i++)
            {
                var d = UIKit.Img(dots, "Dot", UIKit.Circle, UIKit.CreamDark);
                d.rectTransform.sizeDelta = new Vector2(64, 64);
                var icon = OldIcon(Field<Button>(_hire, "hiringButton"));
                if (icon) UIKit.Img(d.transform, "Icon", icon, new Color(1, 1, 1, .9f)).rectTransform.Stretch(12, 12, 10, 10);
                _teamDots.Add(d);
            }

            // rows
            _hireRow = MakeRow(face.transform, -510, "HIRE WORKER", "Restocks your shelves",
                Field<Button>(_hire, "hiringButton"), Field<Button>(_hire, "gemButton"),
                Field<Text>(_hire, "priceText"), Field<Text>(_hire, "gemButtonText"), 0);
            _speedRow = MakeRow(face.transform, -935, "WORKER SPEED", "Workers walk faster",
                Field<Button>(_ai, "speedUpgradeButton"), Field<Button>(_ai, "speedUpgradeGemButton"),
                Field<Text>(_ai, "speedPriceText"), Field<Text>(_ai, "speedGemText"), ListCount(_ai, "speedUpgrades"));
            _capRow = MakeRow(face.transform, -1240, "WORKER CAPACITY", "Workers carry more",
                Field<Button>(_ai, "capacityUpgradeButton"), Field<Button>(_ai, "capacityUpgradeGemButton"),
                Field<Text>(_ai, "capacityPriceText"), Field<Text>(_ai, "capacityGemText"), ListCount(_ai, "capacityUpgrades"));

            // free trial strip inside the hire row
            var trial = UIKit.Block(_hireRow.root, "Trial", UIKit.Hex("E3F3FF"), UIKit.Hex("A9CCEA"), 6f);
            var trt = (RectTransform)trial.transform.parent;
            trt.anchorMin = new Vector2(0, 0); trt.anchorMax = new Vector2(1, 0); trt.pivot = new Vector2(.5f, 0);
            trt.offsetMin = new Vector2(18, 16); trt.offsetMax = new Vector2(-18, 16); trt.sizeDelta = new Vector2(trt.sizeDelta.x, 104);
            _trialText = UIKit.Label(trial.transform, "TRY A WORKER FREE", 34, UIKit.BlueDark, TextAnchor.MiddleLeft, false);
            _trialText.rectTransform.Stretch(22, 470, 0, 0);
            _try2 = UIKit.CandyButton(trial.transform, "Try2", UIKit.Blue, UIKit.BlueDark, "2 MIN", UIKit.AdIcon, 36);
            ((RectTransform)_try2.transform).Place(new Vector2(1, .5f), new Vector2(-340, 2), new Vector2(210, 84));
            _try2.onClick.AddListener(() => WatchForTrial(false));
            _try5 = UIKit.CandyButton(trial.transform, "Try5", UIKit.Purple, UIKit.PurpleDark, "5 MIN", UIKit.AdIcon, 36);
            ((RectTransform)_try5.transform).Place(new Vector2(1, .5f), new Vector2(-118, 2), new Vector2(210, 84));
            _try5.onClick.AddListener(() => WatchForTrial(true));
            _try5Label = _try5.GetLabel();

            BuildPlayerTab();
            ShowTab(_showPlayer);
            AddPlayerTabHint();
        }

        // [PlayerTab] until the player has opened the PLAYER tab once: bouncing red "NEW" badge and a pulsing
        // tab, so they find the speed / stack upgrades
        const string PlayerTabSeenKey = "NF_PlayerTabSeen";
        private RectTransform _tabHint;
        private Tween _tabPulse;

        private void AddPlayerTabHint()
        {
            if (!_pl || PlayerPrefs.GetInt(PlayerTabSeenKey, 0) == 1) return;
            var tab = (RectTransform)_tabPlayer.transform;
            _tabHint = UIKit.Rect("Hint", tab).Stretch();
            var badge = UIKit.Block(_tabHint, "New", UIKit.Red, UIKit.RedDark, 5f);
            ((RectTransform)badge.transform.parent).Place(new Vector2(1, 1), new Vector2(-6, 2), new Vector2(104, 50));
            badge.transform.parent.localRotation = Quaternion.Euler(0, 0, -10);
            UIKit.Label(badge.transform, "NEW", 30, Color.white).rectTransform.Stretch(0, 0, 0, 3);
            var bt = badge.transform.parent;
            DOTween.Sequence().SetUpdate(true).SetLoops(-1).SetLink(bt.gameObject)
                .Append(bt.DOLocalMoveY(bt.localPosition.y + 12, .22f).SetEase(Ease.OutQuad))
                .Append(bt.DOLocalMoveY(bt.localPosition.y, .22f).SetEase(Ease.InQuad))
                .AppendInterval(.6f);
            _tabPulse = UIKit.Pulse(tab, 1.08f, .45f);
        }

        private void ClearPlayerTabHint()
        {
            PlayerPrefs.SetInt(PlayerTabSeenKey, 1);
            if (_tabPulse != null) { _tabPulse.Kill(); _tabPulse = null; }
            if (_tabHint) Destroy(_tabHint.gameObject);
            _tabHint = null;
        }

        private void BuildPlayerTab()
        {
            _plSpeedRow = _plCapRow = null;
            if (!_pl) return;
            var show = UIKit.Showcase(_playerTab);
            show.anchorMin = new Vector2(.5f, 1); show.anchorMax = new Vector2(.5f, 1); show.pivot = new Vector2(.5f, 1);
            show.anchoredPosition = new Vector2(0, -160); show.sizeDelta = new Vector2(900, 420);
            var portrait = Resources.Load<Sprite>("NewUI/Portraits/Player");
            if (portrait)
            {
                var pi = UIKit.Img(show, "Player", portrait, Color.white);
                pi.rectTransform.Place(new Vector2(.5f, .5f), new Vector2(0, 0), new Vector2(380, 380)); pi.preserveAspect = true;
            }
            var cap = UIKit.Label(show, "YOU", 44, UIKit.TextDark, TextAnchor.MiddleLeft, false);
            cap.rectTransform.Place(new Vector2(0, 0), new Vector2(170, 44), new Vector2(300, 60));
            _plSpeedRow = MakeRow(_playerTab, -610, "MOVE SPEED", "Walk and run faster",
                Field<Button>(_pl, "speedUpgradeButton"), Field<Button>(_pl, "speedUpgradeGemButton"),
                Field<Text>(_pl, "speedPriceText"), Field<Text>(_pl, "speedGemText"), ListCount(_pl, "speedUpgrades"));
            _plCapRow = MakeRow(_playerTab, -920, "STACK CAPACITY", "Carry more items at once",
                Field<Button>(_pl, "capacityUpgradeButton"), Field<Button>(_pl, "capacityUpgradeGemButton"),
                Field<Text>(_pl, "capacityPriceText"), Field<Text>(_pl, "capacityGemText"), ListCount(_pl, "capacityUpgrades"));
        }

        private void ShowTab(bool player)
        {
            if (player && !_pl) player = false;
            if (player) ClearPlayerTabHint();
            _showPlayer = player;
            _workersTab.gameObject.SetActive(!player);
            _playerTab.gameObject.SetActive(player);
            PaintTab(_tabWorkers, !player);
            PaintTab(_tabPlayer, player);
            if (_ribbonText) _ribbonText.text = player ? "PLAYER" : "WORKERS";
            _tabWorkers.transform.SetAsLastSibling(); _tabPlayer.transform.SetAsLastSibling();
            Refresh();
        }

        static void PaintTab(Button b, bool on)
        {
            Paint(b, on ? UIKit.Blue : UIKit.Grey, on ? UIKit.BlueDark : UIKit.GreyDark);
            b.transform.localScale = Vector3.one * (on ? 1f : .94f);
        }

        private Row MakeRow(Transform parent, float y, string title, string desc, Button oldCash, Button oldGem, Text oldCashText, Text oldGemText, int maxLevel)
        {
            var r = new Row { oldCash = oldCash, oldGem = oldGem, oldCashText = oldCashText, oldGemText = oldGemText };
            bool isHire = maxLevel == 0;
            var face = UIKit.Block(parent, title, UIKit.RowBlue, UIKit.RowEdge, 8f);
            r.root = (RectTransform)face.transform.parent;
            r.root.anchorMin = r.root.anchorMax = new Vector2(.5f, 1f);
            r.root.pivot = new Vector2(.5f, 1f);
            r.root.anchoredPosition = new Vector2(0, y);
            r.root.sizeDelta = new Vector2(900, isHire ? 400 : 280);

            var top = isHire ? 0f : 0f;
            var tile = UIKit.Img(face.transform, "Tile", UIKit.Rounded, Color.white);
            tile.rectTransform.Place(new Vector2(0, 1), new Vector2(118, -132), new Vector2(180, 180));
            var icon = OldIcon(oldCash);
            if (icon) UIKit.Img(tile.transform, "Icon", icon, Color.white).rectTransform.Stretch(26, 26, 26, 26);

            var t = UIKit.Label(face.transform, title, 46, UIKit.Brown, TextAnchor.UpperLeft, false);
            t.rectTransform.anchorMin = new Vector2(0, 1); t.rectTransform.anchorMax = new Vector2(1, 1); t.rectTransform.pivot = new Vector2(0, 1);
            t.rectTransform.offsetMin = new Vector2(230, -94); t.rectTransform.offsetMax = new Vector2(-280, -30 - top);
            t.verticalOverflow = VerticalWrapMode.Truncate; t.resizeTextForBestFit = true; t.resizeTextMaxSize = 46; t.resizeTextMinSize = 22; // one line, shrinks to fit
            var d = UIKit.Label(face.transform, desc, 32, UIKit.BrownSoft, TextAnchor.UpperLeft, false);
            d.rectTransform.anchorMin = new Vector2(0, 1); d.rectTransform.anchorMax = new Vector2(1, 1); d.rectTransform.pivot = new Vector2(0, 1);
            d.rectTransform.offsetMin = new Vector2(230, -150); d.rectTransform.offsetMax = new Vector2(-280, -96);

            // level pips (upgrades) or worker count (hire)
            r.pips = UIKit.Rect("Pips", face.transform);
            r.pips.anchorMin = r.pips.anchorMax = new Vector2(0, 1); r.pips.pivot = new Vector2(0, .5f);
            r.pips.anchoredPosition = new Vector2(340, -190); r.pips.sizeDelta = new Vector2(400, 34);
            var pl = r.pips.gameObject.AddComponent<HorizontalLayoutGroup>();
            pl.spacing = 8; pl.childControlWidth = false; pl.childControlHeight = false; pl.childAlignment = TextAnchor.MiddleLeft;
            for (int i = 0; i < maxLevel; i++)
            {
                var p = UIKit.Img(r.pips, "Pip", UIKit.Rounded, PipEmpty);
                p.rectTransform.sizeDelta = new Vector2(Mathf.Min(44f, (200f - 8f * (maxLevel - 1)) / maxLevel), 26);
            }
            r.level = UIKit.Label(face.transform, "", 30, UIKit.BrownSoft, TextAnchor.MiddleLeft, false);
            r.level.rectTransform.anchorMin = r.level.rectTransform.anchorMax = new Vector2(0, 1);
            r.level.rectTransform.pivot = new Vector2(0, .5f);
            r.level.rectTransform.anchoredPosition = new Vector2(230, -190);
            r.level.rectTransform.sizeDelta = new Vector2(maxLevel > 0 ? 105 : 400, 40);

            // buy buttons
            r.cash = UIKit.CandyButton(face.transform, "Cash", UIKit.Green, UIKit.GreenDark, "0", UIKit.CashIcon, 40);
            ((RectTransform)r.cash.transform).Place(new Vector2(1, 1), new Vector2(-142, -80), new Vector2(250, 104));
            r.cash.onClick.AddListener(() => PressBuy(r, true));
            r.cashText = r.cash.GetLabel();
            r.gem = UIKit.CandyButton(face.transform, "Gem", UIKit.Gold, UIKit.GoldDark, "0", UIKit.GemIcon, 40);
            ((RectTransform)r.gem.transform).Place(new Vector2(1, 1), new Vector2(-142, -196), new Vector2(250, 104));
            r.gem.onClick.AddListener(() => PressBuy(r, false));
            r.gemText = r.gem.GetLabel();

            var max = UIKit.Block(face.transform, "Max", UIKit.Gold, UIKit.GoldDark, 8f);
            ((RectTransform)max.transform.parent).Place(new Vector2(1, 1), new Vector2(-142, -138), new Vector2(250, 120));
            UIKit.Label(max.transform, "MAX", 56, Color.white).rectTransform.Stretch(0, 0, 4, 10);
            r.max = max.transform.parent.gameObject;
            return r;
        }

        static readonly Color PipEmpty = new Color(0.86f, 0.79f, 0.66f);

        // [Store] not enough cash / gems for this price -> open the store instead
        private void PressBuy(Row r, bool cash)
        {
            var eco = EconomyManager.Instance;
            var label = cash ? r.cashText : r.gemText;
            float cost = label ? UIKit.ParseAmount(label.text) : 0;
            if (eco && cost > 0 && !(cash ? eco.PlayerHasCash(cost) : eco.PlayerHasGems(Mathf.CeilToInt(cost))))
            {
                StorePanel.OpenStore();
                return;
            }
            Press(cash ? r.oldCash : r.oldGem);
        }

        private void Press(Button old)
        {
            if (!old) return;
            old.onClick.Invoke();
            Refresh();
        }

        private float _waitT;

        private void Update()
        {
            if (_waitingAd)
            {
                _waitT += Time.unscaledDeltaTime;
                if (_waitT > 2f && Time.timeScale > 0f) _waitingAd = false; // video skipped without a callback
            }
            if (!_root) return;
            _refresh -= Time.unscaledDeltaTime;
            if (_refresh <= 0) { _refresh = .25f; Refresh(); }
        }

        private void Refresh()
        {
            if (!_root || !_hire) return;

            int hired = _hire.HiredCount, maxW = _hire.MaxWorkers;
            bool trial = _hire.TempHireActive;
            _teamText.text = "TEAM " + Mathf.Min(hired, maxW) + "/" + maxW;
            for (int i = 0; i < _teamDots.Count; i++)
            {
                bool on = i < hired, tr = trial && i == hired;
                _teamDots[i].color = on ? UIKit.Green : tr ? UIKit.Blue : UIKit.CreamDark;
            }

            Mirror(_hireRow, _hire.IsMaxed, -1, -1);
            Mirror(_speedRow, false, IdleChefGameData.GetInt("Speed" + _ai.playerType), ListCount(_ai, "speedUpgrades"));
            Mirror(_capRow, false, IdleChefGameData.GetInt("Capacity" + _ai.playerType), ListCount(_ai, "capacityUpgrades"));
            if (_pl && _plSpeedRow != null)
            {
                Mirror(_plSpeedRow, false, IdleChefGameData.GetInt("Speed" + _pl.playerType), ListCount(_pl, "speedUpgrades"));
                Mirror(_plCapRow, false, IdleChefGameData.GetInt("Capacity" + _pl.playerType), ListCount(_pl, "capacityUpgrades"));
            }
            _hireRow.level.text = _hire.IsMaxed ? "All workers hired" : "Worker " + (hired + 1) + " of " + maxW;

            // free trial strip
            bool hasShelves = TheGameManager.Instance && TheGameManager.Instance.ItemRacks.Count > 0;
            bool canTry = !_hire.IsMaxed && !_waitingAd && hasShelves;
            _try2.interactable = canTry;
            _try5.interactable = canTry;
            _try2.gameObject.SetActive(!_hire.IsMaxed);
            _try5.gameObject.SetActive(!_hire.IsMaxed);
            var l2 = _try2.GetLabel();
            if (trial)
            {
                int s = Mathf.CeilToInt(_hire.TempRemaining);
                _trialText.text = "TRIAL  " + s / 60 + ":" + (s % 60).ToString("00") + " LEFT";
                if (l2) l2.text = "+2 MIN";
                if (_try5Label) _try5Label.text = _longAdsWatched > 0 ? "+5 MIN " + _longAdsWatched + "/2" : "+5 MIN";
            }
            else
            {
                _trialText.text = _hire.IsMaxed ? "YOUR TEAM IS COMPLETE" : "TRY A WORKER FREE";
                if (l2) l2.text = "2 MIN";
                if (_try5Label) _try5Label.text = _longAdsWatched > 0 ? "5 MIN " + _longAdsWatched + "/2" : "5 MIN";
            }
        }

        private void Mirror(Row r, bool maxed, int level, int maxLevel)
        {
            if (maxLevel > 0) maxed = level >= maxLevel;
            r.max.SetActive(maxed);
            r.cash.gameObject.SetActive(!maxed);
            r.gem.gameObject.SetActive(!maxed);
            if (!maxed)
            {
                if (r.oldCashText) r.cashText.text = r.oldCashText.text.Replace("$", "");
                if (r.oldGemText) r.gemText.text = r.oldGemText.text;
                r.cash.interactable = !r.oldCash || r.oldCash.interactable;
                r.gem.interactable = !r.oldGem || r.oldGem.interactable;
                // [Gems] gold when the player has enough gems, grey only when they can't afford it
                int cost;
                bool canGem = int.TryParse(r.gemText.text.Trim(), out cost) && EconomyManager.Instance && EconomyManager.Instance.PlayerHasGems(cost);
                Paint(r.gem, canGem ? UIKit.Gold : UIKit.Grey, canGem ? UIKit.GoldDark : UIKit.GreyDark);
            }
            if (maxLevel > 0)
            {
                for (int i = 0; i < r.pips.childCount; i++)
                    r.pips.GetChild(i).GetComponent<Image>().color = i < level ? UIKit.Gold : PipEmpty;
                r.level.text = maxed ? "MAX" : "Lv " + (level + 1);
            }
        }

        static void Paint(Button b, Color face, Color lip)
        {
            var f = b.transform.Find("Body/Face")?.GetComponent<Image>();
            var l = b.transform.Find("Body/Lip")?.GetComponent<Image>();
            if (f) f.color = face;
            if (l) l.color = lip;
        }

        private void WatchForTrial(bool longTrialWanted)
        {
            if (_waitingAd || _hire.IsMaxed || !AdsManager.Instance) return;
            _waitingAd = true;
            _waitT = 0;
            AdsManager.Instance.ShowRewardAd(_ =>
                {
                    _waitingAd = false;
                    UIKit.ResumeGameAfterRewarded();
                    if (longTrialWanted)
                    {
                        _longAdsWatched++;
                        if (_longAdsWatched < 2) { Refresh(); return; }
                        _longAdsWatched = 0;
                    }
                    if (_hire.StartTempHire(longTrialWanted ? longTrial : shortTrial))
                        IdleChefEventController.PlayAlarm?.Invoke(longTrialWanted ? "Worker joined for 5 minutes!" : "Worker joined for 2 minutes!");
                    Refresh();
                },
                _ => { _waitingAd = false; },
                _ => { _waitingAd = false; IdleChefEventController.PlayAlarm?.Invoke("No video available right now"); });
        }

        private void Close()
        {
            gameObject.SetActive(false); // same as the old close button
        }
    }
}
