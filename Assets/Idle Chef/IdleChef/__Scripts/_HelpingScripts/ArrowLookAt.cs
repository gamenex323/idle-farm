using System;
using UnityEngine;

namespace IdleChef
{
    public class ArrowLookAt : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [SerializeField] private Transform follower;

        [SerializeField] private Camera mainCamera;

        private void Start()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (!IsTargetInView())
            {
                if (target.gameObject.activeSelf && !follower.gameObject.activeSelf)
                {
                    follower.gameObject.SetActive(true);
                }

                if (!target.gameObject.activeSelf && follower.gameObject.activeSelf)
                {
                    follower.gameObject.SetActive(false);
                }
            }
            else if (follower.gameObject.activeSelf)
            {
                follower.gameObject.SetActive(false);
            }

            if (follower.gameObject.activeSelf)
            {
                follower.LookAt(target);
                follower.localEulerAngles = new Vector3(0,follower.localEulerAngles.y,0);
            }
        }
        
        bool IsTargetInView()
        {
            Vector3 viewportPoint = mainCamera.WorldToViewportPoint(target.position);
            return viewportPoint.x >= 0 && viewportPoint.x <= 1 && viewportPoint.y >= 0 && viewportPoint.y <= 1 && viewportPoint.z > 0;
        }
    }
}

