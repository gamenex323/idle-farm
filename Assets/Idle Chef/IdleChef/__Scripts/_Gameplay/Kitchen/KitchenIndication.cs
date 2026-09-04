using IdleChef;
using UnityEngine;

public class KitchenIndication : MonoBehaviour
{
    [SerializeField] private GameObject hand, restButton;

    [SerializeField] private GameObject panel;

    private void OnEnable()
    {
        IdleChefEventController.OnLowItem += OnLowItem;
        IdleChefEventController.OnClickLowItemButton += EnablePanel;
    }

    private void OnDisable()
    {
        IdleChefEventController.OnLowItem -= OnLowItem;
        IdleChefEventController.OnClickLowItemButton -= EnablePanel;
    }

    public void OnLowItem()
    {
        hand.SetActive(true);
        restButton.SetActive(false);
    }

    public void EnablePanel()
    {
        panel.SetActive(true);
    }
}
