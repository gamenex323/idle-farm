using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InAppBtnHandler : MonoBehaviour
{
    public int productIndex;
    private IAPManager _iapManager;
    private Button _button;
    private void Start()
    {
        _iapManager = FindObjectOfType<IAPManager>();
        _button = GetComponent<Button>();
      _button.onClick.AddListener(() => _iapManager.PurchaseProduct(_iapManager.InAppProduct.products[productIndex]));
    }
}
