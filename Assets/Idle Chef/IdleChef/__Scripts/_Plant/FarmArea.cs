//Copyright © 2024 Hub Reactors. All rights reserved.
using UnityEngine;

namespace IdleChef
{
    public class FarmArea : MonoBehaviour
    {
        [SerializeField] private string farmType;
        private void OnTriggerEnter(Collider other)
        {
            MainPlayer.Instance.SetFarmType(farmType);
        }
    }
}

