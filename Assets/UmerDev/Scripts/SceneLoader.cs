using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public Image loadingBar;
    public float fillDuration = 2f;
    public int nextSceneIndex = 1;

    void Start()
    {             

        StartLoading();

    }
 
    public void StartLoading()
    {
        loadingBar.fillAmount = 0f;
        loadingBar.DOFillAmount(0.5f, fillDuration).SetEase(Ease.Linear)
        .OnComplete(LoadNextScene);

    }

    void LoadNextScene()
    {
        nextSceneIndex = (int)RemoteConfigController.Instance.martIndex;
        SceneManager.LoadScene(nextSceneIndex);
    }
}
