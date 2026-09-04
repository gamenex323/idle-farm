using UnityEngine;
using UnityEngine.Events;

public class OnEventTrigger : MonoBehaviour
{
    [Header("Unity Events")]
    public UnityEvent onEnableEvent;
    public UnityEvent onDisableEvent;
    public UnityEvent onDestroyEvent;

    private void OnEnable()
    {
        onEnableEvent?.Invoke();
    }

    private void OnDisable()
    {
        onDisableEvent?.Invoke();
    }

    private void OnDestroy()
    {
        onDestroyEvent?.Invoke();
    }

    /// <summary>
    /// Manually trigger any event from script or UI.
    /// </summary>
    public void TriggerEvent(UnityEvent customEvent)
    {
        customEvent?.Invoke();
    }
}
