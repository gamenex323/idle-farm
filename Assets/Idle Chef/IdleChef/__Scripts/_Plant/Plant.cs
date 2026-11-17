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
            if (ABTestConfig.NewUI && plantType.ToString().ToLower().Contains("wheat")) CropSway.Dress(transform);
            scale = transform.localScale;
            transform.localScale = Vector3.zero;
            transform.DOScale(scale, .45f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                growing = false;
            });
        }


        // [HarvestAnim] the crop squashes down quickly instead of vanishing, then pops back with a bounce
        public void OnCutPlant()
        {
            growing = true;
            transform.DOKill();
            var seq = DOTween.Sequence().SetTarget(transform);
            seq.Append(transform.DOScale(new Vector3(scale.x * 1.15f, scale.y * .05f, scale.z * 1.15f), .12f).SetEase(Ease.InQuad));
            seq.AppendCallback(() => transform.localScale = Vector3.zero);
            seq.AppendInterval(.9f);
            seq.Append(transform.DOScale(scale, .45f).SetEase(Ease.OutBack));
            seq.OnComplete(() => growing = false);
        }
        
    }
}
