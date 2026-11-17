using Sirenix.OdinInspector;
using UnityEngine;

namespace IdleChef
{

    using System;
    using System.Collections.Generic;
    using DG.Tweening;
    using UnityEngine.UI;
    using Random = UnityEngine.Random;

    // [RewardFX] Reward collect animation, rebuilt:
    //  1. icons burst out of the source with a pop (OutBack), staggered
    //  2. short hover, then each one flies on a curved path to its counter (cash -> cash counter, gems -> gem counter;
    //     before, gems flew to the cash counter)
    //  3. the counter punches on every hit, a "+amount" label floats up, and the number counts up as cash lands
    //  The public API and serialized fields are unchanged, so every existing caller keeps working.
    public class CashTweener : SingletonBase<CashTweener>
    {

        [SerializeField] private Transform canvas;
        [SerializeField] private Transform endPoint;
        [Tooltip("Gem counter icon. Optional: found automatically from the gems EconomyText when empty.")]
        [SerializeField] private Transform gemsEndPoint;

        [SerializeField] private GameObject cash;
        [SerializeField] private GameObject gems;

        [SerializeField] private List<GameObject> generatedPool = new List<GameObject>();
        [SerializeField] private List<GameObject> generatedGemsPool = new List<GameObject>();

        [SerializeField] private int poolSize;

        [SerializeField] private float radius;

        [Header("Feel")]
        [SerializeField] private float burstRadius = 170f;
        [SerializeField] private float burstTime = .32f;
        [SerializeField] private float flyTime = .6f;
        [SerializeField] private float stagger = .035f;

        private void Start()
        {
            GeneratePool();
        }

        void GeneratePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                generatedPool.Add(MakeItem(cash));
            }

            for (int i = 0; i < poolSize; i++)
            {
               generatedGemsPool.Add(MakeItem(gems));
            }
        }

        GameObject MakeItem(GameObject prefab)
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            return go;
        }

        // free pooled icons; grows the pool if a second reward starts while the first is still flying
        List<GameObject> Take(List<GameObject> pool, GameObject prefab)
        {
            var list = new List<GameObject>(poolSize);
            foreach (var g in pool)
                if (g && !g.activeSelf && list.Count < poolSize) list.Add(g);
            while (list.Count < poolSize)
            {
                var g = MakeItem(prefab);
                pool.Add(g);
                list.Add(g);
            }
            return list;
        }

        Transform GemsTarget()
        {
            if (gemsEndPoint) return gemsEndPoint;
            foreach (var t in FindObjectsByType<EconomyText>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (t.cashType != EconomyText.CashType.Gems) continue;
                // the icon next to the number reads better than the number itself
                var icon = t.transform.parent ? t.transform.parent.GetComponentInChildren<Image>() : null;
                gemsEndPoint = icon ? icon.transform : t.transform;
                return gemsEndPoint;
            }
            return endPoint;
        }

        public void SpawnCash(Transform position, Action successCallBack, float reward)
        {
            var items = Take(generatedPool, cash);
            Play(items, position.position, endPoint, reward, successCallBack,
                share => EconomyManager.Instance.AddCash(share));
        }

        public void SpawnGems(Transform position, Action successCallBack, int reward)
        {
            // gems are granted up front (as before) so they can never be lost if the scene changes mid-animation
            EconomyManager.Instance.AddGems(reward);
            var items = Take(generatedGemsPool, gems);
            Play(items, position.position, GemsTarget(), reward, successCallBack, null);
        }

        void Play(List<GameObject> items, Vector3 from, Transform target, float reward, Action done, Action<float> onHit)
        {
            if (!target) target = endPoint;
            int count = items.Count;
            float share = count > 0 ? reward / count : reward;
            int landed = 0;

            FloatLabel(target, reward);

            for (int i = 0; i < count; i++)
            {
                var image = items[i];
                var t = image.transform;
                t.DOKill();
                t.SetParent(canvas, true);
                t.SetAsLastSibling();
                t.position = from + (Vector3)(Random.insideUnitCircle * radius);
                t.localScale = Vector3.zero;
                t.localEulerAngles = new Vector3(0, 0, Random.Range(-25f, 25f));
                image.SetActive(true);

                float scale = canvas ? canvas.lossyScale.x : 1f;
                Vector3 burst = from + (Vector3)(Random.insideUnitCircle.normalized * Random.Range(.45f, 1f) * burstRadius * scale);
                float delay = i * stagger;

                var seq = DOTween.Sequence().SetUpdate(true);
                seq.Insert(delay, t.DOScale(1.15f, burstTime).SetEase(Ease.OutBack));
                seq.Insert(delay, t.DOMove(burst, burstTime).SetEase(Ease.OutCubic));
                seq.Insert(delay + burstTime, t.DOScale(1f, .12f));

                // curved flight: control point pushed sideways so icons swirl in instead of a straight line
                float flyStart = delay + burstTime + .12f + Random.Range(0f, .08f);
                Vector3 end = target.position;
                Vector3 mid = Vector3.Lerp(burst, end, .5f) + (Vector3)(Random.insideUnitCircle * 220f * scale) + Vector3.up * 120f * scale;
                var path = new[] { mid, end };
                seq.Insert(flyStart, t.DOPath(path, flyTime, PathType.CatmullRom).SetEase(Ease.InCubic));
                seq.Insert(flyStart + flyTime * .55f, t.DOScale(.6f, flyTime * .45f).SetEase(Ease.InQuad));
                seq.Insert(flyStart, t.DORotate(Vector3.zero, flyTime));

                var index = i;
                seq.OnComplete(() =>
                {
                    image.SetActive(false);
                    t.localScale = Vector3.one;
                    onHit?.Invoke(share);
                    Punch(target);
                    if (index % 3 == 0 && SoundsHandler.Instance) SoundsHandler.Instance.PlaySfx("cashcollect");
                    landed++;
                    if (landed == count) done?.Invoke();
                });
            }

            if (count == 0)
            {
                onHit?.Invoke(reward);
                done?.Invoke();
            }
        }

        void Punch(Transform target)
        {
            if (!target) return;
            if (!DOTween.IsTweening(target, true))
            {
                target.DOPunchScale(Vector3.one * .28f, .22f, 6, .6f).SetUpdate(true);
            }
        }

        void FloatLabel(Transform target, float amount)
        {
            if (!target || !canvas) return;
            var rt = UIKit.Rect("+Reward", canvas);
            var txt = UIKit.Label(rt, "+" + UIKit.Short(amount), 54, Color.white);
            txt.rectTransform.sizeDelta = new Vector2(320, 90);
            rt.sizeDelta = new Vector2(320, 90);
            rt.position = target.position;
            float scale = canvas.lossyScale.x;
            var cg = rt.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0;
            var s = DOTween.Sequence().SetUpdate(true);
            s.AppendInterval(burstTime + .2f);
            s.Append(cg.DOFade(1, .15f));
            s.Join(rt.DOMove(target.position + Vector3.down * 90f * scale, .45f).SetEase(Ease.OutBack));
            s.AppendInterval(.6f);
            s.Append(cg.DOFade(0, .3f));
            s.OnComplete(() => Destroy(rt.gameObject));
        }

        [Button("CheckCash")]
        public void CheckGems()
        {
            SpawnGems(gems.transform,null,50);
        }

    }
}
