//Copyright © 2024 Hub Reactors. All rights reserved.

using IdleChef;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace IdleChef
{ 
    public class AsyncSceneLoader : MonoBehaviour
{
    // UI Elements to show loading progress
    public GameObject loadingScreen;
    public GameObject[] loadingDots;


    private void Start()
    {
        LoadScene(1);
    }

    // Method to start loading a new scene
    public void LoadScene(int sceneName)
    {
        // Start the coroutine to load the scene
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    // Coroutine to load the scene asynchronously
    private IEnumerator LoadSceneAsync(int sceneName)
    {
        // Show the loading screen if it exists
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
        }

        // Begin to load the scene asynchronously
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);

        // Prevent the scene from activating immediately
        asyncOperation.allowSceneActivation = false;

        // While the scene is still loading
        while (!asyncOperation.isDone)
        {
            // Get the progress (0 to 0.9 means loading, 1 means done)
            float progress = Mathf.Clamp01(asyncOperation.progress / 0.9f);

            // Update the visibility of the loading dots
            UpdateLoadingDots(progress);

            // Check if the loading is done
            if (asyncOperation.progress >= 0.9f)
            {
                // Optionally, you can wait for user input to activate the scene
                // Uncomment the next line if you want to wait for user input
                // yield return new WaitForSeconds(2); // Or any condition you prefer

                // Allow the scene to activate
                asyncOperation.allowSceneActivation = true;
            }

            // Wait until the next frame before continuing the loop
            yield return null;
        }

        // Hide the loading screen if it exists
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(false);
        }
    }

    // Method to update the visibility of the loading dots
    private void UpdateLoadingDots(float progress)
    {
        int activeDots = Mathf.CeilToInt(progress * loadingDots.Length);

        for (int i = 0; i < loadingDots.Length; i++)
        {
            if (i < activeDots)
            {
                loadingDots[i].SetActive(true);
            }
            else
            {
                loadingDots[i].SetActive(false);
            }
        }
    }
}

}