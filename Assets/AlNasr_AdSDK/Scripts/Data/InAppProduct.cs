

using System;
using UnityEngine;
using UnityEngine.Purchasing;

namespace AlNasrReactors.InApp.Data
{
    [Serializable]
    internal class InAppProduct
    {
        //===================================================
        // FIELDS
        //===================================================
        [SerializeField] ProductType _productType;
        [SerializeField] string _id;
        [SerializeField] float _price;

        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private string _currencyCode = null;
        private string _priceString => _price.ToString();

        //===================================================
        // PROPERTIES
        //===================================================
        internal ProductType productType => _productType;
        internal string ID => _id;
        internal float Price { get => _price; set => _price = value; }
        internal string CurrencyCode { get => _currencyCode; set => _currencyCode = value; }
        internal string PriceString { get => _priceString; }

        //===================================================
        // METHODS
        //===================================================
        internal InAppProduct() { }
    }
}
