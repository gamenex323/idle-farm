using IdleChef;
using UnityEngine;

namespace IdleChef
{
    public class MovementEnableDisable : MonoBehaviour
{
    private void OnEnable()
    {
        MainPlayer.Instance.SetPlayerMoveState(false);
    }

    private void OnDisable()
    {
        MainPlayer.Instance.SetPlayerMoveState(true);
    }
}

}