using System;
using UnityEngine;

namespace IdleChef
{
    // [2x] Timed income multiplier. Activated by the 2x Cash rewarded button; read by InGameCashCounter.
    public static class IncomeBoost
    {
        private static float _endTime = -1f;

        public static event Action OnChanged;

        public static bool IsActive => Time.unscaledTime < _endTime;
        public static float Multiplier => IsActive ? 2f : 1f;
        public static float Remaining => Mathf.Max(0f, _endTime - Time.unscaledTime);

        public static void Activate(float seconds)
        {
            // watching again while active extends the boost instead of resetting it
            _endTime = Mathf.Max(_endTime, Time.unscaledTime) + seconds;
            OnChanged?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _endTime = -1f;
            OnChanged = null;
        }
    }
}
