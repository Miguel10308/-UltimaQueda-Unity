using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace UltimaQueda.Networking
{
    public class ApiClient : MonoBehaviour
    {
        public static ApiClient Instance { get; private set; }
        [SerializeField] private string baseUrl = "https://ultima-queda.onrender.com";
        public string AccessToken { get; private set; }
        public PlayerDto CurrentPlayer { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public IEnumerator Login(string username, string password, Action<LoginResponse> onSuccess, Action<string> onError)
        {
            var body = JsonUtility.ToJson(new LoginRequest { username = username, password = password });
            using (var request = new UnityWebRequest(baseUrl + "/api/auth/login", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 20;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(ReadApiError(request.downloadHandler.text, request.error));
                    yield break;
                }

                LoginResponse response;
                try { response = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text); }
                catch (Exception) { onError?.Invoke("Resposta de login inválida."); yield break; }

                if (response == null || string.IsNullOrEmpty(response.token) || response.player == null)
                {
                    onError?.Invoke("O servidor não retornou os dados esperados.");
                    yield break;
                }
                AccessToken = response.token;
                CurrentPlayer = response.player;
                onSuccess?.Invoke(response);
            }
        }

        public IEnumerator ValidateSession(Action<string> onSuccess, Action<string> onError)
        {
            if (string.IsNullOrEmpty(AccessToken)) { onError?.Invoke("Faça login primeiro."); yield break; }
            using (var request = UnityWebRequest.Get(baseUrl + "/api/auth/me"))
            {
                request.SetRequestHeader("Authorization", "Bearer " + AccessToken);
                request.timeout = 20;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(ReadApiError(request.downloadHandler.text, request.error));
                    yield break;
                }
                onSuccess?.Invoke(request.downloadHandler.text);
            }
        }

        // Recebe JSON de gameData já serializado. Não inventa nem redefine campos do progresso.
        public IEnumerator SaveGameDataJson(string gameDataJson, Action onSuccess, Action<string> onError)
        {
            if (string.IsNullOrEmpty(AccessToken)) { onError?.Invoke("Faça login primeiro."); yield break; }
            if (string.IsNullOrEmpty(gameDataJson) || gameDataJson[0] != '{')
            { onError?.Invoke("O progresso precisa ser um objeto JSON."); yield break; }

            string body = "{\"gameData\":" + gameDataJson + "}";
            using (var request = new UnityWebRequest(baseUrl + "/api/game/save", "PUT"))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Authorization", "Bearer " + AccessToken);
                request.timeout = 20;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke(ReadApiError(request.downloadHandler.text, request.error));
                    yield break;
                }
                onSuccess?.Invoke();
            }
        }

        private static string ReadApiError(string json, string fallback)
        {
            if (!string.IsNullOrEmpty(json))
            {
                try { var parsed = JsonUtility.FromJson<ApiError>(json); if (parsed != null && !string.IsNullOrEmpty(parsed.error)) return parsed.error; }
                catch (Exception) { }
            }
            return string.IsNullOrEmpty(fallback) ? "Não foi possível comunicar com o servidor." : fallback;
        }
    }
}
