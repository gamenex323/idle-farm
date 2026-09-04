using UnityEngine;

namespace AlNasr_AdSDK.Scripts
{
    public class SettingPlatform : MonoBehaviour
    {
        [Header("Platform GameObjects")]
        [SerializeField] private GameObject[] androidGameObjects;
        [SerializeField] private GameObject[] iosGameObjects;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SetPlatformActive();
        }

        /// <summary>
        /// Sets the appropriate GameObject arrays active based on the current platform.
        /// If Android: activates Android GameObjects, deactivates iOS GameObjects.
        /// If iOS: activates iOS GameObjects, deactivates Android GameObjects.
        /// </summary>
        private void SetPlatformActive()
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
                // Android platform
                SetGameObjectArrayActive(androidGameObjects, true);
                SetGameObjectArrayActive(iosGameObjects, false);
            #elif UNITY_IOS && !UNITY_EDITOR
                // iOS platform
                SetGameObjectArrayActive(iosGameObjects, true);
                SetGameObjectArrayActive(androidGameObjects, false);
            #else
                // Editor or other platform - set Android as default
                SetGameObjectArrayActive(androidGameObjects, true);
                SetGameObjectArrayActive(iosGameObjects, false);
            #endif
        }

        /// <summary>
        /// Helper method to set active state for an array of GameObjects.
        /// </summary>
        private void SetGameObjectArrayActive(GameObject[] gameObjects, bool active)
        {
            if (gameObjects == null || gameObjects.Length == 0)
                return;

            foreach (GameObject go in gameObjects)
            {
                if (go != null)
                {
                    go.SetActive(active);
                }
            }
        }
    }
}
