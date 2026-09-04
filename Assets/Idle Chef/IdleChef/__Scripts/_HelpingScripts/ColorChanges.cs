using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class ColorChanges : MonoBehaviour
{
    [SerializeField] private Color color;
    private void Start()
    {
        GetComponent<Renderer>().material.color = color;
    }
}

}