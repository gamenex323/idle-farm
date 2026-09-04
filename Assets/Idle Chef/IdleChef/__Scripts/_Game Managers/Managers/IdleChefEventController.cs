using IdleChef;
using System;
using UnityEngine;
namespace IdleChef
{


public static class IdleChefEventController
{
    #region Economy

    public static Action onCashChange;
    public static Action onLowCash;
    public static Action onGemsChange;
    public static Action onLowGems;

    #endregion

    #region Customer

    public static Action onCustomerSpawn;
    public static Action onCustomerDeSpawn;
    public static Action OnCustomerLose;
    
    #endregion

    #region Camera

    public static Action<Transform> doCameraPan;
    public static Action cameraPanComplete;
    public static Action onCameraPanStart;

    #endregion

    #region Upgrades

    public static Action<CharactersUpgrades.UpgradeType> onClickUpgrade;

    #endregion

    #region Player

    public static Action<GameObject> OnPlayerWheatCut;

    #endregion

    #region AI

    public static Action<GameObject> OnAIWheatCut;

    #endregion

    #region Harvester

    public static Action<int> OnHarvesterHire;

    #endregion

    #region Boosters

    public static Action OnSpeedBooster, OnStackBooster, OnSpeedBoosterComplete, OnStackBoosterComplete, OnBearHire, OnBearHireComplete;

    #endregion

    #region Achievements

    public static Action<AchievementType, float> AchievementProgressTracker;
    public static Action AchievementNotification;
    public static Action<bool> OnAchievementComplete;

    #endregion

    #region MartUpgrades

    public static Action<GameEnums.RackType> OnUpgradeRack;
    public static Action<GameEnums.KitchenType> OnUpgradeKitchen;
    public static Action<GameEnums.DishType> OnUpgradeDish;
    public static Action<GameEnums.SouceType> OnSouceUpgrade;
    public static Action<GameEnums.DishType> AddItemInKitchen;


    #endregion

    #region Alarms

    public static Action<string> PlayAlarm;

    #endregion

    #region MiniGame

    public static Action OnGameOver;

    #endregion

    #region Kitchen

    public static Action OnLowItem;
    public static Action OnClickLowItemButton;

    #endregion


}

}