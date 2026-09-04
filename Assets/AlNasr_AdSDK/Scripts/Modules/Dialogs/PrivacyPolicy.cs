

using AlNasrReactors.Modules.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace AlNasrReactors.Modules.Dialogs
{
    public sealed class PrivacyPolicy : MonoBehaviour
    {
        [SerializeField] Button _closeButton           = null;
        [SerializeField] Text   _contentText           = null;
        [SerializeField] Button _termsOfServicesButton = null;
        [SerializeField] Button _privacyPolicyButton   = null;

        private void Awake()
        {
            _closeButton.onClick.AddListener(CloseDialog);
            _contentText.text = $"{Application.productName}\nBuild Version: {AlNasrSDKSettings.Instance.Version} [{AlNasrSDKSettings.Instance.BuildNumber}]";
            _termsOfServicesButton.onClick.AddListener(OpenTermsOfServices);
            _privacyPolicyButton.onClick.AddListener(OpenPrivacyPolicy);
        }//Awake() end

        internal void OpenDialog() => gameObject.SetActive(true);

        private void CloseDialog() => gameObject.SetActive(false);

        private void OpenTermsOfServices() => Application.OpenURL(Base.AlNasrBase.TermsOfServicesURL);

        private void OpenPrivacyPolicy() => Application.OpenURL(Base.AlNasrBase.PrivacyPolicyURL);

    }//class end

}//namespace end