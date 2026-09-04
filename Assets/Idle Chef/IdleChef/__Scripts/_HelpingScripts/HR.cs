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
    }
}
