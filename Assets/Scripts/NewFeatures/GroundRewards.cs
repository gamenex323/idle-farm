using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace IdleChef
{
    // [Pickups] Crop to Craft style rewards lying on the floor: cash briefcase, skateboard (speed) and
    // max capacity. One at a time, near the player, glowing. Walking onto one opens a popup: take it for free
    // with a rewarded video, or pay a few gems. Boosters then show their own HUD button with the timer running
    // (the old "watch ad" booster buttons no longer pop up by themselves, see GameplayTweaks).
    public class GroundRewardSpawner : MonoBehaviour
    {
        public enum Kind { CashBriefcase, Skateboard, Capacity }

        [Header("Models (placed on the ground)")]
        [SerializeField] private GameObject briefcasePrefab;
        [SerializeField] private GameObject skateboardPrefab; // empty = copy of the player's hoverboard
        [SerializeField] private GameObject capacityPrefab;

        [Header("Popup icons (optional)")]
        [SerializeField] private Sprite briefcaseIcon;
        [SerializeField] private Sprite boardIcon;
        [SerializeField] private Sprite capacityIcon;

        [Header("Glow / effects")]
        [SerializeField] private GameObject glowFx;      // looping effect under the pickup
        [SerializeField] private GameObject collectFx;   // one-shot effect when collected

        [Header("Timing")]
        [SerializeField] private float firstDelay = 40f;
        [SerializeField] private float interval = 55f;
        [SerializeField] private float lifetime = 35f;

        [Header("Placement")]
        [SerializeField] private float minDistance = 5f;
        [SerializeField] private float maxDistance = 9f;

        [Header("Rewards")]
        [SerializeField] private float boardSeconds = 60f;     // booster buttons run 60 s
        [SerializeField] private float cashPerItemPrice = 12f; // cash reward = sum of shelf item prices x this
        [SerializeField] private float minCash = 100f;
        [SerializeField] private int gemPrice = 3;

        private float _timer;
        private int _spawnCount;
        private GroundRewardPickup _current;

        public static GroundRewardSpawner Instance;

        private void Awake()
        {
            Instance = this;
            _timer = interval - firstDelay;
        }

        private float _awayTime;

        private void Update()
        {
            if (_current) { KeepNearPlayer(); return; }
            if (!ABTestConfig.PowerUpsEnabled) return; // Remote Config "powerUps"
            if (UIReskin.AnyPanelOpen()) return;

            _timer += Time.deltaTime;
            if (_timer < interval) return;

            var kind = (Kind)(_spawnCount % 3);
            var joy = MainPlayer.Instance ? MainPlayer.Instance.GetComponent<JoyStickController>() : null;
            if (kind == Kind.Skateboard && joy && joy.SpeedBoosted) kind = Kind.CashBriefcase;
            if (kind == Kind.Capacity && TheGameManager.Instance && TheGameManager.Instance.ItemRacks.Count == 0) kind = Kind.Skateboard;

            if (TryFindSpot(out var pos))
            {
                _current = Spawn(kind, pos);
                _spawnCount++;
            }
            _timer = 0;
        }

        // [Pickups] if the player walks away (far or off screen for a few seconds), the pickup moves to a free
        // spot near the player again, so the offer isn't lost
        void KeepNearPlayer()
        {
            if (!MainPlayer.Instance || _current.Busy) { _awayTime = 0; return; }
            var cam = Camera.main;
            var p = _current.transform.position;
            bool far = Vector3.Distance(p, MainPlayer.Instance.transform.position) > maxDistance + 5f;
            bool offScreen = false;
            if (cam)
            {
                var vp = cam.WorldToViewportPoint(p);
                offScreen = vp.z < 0 || vp.x < 0 || vp.x > 1 || vp.y < 0 || vp.y > 1;
            }
            _awayTime = far || offScreen ? _awayTime + Time.deltaTime : 0;
            if (_awayTime < 3f) return;
            _awayTime = 0;
            if (TryFindSpot(out var pos)) _current.MoveTo(pos);
        }

        private bool TryFindSpot(out Vector3 pos)
        {
            pos = default;
            if (!MainPlayer.Instance) return false;
            var center = MainPlayer.Instance.transform.position;
            for (int i = 0; i < 30; i++)
            {
                var dir = Random.insideUnitCircle.normalized * Random.Range(minDistance, maxDistance);
                var p = center + new Vector3(dir.x, 0, dir.y);
                if (!NavMesh.SamplePosition(p, out var hit, 1.5f, NavMesh.AllAreas)) continue;
                var cam = Camera.main;
                if (cam)
                {
                    var vp = cam.WorldToViewportPoint(hit.position);
                    if (vp.z < 0 || vp.x < .12f || vp.x > .88f || vp.y < .2f || vp.y > .8f) continue;
                }
                if (!InPlayArea(center, hit.position)) continue;
                if (OnWorkSpot(hit.position)) continue;
                pos = hit.position;
                return true;
            }
            return false;
        }

        // [Pickups] open floor the player can walk straight to: nothing solid between player and spot (so never
        // behind a counter / kitchen / shelf) and no solid object on the spot itself
        static bool InPlayArea(Vector3 from, Vector3 to)
        {
            var a = from + Vector3.up * .6f;
            var b = to + Vector3.up * .6f;
            foreach (var h in Physics.RaycastAll(a, (b - a).normalized, Vector3.Distance(a, b), ~0, QueryTriggerInteraction.Ignore))
                if (!IsActor(h.collider)) return false;
            foreach (var c in Physics.OverlapSphere(to + Vector3.up * 1.4f, .9f, ~0, QueryTriggerInteraction.Ignore))
                if (!IsActor(c)) return false;
            return true;
        }

        // [Pickups] never on a spot where someone works: interaction zones (triggers), pick / drop points of racks,
        // kitchens and tables, customer standing points, the cash-counter queue, or in / next to the crops
        // each busy spot: x, z = position on the floor, w = keep-away radius
        static readonly System.Collections.Generic.List<Vector4> _busy = new System.Collections.Generic.List<Vector4>();
        static float _busyAt = -99f;

        static bool OnWorkSpot(Vector3 p)
        {
            foreach (var c in Physics.OverlapSphere(p + Vector3.up * .5f, 1.2f, ~0, QueryTriggerInteraction.Collide))
            {
                if (!c.isTrigger || IsActor(c) || c.GetComponentInParent<GroundRewardPickup>()) continue;
                var e = c.bounds.extents;
                if (e.x > 6f || e.z > 6f) continue; // big area / room triggers are not work spots
                return true;
            }
            if (Time.time - _busyAt > 5f) CollectBusySpots();
            foreach (var b in _busy)
            {
                float dx = p.x - b.x, dz = p.z - b.z;
                if (dx * dx + dz * dz < b.w * b.w) return true;
            }
            return false;
        }

        static void AddBusy(Vector3 at, float radius) { _busy.Add(new Vector4(at.x, 0, at.z, radius)); }

        static void CollectBusySpots()
        {
            _busyAt = Time.time;
            _busy.Clear();
            foreach (var s in FindObjectsByType<StackHandler>(FindObjectsSortMode.None))
            {
                if (!s || s.GetComponentInParent<NavMeshAgent>() || s.GetComponentInParent<MainPlayer>()) continue;
                AddBusy(s.transform.position, 1.6f);
            }
            foreach (var sp in FindObjectsByType<CustomerRackStandingPoint>(FindObjectsSortMode.None)) AddBusy(sp.transform.position, 1.4f);
            foreach (var cc in FindObjectsByType<InGameCashCounter>(FindObjectsSortMode.None))
            {
                AddBusy(cc.transform.position, 2f);
                for (int i = 0; i < 6; i++) AddBusy(cc.GetQueuePosition(i), 1.2f);
            }
            foreach (var pl in FindObjectsByType<Plant>(FindObjectsSortMode.None)) AddBusy(pl.transform.position, 1.8f);
        }

        static bool IsActor(Collider c)
        {
            if (c.CompareTag("Player")) return true;
            if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) return true; // moving characters
            return c.GetComponentInParent<UnityEngine.AI.NavMeshAgent>() || c.GetComponentInParent<MainPlayer>();
        }

        private GroundRewardPickup Spawn(Kind kind, Vector3 pos)
        {
            var root = new GameObject("Pickup_" + kind);
            root.transform.position = pos;

            GameObject model = null;
            switch (kind)
            {
                case Kind.CashBriefcase:
                    if (briefcasePrefab) model = Instantiate(briefcasePrefab, root.transform);
                    break;
                case Kind.Capacity:
                    if (capacityPrefab) model = Instantiate(capacityPrefab, root.transform);
                    break;
                case Kind.Skateboard:
                    if (skateboardPrefab) model = Instantiate(skateboardPrefab, root.transform);
                    else
                    {
                        var joy = MainPlayer.Instance ? MainPlayer.Instance.GetComponent<JoyStickController>() : null;
                        if (joy && joy.HoverBoard)
                        {
                            model = Instantiate(joy.HoverBoard.gameObject, root.transform);
                            model.SetActive(true);
                            model.transform.localScale = joy.HoverBoard.lossyScale * 2f;
                        }
                    }
                    break;
            }
            if (model)
            {
                model.transform.localPosition = new Vector3(0, .45f, 0);
                model.transform.localRotation = Quaternion.identity;
                foreach (var c in model.GetComponentsInChildren<Collider>()) Destroy(c);
            }

            if (glowFx)
            {
                var fx = Instantiate(glowFx, root.transform);
                fx.transform.localPosition = new Vector3(0, .02f, 0);
                Tint(fx, KindColor(kind));
                var disk = fx.transform.Find("Disk");
                if (disk) disk.DOScale(disk.localScale * 1.15f, .7f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
            }

            // [Pickups] C2C style: white dashed ring on the floor, and for cash a floating "$X" tag
            WorldTag.AddRing(root.transform);
            if (kind == Kind.CashBriefcase) WorldTag.AddLabel(root.transform, "$" + UIKit.Short(CashReward()));

            var col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 1.1f;
            col.center = new Vector3(0, .6f, 0);
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            var pickup = root.AddComponent<GroundRewardPickup>();
            pickup.Init(this, kind, model ? model.transform : null, lifetime);
            return pickup;
        }

        // [Pickups] effect colour per reward: cash = gold, speed = cyan, capacity = magenta
        public static Color KindColor(Kind k)
        {
            switch (k)
            {
                case Kind.CashBriefcase: return new Color(1f, .82f, .2f);
                case Kind.Skateboard: return new Color(.25f, .9f, 1f);
                default: return new Color(1f, .4f, .95f);
            }
        }

        static void Tint(GameObject fx, Color c)
        {
            // own material copies so each pickup has its own colour (ring, beams and sparkles)
            foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                var a0 = main.startColor.color.a;
                main.startColor = new Color(1, 1, 1, a0);
            }
            foreach (var r in fx.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.materials;
                foreach (var m in mats)
                {
                    if (!m) continue;
                    float a = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").a : (m.HasProperty("_Color") ? m.GetColor("_Color").a : 1f);
                    var sparkle = r.name.Contains("Sparkle");
                    var col = sparkle ? Color.Lerp(c, Color.white, .45f) : c;
                    col.a = a;
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                    if (m.HasProperty("_Color")) m.SetColor("_Color", col);
                }
                r.materials = mats;
            }
        }

        public float CashReward()
        {
            float sum = 0;
            if (TheGameManager.Instance)
                foreach (var r in TheGameManager.Instance.ItemRacks)
                    if (r) sum += DataFileHandler.GetItemPrice(r.stackItemNames.ToString());
            float v = Mathf.Max(ABTestConfig.Price(minCash), sum * cashPerItemPrice);
            return ABTestConfig.LowEconomy ? Mathf.Round(v / 5f) * 5f : Mathf.Round(v / 10f) * 10f;
        }

        public int GemPrice => gemPrice;
        public float BoardSeconds => boardSeconds;

        static Sprite Res(string n)
        {
            var sp = Resources.Load<Sprite>("NewUI/Pickups/" + n);
            return sp ? sp : null;
        }

        public Sprite Icon(Kind k)
        {
            switch (k)
            {
                // v8: pictures of the new 3D pickups (open cash case, fruit crates) when present
                case Kind.CashBriefcase: return Res("CashCase") ?? (briefcaseIcon ? briefcaseIcon : UIKit.CashIcon);
                case Kind.Skateboard: return boardIcon;
                default: return Res("StackCrates") ?? capacityIcon;
            }
        }

        public void Grant(GroundRewardPickup p, bool viaAd)
        {
            if (collectFx)
            {
                var fx = Instantiate(collectFx, p.transform.position + Vector3.up * .5f, Quaternion.identity);
                Destroy(fx, 4f);
            }

            switch (p.kind)
            {
                case Kind.CashBriefcase:
                    var amount = CashReward();
                    var anchor = UIKit.Rect("RewardFrom", UIKit.Root);
                    anchor.anchorMin = anchor.anchorMax = new Vector2(.5f, .5f);
                    anchor.sizeDelta = Vector2.one;
                    CashTweener.Instance.SpawnCash(anchor, () => Destroy(anchor.gameObject), amount);
                    GameProgressTrackingEvents.Instance?.LogProgressionEvent(viaAd ? "RV_Pickup_Cash" : "Gems_Pickup_Cash", amount, EconomyManager.Instance.GameEconomy);
                    break;
                case Kind.Skateboard:
                    if (!GameplayTweaks.RunBooster(GameEnums.Boosters.Speed))
                    {
                        IdleChefEventController.OnSpeedBooster?.Invoke();
                        DOVirtual.DelayedCall(boardSeconds, () => IdleChefEventController.OnSpeedBoosterComplete?.Invoke());
                    }
                    GameProgressTrackingEvents.Instance?.LogProgressionEvent(viaAd ? "RV_Pickup_Speed" : "Gems_Pickup_Speed", boardSeconds, EconomyManager.Instance.GameEconomy);
                    break;
                case Kind.Capacity:
                    if (!GameplayTweaks.RunBooster(GameEnums.Boosters.Capacity))
                    {
                        IdleChefEventController.OnStackBooster?.Invoke();
                        DOVirtual.DelayedCall(boardSeconds, () => IdleChefEventController.OnStackBoosterComplete?.Invoke());
                    }
                    GameProgressTrackingEvents.Instance?.LogProgressionEvent(viaAd ? "RV_Pickup_Capacity" : "Gems_Pickup_Capacity", boardSeconds, EconomyManager.Instance.GameEconomy);
                    break;
            }
            if (p.kind == Kind.CashBriefcase) IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.UsePowerUp, 1);
            if (viaAd) UIKit.ResumeGameAfterRewarded();
        }

        public void Cleared(GroundRewardPickup p)
        {
            if (_current == p) { _current = null; _timer = 0; }
        }
    }

    public class GroundRewardPickup : MonoBehaviour
    {
        public GroundRewardSpawner.Kind kind;
        private GroundRewardSpawner _spawner;
        private Transform _model;
        private float _life;
        private bool _popupOpen, _done;
        private bool _waitInside; // [Panels] the player stepped on it while another panel was open

        public bool Busy => _popupOpen || _done;

        // pop out, move to the new spot, pop back in (and a bit more time to reach it)
        public void MoveTo(Vector3 pos)
        {
            if (Busy) return;
            transform.DOKill();
            transform.DOScale(0f, .25f).SetEase(Ease.InBack).OnComplete(() =>
            {
                transform.position = pos;
                transform.DOScale(1f, .45f).SetEase(Ease.OutBack);
            });
            _life = Mathf.Max(_life, 15f);
            if (_model) _model.gameObject.SetActive(true);
        }

        public void Init(GroundRewardSpawner s, GroundRewardSpawner.Kind k, Transform model, float life)
        {
            _spawner = s; kind = k; _model = model; _life = life;
            transform.localScale = Vector3.zero;
            transform.DOScale(1f, .5f).SetEase(Ease.OutBack);
            if (_model)
            {
                _model.DOLocalMoveY(.7f, .9f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                if (k == GroundRewardSpawner.Kind.CashBriefcase && Camera.main)
                {
                    // open case: keep the cash facing the camera and sway a little instead of spinning
                    float yaw = Camera.main.transform.eulerAngles.y;
                    _model.rotation = Quaternion.Euler(0, yaw - 22f, 0);
                    _model.DORotate(new Vector3(0, yaw + 22f, 0), 1.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                }
                else
                    _model.DOLocalRotate(new Vector3(0, 360, 0), 4f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear);
            }
        }

        private void Update()
        {
            if (_popupOpen || _done) return;
            _life -= Time.deltaTime;
            if (_life <= 3f && _model) _model.gameObject.SetActive(Mathf.Repeat(_life, .3f) > .12f); // blink before leaving
            if (_life <= 0) Remove();
        }

        // [Panels] still standing on it when the other panel closes -> open it then
        private void OnTriggerStay(Collider other)
        {
            if (_waitInside && !UIReskin.AnyPanelOpen()) OnTriggerEnter(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player")) _waitInside = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_done || _popupOpen || !other.CompareTag("Player")) return;
            if (UIReskin.AnyPanelOpen()) { _waitInside = true; return; } // [Panels] one at a time
            _waitInside = false;
            _popupOpen = true;
            if (_model) _model.gameObject.SetActive(true);
            PickupPopup.Open(this, _spawner, (claimed, viaAd) =>
            {
                _popupOpen = false;
                if (claimed)
                {
                    _spawner.Grant(this, viaAd);
                    Remove();
                }
                else _life = Mathf.Min(_life, 8f); // stays a little longer, then goes
            });
        }

        private void Remove()
        {
            if (_done) return;
            _done = true;
            _spawner.Cleared(this);
            transform.DOKill();
            if (_model) _model.DOKill();
            transform.DOScale(0f, .3f).SetEase(Ease.InBack).OnComplete(() => Destroy(gameObject));
        }

        private void OnDestroy()
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.sharedMaterials) if (m && m.name.EndsWith("(Instance)")) Destroy(m); // tinted copies
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.DOKill();
            transform.DOKill();
            if (_spawner && !_done) _spawner.Cleared(this);
        }
    }

    // Crop to Craft style reward popup: title ribbon, showcase with the item (rays + sparkles), timer tag,
    // what it does, then a gems button and a FREE (video) button
    public class PickupPopup : MonoBehaviour
    {
        private static PickupPopup _open;
        public static bool IsOpen => _open;
        private System.Action<bool, bool> _cb;
        private RectTransform _root, _card;
        private bool _waiting;
        private float _waitT;
        private int _gemPrice;
        private Button _gemBtn;

        public static void Open(GroundRewardPickup p, GroundRewardSpawner s, System.Action<bool, bool> cb)
        {
            if (_open) { cb(false, false); return; }
            _open = new GameObject("PickupPopup").AddComponent<PickupPopup>();
            _open._cb = cb;
            _open.Build(p, s);
        }

        private void Build(GroundRewardPickup p, GroundRewardSpawner s)
        {
            string title, desc;
            switch (p.kind)
            {
                case GroundRewardSpawner.Kind.CashBriefcase: title = "CASH BRIEFCASE"; desc = "+" + UIKit.Short(s.CashReward()) + " CASH"; break;
                case GroundRewardSpawner.Kind.Skateboard: title = "SPEED UP"; desc = "MOVEMENT SPEED\n133%"; break;
                default: title = "MAX CAPACITY"; desc = "CARRY CAPACITY\n200%"; break;
            }
            _gemPrice = s.GemPrice;

            _root = UIKit.Rect("PickupPopup", UIKit.Root).Stretch();
            var dim = _root.gameObject.AddComponent<Image>(); dim.color = UIKit.Dim;
            var cg = _root.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; cg.DOFade(1, .2f).SetUpdate(true);

            _card = UIKit.Rect("Card", _root).Place(new Vector2(.5f, .5f), new Vector2(0, 40), new Vector2(820, 1000));
            var face = UIKit.Panel(_card);
            UIKit.Ribbon(_card, title, false, new Vector2(0, -6), new Vector2(860, 130));

            var close = UIKit.CloseButton(_card, 104);
            ((RectTransform)close.transform).Place(new Vector2(1, 1), new Vector2(-30, -18), new Vector2(104, 104));
            close.onClick.AddListener(() => Close(false, false));

            // showcase with the item
            var show = UIKit.Showcase(face.transform);
            show.anchorMin = new Vector2(0, 1); show.anchorMax = new Vector2(1, 1); show.pivot = new Vector2(.5f, 1);
            show.offsetMin = new Vector2(48, -560); show.offsetMax = new Vector2(-48, -150);
            var icon = s.Icon(p.kind);
            if (icon)
            {
                var img = UIKit.Img(show, "Item", icon, Color.white);
                img.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(330, 330));
                img.transform.DOScale(1.06f, .9f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            }
            if (p.kind != GroundRewardSpawner.Kind.CashBriefcase)
            {
                var tag = UIKit.TimeTag(show, Mathf.RoundToInt(s.BoardSeconds / 60f) + " MIN");
                tag.anchorMin = tag.anchorMax = new Vector2(0, 1); tag.pivot = new Vector2(0, 1);
                tag.anchoredPosition = new Vector2(10, -10); tag.sizeDelta = new Vector2(170, 64);
            }

            var d = UIKit.Label(face.transform, desc, 48, UIKit.TextDark, TextAnchor.MiddleCenter, false);
            d.rectTransform.Place(new Vector2(.5f, 0), new Vector2(0, 300), new Vector2(700, 130));

            // gems (left) and FREE with video (right)
            _gemBtn = UIKit.CandyButton(face.transform, "Gems", UIKit.Grey, UIKit.GreyDark, _gemPrice.ToString(), UIKit.GemIcon, 50);
            ((RectTransform)_gemBtn.transform).Place(new Vector2(.5f, 0), new Vector2(-180, 130), new Vector2(300, 130));
            _gemBtn.onClick.AddListener(PayGems);
            var free = UIKit.CandyButton(face.transform, "Free", UIKit.Green, UIKit.GreenDark, "FREE", UIKit.AdIcon, 52);
            ((RectTransform)free.transform).Place(new Vector2(.5f, 0), new Vector2(180, 130), new Vector2(300, 130));
            free.onClick.AddListener(Claim);
            free.transform.DOScale(1.05f, .6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            _card.gameObject.AddComponent<KillTweensOnDestroy>();

            UIKit.Pop(_card, .7f, .4f);
            UIKit.StaggerPop(new Transform[] { show, d.transform, _gemBtn.transform }, .15f, .07f); // [Anim]
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(false);
            RefreshGemButton();
        }

        void RefreshGemButton()
        {
            bool can = EconomyManager.Instance && EconomyManager.Instance.PlayerHasGems(_gemPrice);
            var face = _gemBtn.transform.Find("Body/Face")?.GetComponent<Image>();
            var lip = _gemBtn.transform.Find("Body/Lip")?.GetComponent<Image>();
            // [Gems] purple when the player has enough gems, grey only when they can't afford it
            if (face) face.color = can ? UIKit.Purple : UIKit.Grey;
            if (lip) lip.color = can ? UIKit.PurpleDark : UIKit.GreyDark;
        }

        private void PayGems()
        {
            if (!EconomyManager.Instance || !EconomyManager.Instance.PlayerHasGems(_gemPrice))
            {
                _gemBtn.transform.DOKill();
                _gemBtn.transform.DOPunchPosition(new Vector3(14, 0, 0), .35f, 10).SetUpdate(true);
                IdleChefEventController.PlayAlarm?.Invoke("Not enough gems");
                return;
            }
            EconomyManager.Instance.RemoveGems(_gemPrice);
            Close(true, false);
        }

        private void Update()
        {
            if (!_waiting) return;
            _waitT += Time.unscaledDeltaTime;
            if (_waitT > 2f && Time.timeScale > 0f) _waiting = false; // video skipped without a callback
        }

        private void Claim()
        {
            if (_waiting || !AdsManager.Instance) return;
            _waiting = true;
            _waitT = 0;
            AdsManager.Instance.ShowRewardAd(_ => Close(true, true), _ => { _waiting = false; }, _ =>
            {
                _waiting = false;
                IdleChefEventController.PlayAlarm?.Invoke("No video available right now");
            });
        }

        private void Close(bool claimed, bool viaAd)
        {
            if (_open == this) _open = null;
            if (MainPlayer.Instance) MainPlayer.Instance.SetPlayerMoveState(true);
            var cb = _cb; _cb = null;
            _card.DOKill();
            _card.DOScale(.7f, .18f).SetEase(Ease.InBack).SetUpdate(true);
            _root.GetComponent<CanvasGroup>().DOFade(0, .18f).SetUpdate(true).OnComplete(() =>
            {
                Destroy(_root.gameObject);
                Destroy(gameObject);
            });
            cb?.Invoke(claimed, viaAd);
        }
    }
}

namespace IdleChef
{
    // [Pickups] light sweep across the briefcase's faces (children named "Shine"), every couple of seconds
    public class BriefcaseShine : MonoBehaviour
    {
        private void Start()
        {
            foreach (Transform t in transform)
            {
                if (!t.name.StartsWith("Shine")) continue;
                var s = t;
                var baseScale = s.localScale;
                s.localPosition = new Vector3(-.4f, s.localPosition.y, s.localPosition.z);
                s.localScale = new Vector3(baseScale.x, 0, baseScale.z);
                var seq = DOTween.Sequence().SetTarget(s);
                seq.AppendInterval(.6f);
                seq.Append(s.DOScaleY(baseScale.y, .12f));
                seq.Join(s.DOLocalMoveX(.4f, .55f).SetEase(Ease.InOutSine));
                seq.Insert(.6f + .43f, s.DOScaleY(0, .12f));
                seq.AppendInterval(1.4f);
                seq.SetLoops(-1);
                seq.OnStepComplete(() => s.localPosition = new Vector3(-.4f, s.localPosition.y, s.localPosition.z));
            }
        }

        private void OnDestroy()
        {
            foreach (Transform t in transform) t.DOKill();
        }
    }

    // [Pickups] world-space UI around a pickup: a slowly turning dashed ring on the floor and a value tag that
    // always faces the camera (UI shader only, so nothing extra to keep in the build)
    public class WorldTag : MonoBehaviour
    {
        static Sprite _ring;
        Camera _cam;

        public static void AddRing(Transform parent)
        {
            var go = new GameObject("DashedRing", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(256, 256);
            rt.localScale = Vector3.one * (2.5f / 256f);
            rt.localPosition = new Vector3(0, .04f, 0);
            rt.localRotation = Quaternion.Euler(90, 0, 0);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var img = UIKit.Img(go.transform, "Ring", Ring(), new Color(1, 1, 1, .9f));
            img.rectTransform.Stretch();
            img.transform.DOLocalRotate(new Vector3(0, 0, -360), 9f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear);
        }

        public static void AddLabel(Transform parent, string text)
        {
            var go = new GameObject("ValueTag", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(360, 120);
            rt.localScale = Vector3.one * (1.5f / 360f);
            rt.localPosition = new Vector3(0, 2.05f, 0);
            var cv = go.GetComponent<Canvas>();
            cv.renderMode = RenderMode.WorldSpace; cv.sortingOrder = 5;
            var lbl = UIKit.Label(go.transform, text, 84, Color.white);
            lbl.rectTransform.Stretch();
            var sh = lbl.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .45f); sh.effectDistance = new Vector2(0, -6);
            go.AddComponent<WorldTag>();
            go.transform.DOLocalMoveY(2.2f, .9f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        }

        void LateUpdate()
        {
            if (!_cam) _cam = Camera.main;
            if (_cam) transform.rotation = _cam.transform.rotation;
        }

        void OnDestroy() { transform.DOKill(); }

        static Sprite Ring()
        {
            if (_ring) return _ring;
            const int n = 256; const float ro = 124f, ri = 112f; const int dashes = 18;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x - c, dy = y - c, d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(ro - d) * Mathf.Clamp01(d - ri);           // ring band, soft edges
                float ang = (Mathf.Atan2(dy, dx) / (2 * Mathf.PI) + 1f) % 1f;
                float ph = (ang * dashes) % 1f;                                     // dash pattern
                a *= Mathf.Clamp01((.62f - ph) * 40f) * Mathf.Clamp01(ph * 40f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply();
            return _ring = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(.5f, .5f));
        }
    }
}
