using IdleChef;
using TMPro;
using UnityEngine;

namespace IdleChef
{


public class EconomyText : MonoBehaviour
{
    private TMP_Text guiText;
    
    public enum CashType
    {
        Cash , Gems
    }

    public CashType cashType;

    private void OnEnable()
    {
        switch (cashType)
        {
            case CashType.Cash:
                IdleChefEventController.onCashChange += UpdateText;
                break;
            case CashType.Gems:
                IdleChefEventController.onGemsChange += UpdateText;
                break;
        }
    }

    private void OnDisable()
    {
        switch (cashType)
        {
            case CashType.Cash:
                IdleChefEventController.onCashChange -= UpdateText;
                break;
            case CashType.Gems:
                IdleChefEventController.onGemsChange -= UpdateText;
                break;
        }
    }

    private void Start()
    {
        guiText = GetComponent<TMP_Text>();
        
        UpdateText();
    }
    
    void UpdateText()
    {
        
        switch (cashType)
        {
            case CashType.Cash:
                guiText.text = EconomyManager.Instance.GameEconomy.ToString("F0");
                break;
            case CashType.Gems:
                guiText.text = EconomyManager.Instance.GameGems.ToString("F0");
                break;
        }
        
        
    }
}

}