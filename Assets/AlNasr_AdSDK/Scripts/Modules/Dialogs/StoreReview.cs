

using UnityEngine;
using AlNasrReactors.Modules.Events;

#if UNITY_ANDROID
using Google.Play.Review;
#endif

namespace AlNasrReactors.Modules.Dialogs
{
    public class StoreReview : MonoBehaviour
    {
        //===================================================
        // METHODS
        //===================================================
        internal void RateUs()
        { 

#if UNITY_ANDROID
            RequestReview();
#endif

#if UNITY_IOS || UNITY_IPHONE
            UnityEngine.iOS.Device.RequestStoreReview();
#endif

        }//RateUs() end

#if UNITY_ANDROID

        private void RequestReview()
        {
            // StartCoroutine(AndroidReview());
            var reviewManager = new ReviewManager();

            // start preloading the review prompt in the background
            var playReviewInfoAsyncOperation = reviewManager.RequestReviewFlow();

            // define a callback after the preloading is done
            playReviewInfoAsyncOperation.Completed += playReviewInfoAsync =>
            {
                if (playReviewInfoAsync.Error == ReviewErrorCode.NoError)
                {
                    // display the review prompt
                    var playReviewInfo = playReviewInfoAsync.GetResult();
                    reviewManager.LaunchReviewFlow(playReviewInfo);
                }//if end
                else
                {
                    // handle error when loading review prompt
                    AlNasrLogs.ShowError(playReviewInfoAsync.Error.ToString());
                }//else end
            };//Callback end
        }//RequestReview() end

#endif

    }//class end

}//namespace end