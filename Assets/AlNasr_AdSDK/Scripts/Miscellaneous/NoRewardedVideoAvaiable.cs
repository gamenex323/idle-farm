using System;
using UnityEngine;

public class NoRewardedVideoAvaiable : MonoBehaviour
{
    private void OnEnable()
    {
        Invoke(nameof(DisablePanel),1f);
    }

    private void DisablePanel()
    {
        gameObject.SetActive(false);
    }
}
