using IdleChef;
using UnityEngine;

public class HR : MonoBehaviour
{

    [SerializeField] private Collider collider;


    private void OnEnable()
    {
        IdleChefEventController.cameraPanComplete += EnableCollider;
    }

    private void OnDisable()
    {
        IdleChefEventController.cameraPanComplete -= EnableCollider;
    }


    void EnableCollider()
    {
        collider.enabled = true;
        // [WorkerIntro] first time the HR table is ready: open the worker panel so the player sees it
        // [Panels] one at a time: if a panel is open, try again on the next camera pan
        if (!IdleChefGameData.GetBool("NF_HRIntroShown") && !IdleChef.UIReskin.AnyPanelOpen())
        {
            IdleChefGameData.SetBool("NF_HRIntroShown", true);
            var opener = collider ? collider.GetComponentInChildren<UiPanelOpner>(true) : null;
            if (!opener) opener = GetComponentInChildren<UiPanelOpner>(true);
            if (opener && opener.Panel) opener.Panel.SetActive(true);
        }
    }
}
