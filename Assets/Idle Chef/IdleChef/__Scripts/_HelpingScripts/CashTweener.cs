using Sirenix.OdinInspector;
using UnityEngine;

namespace IdleChef
{
    
    using System;
    using System.Collections.Generic;
    using DG.Tweening;
    using UnityEngine;
    using Random = Random;

    public class CashTweener : SingletonBase<CashTweener>
    {

        [SerializeField] private Transform canvas;
        [SerializeField] private Transform endPoint;

        [SerializeField] private GameObject cash;
        [SerializeField] private GameObject gems;

        [SerializeField] private List<GameObject> generatedPool = new List<GameObject>();
        [SerializeField] private List<GameObject> generatedGemsPool = new List<GameObject>();

        [SerializeField] private int poolSize;

        [SerializeField] private float radius;

        private void Start()
        {
            GeneratePool();
        }

        void GeneratePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                generatedPool.Add(Instantiate(cash, transform));
            }

            for (int i = 0; i < poolSize; i++)
            {
               generatedGemsPool.Add(Instantiate(gems, transform)); 
            }
        }

        public void SpawnCash(Transform position, Action successCallBack, float reward)
        {
            for (int i = 0; i < generatedPool.Count; i++)
            {
                var image = generatedPool[i];
                image.transform.SetParent(canvas);
                image.transform.position = position.position + Random.insideUnitSphere * radius;
                image.transform.localScale = Vector3.zero;
                image.SetActive(true);

                var i3 = i;

                image.transform.DOScale(1, .15f).SetDelay(i * .05f).SetEase(Ease.Linear).OnComplete(() =>
                {
                    var i2 = i3;
                    image.transform.DOMoveY(20f, .15f).SetRelative(true).SetEase(Ease.Linear).SetLoops(2, LoopType.Yoyo)
                        .OnComplete(
                            () =>
                            {
                                var i1 = i2;
                                image.transform.DOMove(endPoint.position, .35f).SetEase(Ease.Linear).OnComplete(() =>
                                {
                                    image.SetActive(false);
                                    EconomyManager.Instance.AddCash(reward / generatedPool.Count);
                                    if (i1 == generatedPool.Count - 1)
                                    {
                                        successCallBack?.Invoke();
                                    }
                                });
                            });
                });
            }
        }
        
        public void SpawnGems(Transform position, Action successCallBack, int reward)
        {
            EconomyManager.Instance.AddGems(reward);
            
            for (int i = 0; i < generatedGemsPool.Count; i++)
            {
                var image = generatedGemsPool[i];
                image.transform.SetParent(canvas);
                image.transform.position = position.position + Random.insideUnitSphere * radius;
                image.transform.localScale = Vector3.zero;
                image.SetActive(true);

                var i3 = i;

                image.transform.DOScale(1, .15f).SetDelay(i * .05f).SetEase(Ease.Linear).OnComplete(() =>
                {
                    var i2 = i3;
                    image.transform.DOMoveY(20f, .15f).SetRelative(true).SetEase(Ease.Linear).SetLoops(2, LoopType.Yoyo)
                        .OnComplete(
                            () =>
                            {
                                var i1 = i2;
                                image.transform.DOMove(endPoint.position, .35f).SetEase(Ease.Linear).OnComplete(() =>
                                {
                                    image.SetActive(false);
                                    
                                    if (i1 == generatedPool.Count - 1)
                                    {
                                        successCallBack?.Invoke();
                                    }
                                });
                            });
                });
            }
        }
        
        [Button("CheckCash")]
        public void CheckGems()
        {
            SpawnGems(gems.transform,null,50);
        }

    }
}