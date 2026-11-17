using UnityEngine;

public class GameUpdate : MonoBehaviour
{
    public void OnUpdateButtonPressed()
    {
        Application.OpenURL($"market://details?id={Application.identifier}");
    }
}
