using IdleChef;
using System.Collections;
using UnityEngine;

namespace IdleChef
{


public class ChildEnabler : MonoBehaviour
{

    [SerializeField] private float delay, shelverEnableDelay;
    [SerializeField] private GameObject shelvers;
    
    
    
    void Start()
    {
        StartCoroutine(EnableWarehouses());
        StartCoroutine(EnableShelvers());
    }
    
    IEnumerator EnableWarehouses()
    {
        yield return new WaitForSeconds(delay);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }
    }
    
    IEnumerator EnableShelvers()
    {
        yield return new WaitForSeconds(shelverEnableDelay);
        shelvers.SetActive(true);
    }
}

}