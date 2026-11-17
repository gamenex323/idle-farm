namespace IdleChef
{
using IdleChef;
using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class EconomyManager : SingletonBase<EconomyManager>
{

    [ShowInInspector, ReadOnly] public float GameEconomy => GetCash();
    [ShowInInspector, ReadOnly] public int GameGems => GetGems();


    private void Start()
    {
        if (IdleChefStoreSettings.Instance.testingMode)
        {
            AddCash(9999999);
            AddGems(9999999);
        }
    }

    // [Daily] only money from SELLING counts for "Earn N Cash" tasks; the free start cash, rewards, pickups,
    // packs and gifts do not (earned = true only from collected sales cash)
    public void AddCash(float cashValue, bool earned = false)
    {
        SaveCash(cashValue + GameEconomy);
        IdleChefEventController.onCashChange?.Invoke();
        if (earned) IdleChefEventController.AchievementProgressTracker?.Invoke(AchievementType.EarnCash, cashValue);
    }
    
    public void RemoveCash(float deductionAmount)
    {
        if(GameEconomy >= deductionAmount)
            SaveCash(GameEconomy - deductionAmount);
        else
            IdleChefEventController.onLowCash?.Invoke();
        
        IdleChefEventController.onCashChange?.Invoke();
    }
    
    public void AddGems(int gems)
    {
        SaveGems(GameGems + gems);
        IdleChefEventController.onGemsChange?.Invoke();
    }
    
    public void RemoveGems(int gems)
    {
        if(GameGems >= gems)
            SaveGems(GameGems - gems);
        else
            IdleChefEventController.onLowGems?.Invoke();
        
        IdleChefEventController.onGemsChange?.Invoke();
    }
    
    

    public bool PlayerHasCash(float requiredAmount)
    {
        return GameEconomy >= requiredAmount;
    }

    public bool PlayerHasGems(int requiredGems)
    {
        return GameGems >= requiredGems;
    }

    public float GetCash()
    {
        return PlayerPrefs.GetFloat("GameEconomy");
    }

    public void SaveCash(float value)
    {
        PlayerPrefs.SetFloat("GameEconomy", value);
    }
    
    public int GetGems()
    {
        return PlayerPrefs.GetInt("GameGems");
    }

    public void SaveGems(int value)
    {
        PlayerPrefs.SetInt("GameGems", value);
    }

}

}