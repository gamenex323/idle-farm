using IdleChef;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

namespace IdleChef
{


public class PoolItem : MonoBehaviour
{
    public ItemsNames poolItemId;
    public float height;
    public float lowerHeight;

    [SerializeField] private float multiplier = 1;

    [SerializeField] private MeshRenderer meshRenderer;
    
    [Button("GetHeight")]
    public void GetHeight()
    {
        if (!meshRenderer)
        {
            height = GetComponentInChildren<Renderer>().bounds.max.y * multiplier;
        }
        else
        {
            height = meshRenderer.bounds.max.y * multiplier;
        }

        //lowerHeight = GetComponentInChildren<Renderer>().bounds.min.y * multiplier;
    }
}

}