using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class StackRemoveOnTrash : MonoBehaviour
{
    [SerializeField] private StackHandler stackHandler;

    [SerializeField] private bool playerInTrashArea;

    [SerializeField] private float currentTime;
    private void Update()
    {
        if (playerInTrashArea && stackHandler.CurrentStackCount > 0)
        {
            currentTime += Time.deltaTime;
            if (currentTime >= IdleChefStoreSettings.Instance.stackExchangeTime)
            {
                //stackManager.RemoveStackOnTrash();
                currentTime = 0;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trash"))
        {
            playerInTrashArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Trash"))
        {
            playerInTrashArea = false;
        }
    }
}

}