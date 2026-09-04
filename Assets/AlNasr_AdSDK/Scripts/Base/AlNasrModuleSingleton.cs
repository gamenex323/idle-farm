
using AlNasrReactors.Modules;
using UnityEngine;

namespace AlNasrReactors.Base
{
    public abstract class AlNasrModuleSingleton<T> : MonoBehaviour where T : Component
    {
        //===================================================
        // PRIVATE FIELDS
        //===================================================
        private static T _instance = null;

        //===================================================
        // PROPERTIES
        //===================================================
        internal static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType(typeof(T)) as T;

                    if (_instance == null)
                        new GameObject($"SDK~{typeof(T).Name}", typeof(T)).transform.SetParent(AlNasrAdsManager.Instance.transform);
                }//if end
                return _instance;
            }//get end
        }//Instance end

        //===================================================
        // METHODS
        //===================================================
        private void Awake()
        {
            if (_instance == null)
                _instance = this as T;
            else
                Destroy(gameObject);
        }//Awake() end

        private void OnDestroy() => _instance = null;

    }//class end

}//namespace end