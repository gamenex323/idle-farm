//Copyright © 2024 Hub Reactors. All rights reserved.
using System.Collections.Generic;
using IdleChef;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlantCuttingEffect : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> rb = new List<Rigidbody>();
    
    
    public float radius = 5.0f; 
    public float power = 10.0f;
    public float upwardsModifier = 1.0f; 
    
    
    public void Explode(Transform pos)
    {
        gameObject.SetActive(false);
        transform.position = pos.position;
        gameObject.SetActive(true);
        
        foreach (var rigidbody  in rb)
        {
            rigidbody.transform.localPosition = Vector3.zero;
        }
        
        foreach (Rigidbody rigidbody in rb)
        {
            Vector3 direction = Random.insideUnitSphere;
            direction.y = 2f;
            rigidbody.AddForce(direction * 3 , ForceMode.Impulse);
        }
        
        Invoke(nameof(DisableAfterDelay), 2f);
    }


    void DisableAfterDelay()
    {
        gameObject.SetActive(false);
    }
}
