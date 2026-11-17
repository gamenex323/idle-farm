using IdleChef;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
namespace IdleChef
{
    
public static class DataFileHandler
{
    private static string jsonFilePath = "Assets/Resources/ItemPrices.json";

    private static ItemPrices itemPrices;

    public static void LoadItemPrices()
    {
        
        string jsonContent = Resources.Load<TextAsset>("ItemPrices").ToString();
        itemPrices = JsonConvert.DeserializeObject<ItemPrices>(jsonContent);
        
        // // Check if the JSON file exists
        // if (File.Exists(jsonFilePath))
        // {
        //     // Read the JSON file and deserialize the data
        //
        //     string jsonContent = Resources.Load<TextAsset>("ItemPrices").ToString();
        //     
        //     itemPrices = JsonConvert.DeserializeObject<ItemPrices>(jsonContent);
        //     
        //     //itemPrices = JsonUtility.FromJson<ItemPrices>();
        //     Debug.Log("Item prices loaded successfully.");
        // }
        // else
        // {
        //     // If the JSON file doesn't exist, create a new one with default data
        //
        //     SaveDataInFile();
        //     SaveItemPrices();
        //
        //
        //     Debug.Log("Item prices file created with default values.");
        // }
    }

    public static void SaveDataInFile()
    {
        SaveItemPrices();
    }

    public static void SaveItemPrices()
    {
        try
        {
            var itemPrice = new ItemPrices();
            itemPrice.items = new Dictionary<string, float>
            {
                {"Apple", 10},
                {"Banana", 15},
                {"Orange", 20}
            };

            string jsonData = JsonConvert.SerializeObject(itemPrice, Formatting.Indented);
            
            // Write the JSON data to the file
            File.WriteAllText(jsonFilePath, jsonData);
            Debug.Log("Item prices saved successfully.");
        }
        catch (Exception e)
        {
            Debug.LogError("Error saving item prices: " + e.Message);
        }
    }
    
    static readonly HashSet<string> Dishes = new HashSet<string>
    {
        "Sushi", "Burger", "Fries", "Pizza", "SweetPopCorn", "Fish", "VeganBurger", "Shrimps", "Lasania", "Juice"
    };

    public static float GetItemPrice(string itemName)
    {
        if (itemPrices.items.ContainsKey(itemName))
        {
            // [Economy] newLowEconomy: dishes follow the income scale, everything else (unlocks) the cost scale
            var raw = itemPrices.items[itemName];
            return Dishes.Contains(itemName) ? ABTestConfig.Income(raw) : ABTestConfig.Price(raw);
        }
        else
        {
            Debug.LogError("Item not found: " + itemName);
            return 0.0f;
        }
    }

}

[Serializable]
public class ItemPrices
{
    public Dictionary<string, float> items = new Dictionary<string, float>();
}



}