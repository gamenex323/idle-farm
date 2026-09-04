using IdleChef;
using System;
using UnityEngine;

namespace IdleChef
{


public class UiPanelOpner : MonoBehaviour
{
   [SerializeField] private GameObject panel;

   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         panel.SetActive(true);
      }
   }
}

}