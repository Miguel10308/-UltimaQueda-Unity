using UnityEngine;
using UnityEngine.UI;
using UltimaQueda.Networking;

namespace UltimaQueda.UI
{
    public class LoginController : MonoBehaviour
    {
        [SerializeField] private InputField usernameInput;
        [SerializeField] private InputField passwordInput;
        [SerializeField] private Text statusText;

        public void Configure(InputField username, InputField password, Text status)
        {
            usernameInput = username;
            passwordInput = password;
            statusText = status;
        }

        public void SubmitLogin()
        {
            if (usernameInput == null || passwordInput == null)
            {
                SetStatus("Campos de login não configurados.");
                return;
            }
            if (ApiClient.Instance == null)
            {
                SetStatus("ApiClient não foi configurado na cena.");
                return;
            }
            SetStatus("Conectando...");
            StartCoroutine(ApiClient.Instance.Login(usernameInput.text, passwordInput.text,
                response => SetStatus("Conectado: " + response.player.username),
                error => SetStatus(error)));
        }

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}