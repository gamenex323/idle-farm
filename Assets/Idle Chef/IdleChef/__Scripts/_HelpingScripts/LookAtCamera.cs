using UnityEngine;

namespace IdleChef
{
    public class LookAtCamera : MonoBehaviour
    {
        [SerializeField] private Transform camera;
    
        void Start()
        {
            camera = Camera.main.transform;
        }
    
        void Update()
        {
            transform.LookAt(camera);
        }
    }

}
