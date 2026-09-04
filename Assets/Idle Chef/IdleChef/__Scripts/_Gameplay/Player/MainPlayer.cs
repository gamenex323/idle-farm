using System;
using System.Collections.Generic;
using IdleChef;
using DG.Tweening;
using Sirenix.Serialization;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IdleChef
{ 
    public class MainPlayer : SingletonBase<MainPlayer>
{
    #region VAR

    [SerializeField] private MainPlayerStack mainPlayerStack;
    [SerializeField] private AnimationsControlls animationsControlls;
    [SerializeField] private JoyStickController joyStickController;

    [SerializeField] private IdleChefStoreSettings.TweenType tweenType;

    [SerializeField] public Vector3 Position => transform.position;

    [SerializeField] private CharactersUpgrades charactersUpgrades;

    [SerializeField] private GameObject harvestObject;

    [SerializeField] private bool isTriggered;

    [SerializeField] private bool playerInPlantArea;

    [SerializeField] private float cuttingTime, currentCuttingTime;

    [SerializeField] private List<Plant> plants = new List<Plant>();

    [SerializeField] private string farmType;

    [SerializeField] private TMP_Text maxText, cashPopUpText;

    #endregion

    #region UNITY

    private void OnEnable()
    {
        charactersUpgrades.onUpgrade += UpgradeValue;
        IdleChefEventController.OnPlayerWheatCut += WheatCut;
    }

    private void OnDisable()
    {
        charactersUpgrades.onUpgrade -= UpgradeValue;
        IdleChefEventController.OnPlayerWheatCut -= WheatCut;
    }

    
    void Start()
    {
        mainPlayerStack = GetComponent<MainPlayerStack>();
        animationsControlls = GetComponent<AnimationsControlls>();
        UpgradeValue();
    }
    
    void Update()
    {
        StackAnimation();
        CutPlants();
        MaxTextState();
    }

    void StackAnimation()
    {
        //animationController.SetBool("carry", playerStack.CurrentStackCount > 0);
    }

    #endregion

    #region Controlls


    public void OnEnterInCashArea(Vector3 spawnPos, float rewardAmount)
    {
        for (int i = 0; i < 20; i++)
        {
            var cashItem = PoolingManager.Instance.Spawn(ItemsNames.Cash, spawnPos, quaternion.identity).transform;
            cashItem.gameObject.SetActive(true);
            var randPosition = spawnPos + Random.insideUnitSphere * .65f + new Vector3(0,1,0);
            var i1 = i;
            cashItem.Move(randPosition, IdleChefStoreSettings.Instance.tweenSpeed/4f,0,Ease.Linear, () =>
            {
                cashItem.parent = transform;
                cashItem.DOLocalRotate(Vector3.one * (360 * i1 % 2 == 0 ? 1 : -1), IdleChefStoreSettings.Instance.tweenSpeed, RotateMode.FastBeyond360).SetEase(Ease.Linear);
                cashItem.PlayLocalTween(tweenType,cashItem.position, Vector3.zero + new Vector3(0,1,0),
                    () =>
                    {
                        AddReward(rewardAmount/20.0f);
                        PoolingManager.Instance.DeSpawn(ItemsNames.Cash, cashItem.gameObject);
                        if(i1 % 2 == 0)SoundsHandler.Instance.PlaySfx("cashcollect");
                    }, 
                    2.5f, i1 * 0.025f);
            });
        }
        
        PlayCashAddEffect(rewardAmount);
        
    }

    public void AddReward(float reward)
    {
        EconomyManager.Instance.AddCash(reward);
    }
    
    public void UpgradeValue()
    {
        mainPlayerStack.SetMaxStack(charactersUpgrades.GetCapacity() == 0 ? 2 : charactersUpgrades.GetCapacity());
        joyStickController.SetSpeed(charactersUpgrades.GetSpeed() == 0 ? 210 : charactersUpgrades.GetSpeed());
    }


    public void SetPlayerMoveState(bool state)
    {
        joyStickController.SetMoveState(state);
    }

    void WheatCut(GameObject I)
    {
        mainPlayerStack.AddStack(I.transform.position, I.transform.eulerAngles);
    }

    void CutPlants()
    {
        if (playerInPlantArea && mainPlayerStack.HasSpace())
        {
            currentCuttingTime += Time.deltaTime;
            if (currentCuttingTime >= cuttingTime )
            {
                GetNearestPlant();
                currentCuttingTime = 0;
            }
        }
        else
        {
            animationsControlls.SetBool("cut", false);
        }
    }

    void GetNearestPlant()
    {
        plants.Clear();
        
        for (int i = 0; i < 3; i++)
        {
            var plant = PlantManager.Instance.FindNearestPlant(transform);
            if (plant)
            {
                plants.Add(plant);
            }
        }
        
        if (plants.Count > 0)
        {
            animationsControlls.SetBool("cut", true);
        }
        else
        {
            animationsControlls.SetBool("cut", false);
        }
    }

    public void OnCutAnimationPlay()
    {
        
        foreach (var plant in plants)
        {
            plant.OnCutPlant();
        }

        if (plants.Count > 0)
        {
            var selectedPlant = plants[Random.Range(0, plants.Count)];
            mainPlayerStack.SetStackItems(selectedPlant.plantType, selectedPlant.plantType);
            mainPlayerStack.AddStack(selectedPlant.transform.position, selectedPlant.transform.eulerAngles);
        }
        
        PlantManager.Instance.PlayEffect(farmType);
        SoundsHandler.Instance.PlaySfx("cut");
    }

    void MaxTextState()
    {
        maxText.gameObject.SetActive(!mainPlayerStack.HasSpace());
    }

    public void PlayCashAddEffect(float reward)
    {
        cashPopUpText.text = "+" + reward.ToString("F0");
        cashPopUpText.gameObject.SetActive(true);
    }
    public void SetFarmType(string farm)
    {
        farmType = farm;
    }


    #endregion

    #region Detection

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlantArea"))
        {
            playerInPlantArea = true;
            harvestObject.SetActive(true);
            GetNearestPlant();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlantArea"))
        {
            playerInPlantArea = false;
            harvestObject.SetActive(false);
        }
    }
    
    

    #endregion
}

}