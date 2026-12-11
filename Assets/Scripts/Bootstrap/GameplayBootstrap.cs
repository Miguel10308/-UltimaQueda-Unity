using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UltimaQueda.Player;
using UltimaQueda.UI;
using UltimaQueda.Networking;
using UltimaQueda.Gameplay;

namespace UltimaQueda.Bootstrap
{
    public class GameplayBootstrap : MonoBehaviour
    {
        [SerializeField] private GameObject networkPlayerPrefab;
        private ThirdPersonCamera cameraFollow;
        private MobileJoystick joystick;
        private MobileActionButton jumpButton, sprintButton;
        private InputField joinCode;
        private Text statusText, codeText;

        private void Awake()
        {
            TrainingMapBuilder.Build();
            CreateCamera();
            CreateControls();
            CreateLobbyUI();
            var manager = new GameObject("RelayMultiplayerManager").AddComponent<RelayMultiplayerManager>();
            manager.LocalPlayerReady += AttachLocalPlayer;
            manager.StatusChanged += UpdateStatus;
            manager.Initialize(networkPlayerPrefab);
        }

        private void CreateCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag="MainCamera";
            go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            cameraFollow=go.AddComponent<ThirdPersonCamera>();
            go.transform.position=new Vector3(0,3,-5);
        }

        private void AttachLocalPlayer(NetworkPlayerMotor player)
        {
            cameraFollow.SetTarget(player.transform);
            RectTransform knob=joystick.transform.Find("Handle") as RectTransform;
            joystick.Configure(player,knob);
            jumpButton.Configure(player,false);
            sprintButton.Configure(player,true);
        }

        private void UpdateStatus(string status)
        {
            if(statusText!=null) statusText.text=status;
            if(codeText!=null) codeText.text=RelayMultiplayerManager.Instance==null || string.IsNullOrEmpty(RelayMultiplayerManager.Instance.JoinCode) ? "" : "Código: "+RelayMultiplayerManager.Instance.JoinCode;
        }

        private void CreateControls()
        {
            if(EventSystem.current==null) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var canvasGO=new GameObject("MobileControls",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920);
            var baseJoy=Image(canvas.transform,"Joystick",new Vector2(.15f,.16f),new Vector2(220,220),new Color(1,1,1,.22f));
            var knob=Image(baseJoy.transform,"Handle",new Vector2(.5f,.5f),new Vector2(90,90),new Color(1,1,1,.55f));
            joystick=baseJoy.AddComponent<MobileJoystick>(); joystick.Configure((ThirdPersonMotor)null,knob.GetComponent<RectTransform>());
            var jump=Image(canvas.transform,"Jump",new Vector2(.88f,.17f),new Vector2(150,150),new Color(.12f,.58f,.95f,.75f)); Label(jump.transform,"PULAR");
            jumpButton=jump.AddComponent<MobileActionButton>(); jumpButton.Configure((ThirdPersonMotor)null,false);
            var sprint=Image(canvas.transform,"Sprint",new Vector2(.76f,.31f),new Vector2(130,130),new Color(.18f,.72f,.42f,.75f)); Label(sprint.transform,"CORRER");
            sprintButton=sprint.AddComponent<MobileActionButton>(); sprintButton.Configure((ThirdPersonMotor)null,true);
        }

        private void CreateLobbyUI()
        {
            Transform canvas=GameObject.Find("MobileControls").transform;
            Button solo=Button(canvas,"SOLO",new Vector2(.18f,.91f)); solo.onClick.AddListener(()=>Create(BattleRoyaleTeamMode.Solo));
            Button duo=Button(canvas,"DUO",new Vector2(.36f,.91f)); duo.onClick.AddListener(()=>Create(BattleRoyaleTeamMode.Duo));
            Button squad=Button(canvas,"SQUAD",new Vector2(.54f,.91f)); squad.onClick.AddListener(()=>Create(BattleRoyaleTeamMode.Squad));
            joinCode=Input(canvas,new Vector2(.75f,.91f));
            Button join=Button(canvas,"ENTRAR",new Vector2(.92f,.91f)); join.onClick.AddListener(()=>RelayMultiplayerManager.Instance?.JoinRoom(joinCode.text));
            statusText=Text(canvas,"Aguardando",new Vector2(.5f,.85f),new Vector2(850,45));
            codeText=Text(canvas,"",new Vector2(.5f,.81f),new Vector2(850,45));
            Button leave=Button(canvas,"SAIR",new Vector2(.92f,.75f)); leave.onClick.AddListener(()=>RelayMultiplayerManager.Instance?.LeaveRoom());
        }

        private void Create(BattleRoyaleTeamMode mode) { RelayMultiplayerManager.Instance?.CreateRoom(mode); }

        private GameObject Image(Transform parent,string name,Vector2 anchor,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
            var r=go.GetComponent<RectTransform>(); r.anchorMin=anchor;r.anchorMax=anchor;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=size;
            go.GetComponent<Image>().color=color;return go;
        }
        private Button Button(Transform parent,string value,Vector2 anchor)
        {
            var go=Image(parent,value,new Vector2(anchor.x,anchor.y),new Vector2(145,58),new Color(.08f,.2f,.29f,.9f));
            var b=go.AddComponent<Button>(); Label(go.transform,value,19); return b;
        }
        private InputField Input(Transform parent,Vector2 anchor)
        {
            var go=Image(parent,"JoinCode",anchor,new Vector2(180,58),Color.white);var field=go.AddComponent<InputField>();field.targetGraphic=go.GetComponent<Image>();
            var text=Text(go.transform,"",new Vector2(.5f,.5f),new Vector2(170,52));text.color=Color.black;field.textComponent=text;
            var placeholder=Text(go.transform,"CÓDIGO",new Vector2(.5f,.5f),new Vector2(170,52));placeholder.color=Color.gray;field.placeholder=placeholder;return field;
        }
        private Text Text(Transform parent,string value,Vector2 anchor,Vector2 size)
        {
            var go=new GameObject("Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
            var r=go.GetComponent<RectTransform>();r.anchorMin=anchor;r.anchorMax=anchor;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=size;
            var t=go.GetComponent<Text>();t.text=value;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;t.fontSize=21;t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");return t;
        }
        private void Label(Transform parent,string value,int size=24) { Text(parent,value,new Vector2(.5f,.5f),new Vector2(170,60)).fontSize=size; }
    }
}