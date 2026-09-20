using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPListenerHelper : MonoBehaviour
{
    public void OnPurchaseComplete(Product product)
    {
        if(product.definition.id == "com.idlechef.gempack1")
        {
            Debug.Log("Gempack1 purchased");

            Debug.Log($"Product ID: {product.definition.id}, type: {product.definition.type}");
        }
    }
}
