using IdleChef;
using System;
using UnityEngine;

namespace IdleChef
{


public class CameraPanner : MonoBehaviour
{
    private void Start()
    {
        IdleChefEventController.doCameraPan?.Invoke(transform);
    }
}

}