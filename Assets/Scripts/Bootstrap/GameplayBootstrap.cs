using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UltimaQueda.Player;
using UltimaQueda.UI;

namespace UltimaQueda.Bootstrap
{
    // Protótipo inicial: cria cenário, personagem, câmera e controles móveis em runtime.
    public class GameplayBootstrap : MonoBehaviour
    {
        [Header("Modelo 3D")]
        [SerializeField] private GameObject characterModelPrefab;

        private ThirdPersonMotor motor;
        private Camera gameCamera;

        private void Awake()
        {
            CreateWorld();
            CreatePlayer();
            CreateControls();
        }

        private void CreateWorld()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "TrainingGround";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.GetComponent<Renderer>().material.color = new Color(0.20f, 0.28f, 0.22f);

            var lightObject = new GameObject("Sun");
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private void CreatePlayer()
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1.1f, 0f);

            var characterController = player.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.42f;
            characterController.center = Vector3.zero;
            motor = player.AddComponent<ThirdPersonMotor>();
            player.AddComponent<ThirdPersonAnimationDriver>();

            if (characterModelPrefab != null)
            {
                var visual = Instantiate(characterModelPrefab, player.transform);
                visual.name = "CharacterVisual";
                visual.transform.localPosition = Vector3.down;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;

                var animator = visual.GetComponentInChildren<Animator>();
                if (animator == null)
                    Debug.LogWarning("O modelo 3D foi atribuído, mas não contém Animator. Configure um Animator Controller para habilitar animações.");
            }
            else
            {
                Debug.LogWarning("Nenhum modelo 3D atribuído em Character Model Prefab. O jogador ficará invisível até um prefab real ser ligado no Inspector.");
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            gameCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<ThirdPersonCamera>();
            follow.SetTarget(player.transform);
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 3f, -5f);
        }

        private void CreateControls()
        {
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasObject = new GameObject("MobileControls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            var joystick = MakeImage(canvas.transform, "Joystick", new Vector2(0.15f, 0.16f), new Vector2(220f, 220f),
                new Color(1f, 1f, 1f, 0.22f));
            var handle = MakeImage(joystick.transform, "Handle", new Vector2(0.5f, 0.5f), new Vector2(90f, 90f),
                new Color(1f, 1f, 1f, 0.55f));
            joystick.AddComponent<MobileJoystick>().Configure(motor, handle.GetComponent<RectTransform>());

            var jump = MakeImage(canvas.transform, "JumpButton", new Vector2(0.88f, 0.17f), new Vector2(150f, 150f),
                new Color(0.12f, 0.58f, 0.95f, 0.75f));
            MakeLabel(jump.transform, "PULAR");
            jump.AddComponent<MobileActionButton>().Configure(motor, false);

            var sprint = MakeImage(canvas.transform, "SprintButton", new Vector2(0.76f, 0.31f), new Vector2(130f, 130f),
                new Color(0.18f, 0.72f, 0.42f, 0.75f));
            MakeLabel(sprint.transform, "CORRER");
            sprint.AddComponent<MobileActionButton>().Configure(motor, true);
        }

        private GameObject MakeImage(Transform parent, string name, Vector2 anchor, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private void MakeLabel(Transform parent, string value)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var label = go.GetComponent<Text>();
            label.text = value;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.fontSize = 24;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
    }
}
