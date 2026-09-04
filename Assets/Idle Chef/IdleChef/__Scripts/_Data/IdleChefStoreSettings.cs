using IdleChef;
using UnityEditor;
using UnityEngine;

namespace IdleChef
{


[CreateAssetMenu(fileName = "IdleChefInformation", menuName = "Scriptable/IdleChefInformation")]
public class IdleChefStoreSettings : ScriptableObject
{
    #region Singleton

    private static IdleChefStoreSettings _instance;

    // Public property to access the singleton instance
    public static IdleChefStoreSettings Instance
    {
        get
        {
            // If the instance doesn't exist yet, load it from the resources folder or create a new one
            if (_instance == null)
            {
                _instance = Resources.Load<IdleChefStoreSettings>("IdleChefInformation");

                // If it doesn't exist in resources, create a new one
                if (_instance == null)
                {
                    _instance = CreateInstance<IdleChefStoreSettings>();
                    // You can add initialization here if needed
                    // Example: _instance.Initialize();
#if UNITY_EDITOR
                    // If in the editor, create an asset in the project folder
                    AssetDatabase.CreateAsset(_instance, "Assets/Resources/IdleChefInformation.asset");
#endif
                }
            }

            // Return the instance
            return _instance;
        }
    }

    #endregion

    #region Store Information
    
   
    public enum TweenType
    {
        Scale,
        Jump,
        Move
    }

    public TweenType tweenType;
    
    [Space(10)]
    public float stackExchangeTime;
    public float tweenSpeed;
    public float cashDropSpeed;
    

    [Space(10)] 
    public Vector3 customerOffset;

    [Space(10)] public bool testingMode;


    #endregion

}

}