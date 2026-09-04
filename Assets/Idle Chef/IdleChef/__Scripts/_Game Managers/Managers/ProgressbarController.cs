using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    public class ProgressbarController : SingletonBase<ProgressbarController>
    {

        [SerializeField] public Image fillBar;

        [SerializeField] private float currentProgress, totalProgress;

        [SerializeField] private GameObject nextMartButton;

        public void AddProgress()
        {
            currentProgress++;
            fillBar.fillAmount = currentProgress / totalProgress;
            if(fillBar.fillAmount >= 1f)
                nextMartButton.SetActive(true);
        }
    }

}