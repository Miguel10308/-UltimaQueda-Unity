using UnityEngine;
using UnityEngine.EventSystems;
using UltimaQueda.Player;
using UltimaQueda.Networking;

namespace UltimaQueda.UI
{
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 85f;
        private ThirdPersonMotor localMotor;
        private NetworkPlayerMotor networkMotor;
        public void Configure(ThirdPersonMotor motor, RectTransform knob) { localMotor=motor; networkMotor=null; handle=knob; }
        public void Configure(NetworkPlayerMotor motor, RectTransform knob) { networkMotor=motor; localMotor=null; handle=knob; }
        public void OnPointerDown(PointerEventData e) { OnDrag(e); }
        public void OnDrag(PointerEventData e)
        {
            var rect = transform as RectTransform;
            if (rect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out Vector2 p)) return;
            Vector2 input=Vector2.ClampMagnitude(p/radius,1f);
            if(handle!=null) handle.anchoredPosition=input*radius;
            if(networkMotor!=null) networkMotor.SetMove(input); else if(localMotor!=null) localMotor.SetMove(input);
        }
        public void OnPointerUp(PointerEventData e)
        {
            if(handle!=null) handle.anchoredPosition=Vector2.zero;
            if(networkMotor!=null) networkMotor.SetMove(Vector2.zero); else if(localMotor!=null) localMotor.SetMove(Vector2.zero);
        }
    }
}