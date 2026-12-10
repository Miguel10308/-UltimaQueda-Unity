using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UltimaQueda.Networking;
using UltimaQueda.UI;

namespace UltimaQueda.Bootstrap
{
    // Monta uma tela de login simples em runtime para evitar depender de assets externos.
    public class LoginSceneBootstrap : MonoBehaviour
    {
        private Font font;

        private void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (ApiClient.Instance == null)
                new GameObject("ApiClient").AddComponent<ApiClient>();

            if (EventSystem.current == null)
            {
                var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                DontDestroyOnLoad(eventSystem);
            }

            BuildScreen();
        }

        private void BuildScreen()
        {
            var canvasObject = new GameObject("LoginCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            var background = MakePanel(canvas.transform, "Background", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1080, 1920), new Color(0.035f, 0.055f, 0.09f, 1f));
            MakeText(background.transform, "Title", "ÚLTIMA QUEDA", 68, new Vector2(0.5f, 0.78f), new Vector2(900, 120), Color.white, TextAnchor.MiddleCenter);
            MakeText(background.transform, "Subtitle", "ENTRAR NA CONTA", 32, new Vector2(0.5f, 0.68f), new Vector2(900, 70), new Color(0.55f, 0.78f, 1f), TextAnchor.MiddleCenter);

            var username = MakeInput(background.transform, "Username", "Usuário", new Vector2(0.5f, 0.56f));
            var password = MakeInput(background.transform, "Password", "Senha", new Vector2(0.5f, 0.46f));
            password.contentType = InputField.ContentType.Password;
            password.ForceLabelUpdate();

            var status = MakeText(background.transform, "Status", "Use uma conta de teste para validar a conexão.", 25, new Vector2(0.5f, 0.35f), new Vector2(900, 100), Color.white, TextAnchor.MiddleCenter);
            var button = MakeButton(background.transform, "LoginButton", "ENTRAR", new Vector2(0.5f, 0.25f));

            var controllerObject = new GameObject("LoginController");
            var controller = controllerObject.AddComponent<LoginController>();
            controller.Configure(username, password, status);
            button.onClick.AddListener(controller.SubmitLogin);
        }

        private GameObject MakePanel(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = pivot;
            rect.anchoredPosition = position; rect.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private Text MakeText(Transform parent, string name, string value, int size, Vector2 anchor, Vector2 dimensions, Color color, TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero; rect.sizeDelta = dimensions;
            var text = go.GetComponent<Text>();
            text.font = font; text.text = value; text.fontSize = size; text.color = color;
            text.alignment = alignment; text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private InputField MakeInput(Transform parent, string name, string placeholder, Vector2 anchor)
        {
            var go = MakePanel(parent, name, anchor, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 105), new Color(0.12f, 0.16f, 0.22f, 1f));
            var text = MakeText(go.transform, "Text", "", 32, new Vector2(0.5f, 0.5f), new Vector2(760, 75), Color.white, TextAnchor.MiddleLeft);
            var hint = MakeText(go.transform, "Placeholder", placeholder, 32, new Vector2(0.5f, 0.5f), new Vector2(760, 75), new Color(0.65f, 0.69f, 0.75f), TextAnchor.MiddleLeft);
            var input = go.AddComponent<InputField>();
            input.textComponent = text;
            input.placeholder = hint;
            input.targetGraphic = go.GetComponent<Image>();
            input.lineType = InputField.LineType.SingleLine;
            return input;
        }

        private Button MakeButton(Transform parent, string name, string label, Vector2 anchor)
        {
            var go = MakePanel(parent, name, anchor, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 115), new Color(0.05f, 0.42f, 0.78f, 1f));
            MakeText(go.transform, "Label", label, 38, new Vector2(0.5f, 0.5f), new Vector2(780, 90), Color.white, TextAnchor.MiddleCenter);
            var button = go.AddComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            return button;
        }
    }
}
