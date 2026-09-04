
namespace AlNasrReactors.Modules.Events
{
    /// <summary>
    /// Firebase Analytics event logging for ad impressions.
    /// Now uses AppLovin MAX as the unified mediation platform.
    /// </summary>
    internal class FirebaseEvents
    {
        /// <summary>
        /// Logs ad impression event to Firebase Analytics.
        /// Used for all ad formats through AppLovin MAX mediation.
        /// </summary>
        internal static void RevenuePaidEvent(MaxSdkBase.AdInfo impressionData)
        {
            double revenue = impressionData.Revenue;
            var impressionParameters = new[]
            {
                new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
                new Firebase.Analytics.Parameter("ad_source", impressionData.NetworkName),
                new Firebase.Analytics.Parameter("ad_unit_name", impressionData.AdUnitIdentifier),
                new Firebase.Analytics.Parameter("ad_format", impressionData.AdFormat),
                new Firebase.Analytics.Parameter("value", revenue),
                new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenue is sent in USD
            };
            Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
        }//RevenuePaidEvent() end

    }//class end
    
}//namespace end