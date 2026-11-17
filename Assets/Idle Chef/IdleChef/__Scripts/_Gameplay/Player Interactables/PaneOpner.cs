using IdleChef;
using System;
using UnityEngine;

namespace IdleChef
{


public class UiPanelOpner : MonoBehaviour
{
   [SerializeField] private GameObject panel;
   public GameObject Panel => panel;

   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         // [Panels] one at a time: no second panel over an open one (walking back in opens it)
         if (!panel.activeSelf && UIReskin.AnyPanelOpen()) return;
         panel.SetActive(true);
      }
   }
}

}