using DG.Tweening;
using UnityEngine;

namespace IdleChef
{
    public class CashPopUp : MonoBehaviour
    {
        private Vector3 startPos = Vector3.zero;
        

        private void OnEnable()
        {

            if (startPos == Vector3.zero)
            {
                startPos = transform.localPosition;
            }
            else
            {
                transform.localPosition = startPos;
            }
            
            transform.localScale = Vector3.zero;
            transform.DOScale(new Vector3(-1,1,1), .35f).SetEase(Ease.OutBack);
            transform.DOMoveY(2f,1f).SetEase(Ease.Linear).SetRelative(true).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
    }

}

