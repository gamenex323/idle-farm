namespace IdleChef
{
    using UnityEngine;
    

    public class KitchenUpgradeEnabler : MonoBehaviour
    {
        public GameObject upgrade;
        public GameObject farm;

        private float currentTime;

        private void Update()
        {
            if (farm.activeSelf && !upgrade.activeSelf)
            {
                currentTime += Time.deltaTime;
                if (currentTime >= 120f)
                {
                    upgrade.SetActive(true);
                }
            }
        }
        
    }

}