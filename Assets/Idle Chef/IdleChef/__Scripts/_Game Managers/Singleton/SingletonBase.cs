using IdleChef;
using UnityEngine;

namespace IdleChef
{


public class SingletonBase<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    // Boolean flag to determine whether to destroy the instance on scene load
    public bool dontDestroyOnLoad = true;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<T>();

                if (instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(T).Name);
                    instance = singletonObject.AddComponent<T>();

                    if (instance.GetComponent<SingletonBase<T>>().dontDestroyOnLoad)
                    {
                        DontDestroyOnLoad(singletonObject);
                    }
                }
            }
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)
        {
            instance = this as T;

            if (dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
}