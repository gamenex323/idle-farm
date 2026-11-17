using DG.Tweening;
using UnityEngine;

namespace IdleChef
{
    
public class InGameCashier : MonoBehaviour
{
    [SerializeField] private InGameCashCounter inGameCashCounter;

    [SerializeField] private Transform cashierPoint;

    [SerializeField] private AnimationsControlls animationsControlls;

    public Transform CashierPoint => cashierPoint; // [QueueFix] used to line customers up on the other side

    public void ActivateCashier()
    {
        transform.LookAt(cashierPoint);
        transform.localEulerAngles = new Vector3(0,transform.eulerAngles.y,0);
        transform.DOMove(cashierPoint.position, 1f).SetEase(Ease.Linear).OnStart(() =>
        {
            animationsControlls.SetBool("walk", true);
        }).OnComplete(() =>
        {
            inGameCashCounter.CashierInArea = true;
            transform.localEulerAngles = new Vector3(0,0,0);
            animationsControlls.SetBool("walk", false);
        });
    }
    
    public void OnDealCustomer()
    {
        animationsControlls.SetTrigger("cashier");
    }
    
}

}