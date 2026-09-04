using UnityEngine;

namespace IdleChef
{
    public class ColliderActivator : MonoBehaviour
    {
        [SerializeField] private Collider collider;

        private void Start()
        {
            collider.enabled = true;
        }
    }
}
