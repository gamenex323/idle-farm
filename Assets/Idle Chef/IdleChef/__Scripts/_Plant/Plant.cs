//Copyright © 2024 Hub Reactors. All rights reserved.
using DG.Tweening;
using UnityEngine;

namespace IdleChef
{
    public class Plant : MonoBehaviour
    {
        public ItemsNames plantType;

        public bool growing;

        public Vector3 scale;

        void Start()
        {
            PlantManager.Instance.AddPlant(this);
            
            growing = true;
            scale = transform.localScale;
            transform.localScale = Vector3.zero;
            transform.DOScale(scale, .35f).SetEase(Ease.Linear).OnComplete(() =>
            {
                growing = false;
            });
        }


        public void OnCutPlant()
        {
            growing = true;
            transform.localScale = Vector3.zero;
            transform.DOScale(scale, .35f).SetDelay(1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                growing = false;
            });
        }
        
    }
}
