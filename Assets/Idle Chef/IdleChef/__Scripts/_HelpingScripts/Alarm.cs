using DG.Tweening;
using IdleChef;
using TMPro;
using UnityEngine;


public class Alarm : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    [SerializeField] private float alarmTime = 1.5f;

    [SerializeField] private GameObject alarmObject;


    private void OnEnable()
    {
        IdleChefEventController.PlayAlarm += PlayAlarm;
    }

    private void OnDisable()
    {
        IdleChefEventController.PlayAlarm -= PlayAlarm;
    }


    void PlayAlarm(string txt)
    {
        text.text = txt;
        alarmObject.SetActive(true);
        DOVirtual.DelayedCall(alarmTime, () =>
        {
            alarmObject.SetActive(false);
        });
    }
}
