using UnityEngine;
using UnityEngine.SceneManagement;

namespace IdleChef
{
    // Adds the code-built features to every gameplay scene (any scene with a TheGameManager), so the mart
    // scenes don't need extra wiring for them. Splash and other scenes are left alone.
    public static class NewFeaturesBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            LoadingScreenSkin.TryApply(); // splash / loading screen (newUI)
            if (!Object.FindFirstObjectByType<TheGameManager>()) return;
            DoubleIncomeButton.Create();
            WorkerPanelSkin.AttachAll();
            HarvesterPanelSkin.AttachAll();
            UIReskin.Apply(); // Remote Config "NewUI"
            GameplayTweaks.Create();
        }
    }
}
