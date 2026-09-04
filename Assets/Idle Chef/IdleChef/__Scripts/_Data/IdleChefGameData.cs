using IdleChef;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IdleChef
{
    
public static class IdleChefGameData
{
    public static string id => "Idle_Chef_Mart" + GetCurrentSceneIndex();
    
    public static void SetInt(string key , int value)
    {
        PlayerPrefs.SetInt(id + key,value);
    }
    public static int GetInt(string key, int value = 0)
    {
        return PlayerPrefs.GetInt(id + key, value);
    }
    public static void SetFloat(string key , float value)
    {
        PlayerPrefs.SetFloat(id + key,value);
    }
    public static float GetFloat(string key, float value = 0)
    {
        return PlayerPrefs.GetFloat(id + key, value);
    }

    public static void SetString(string key, string value)
    {
        PlayerPrefs.SetString(id + key, value);
    }

    public static string GetString(string key)
    {
        return PlayerPrefs.GetString(id + key);
    }
    public static void SetBool(string key, bool value)
    {
        int v = value ? 1 : 0;
        PlayerPrefs.SetInt(key, v);
    }
    public static bool GetBool(string key)
    {
        return PlayerPrefs.GetInt(key) > 0;
    }
    
    public static string GetCurrentSceneIndex()
    {
        return "_" + SceneManager.GetActiveScene().buildIndex.ToString();
    }
}

}