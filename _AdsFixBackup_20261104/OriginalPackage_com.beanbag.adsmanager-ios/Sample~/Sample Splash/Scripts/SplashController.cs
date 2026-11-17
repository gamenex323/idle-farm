using UnityEngine;

public class SplashController : MonoBehaviour
{
    [SerializeField] private Animator loadingAnimator;
    [SerializeField] private AdsManager adsManager;
    public void Start()
    {
        adsManager.OnSceneLoadActivated += OnSceneLoadActivated;
    }

    private void OnSceneLoadActivated()
    {
        loadingAnimator.enabled = true;
    }
}
