using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

[CreateAssetMenu(fileName ="In App Scriptabel", menuName = "InApp")]
public class InAppPurchaseScriptable : ScriptableObject
{
    public List<ProductInfo> products = new List<ProductInfo>();
    public List<Subscription> subscriptions = new List<Subscription>();
    [Serializable]
    public class ProductInfo
    {
        public string productId;
        public ProductType productType;
        public int quantity;
        public string rewardMessage;

        public ProductInfo(string id, ProductType type, int qty, string message)
        {
            productId = id;
            productType = type;
            quantity = qty;
            rewardMessage = message;
        }
    }
    [System.Serializable]
    public class Subscription
    {
        public string Name;
        public string StartDateTime;
        public string EndDateTime;
    }
}