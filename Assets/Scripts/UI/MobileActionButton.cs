using UnityEngine;
using UnityEngine.EventSystems;
using UltimaQueda.Player;
using UltimaQueda.Networking;

namespace UltimaQueda.UI
{
    public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        private ThirdPersonMotor localMotor;
        private NetworkPlayerMotor networkMotor;
        private bool sprintButton;
        public void Configure(ThirdPersonMotor motor,bool sprint) { localMotor=motor; networkMotor=null; sprintButton=sprint; }
        public void Configure(NetworkPlayerMotor motor,bool sprint) { networkMotor=motor; localMotor=null; sprintButton=sprint; }
        public void OnPointerDown(PointerEventData e) { if(sprintButton) { if(networkMotor!=null) networkMotor.SetSprint(true); else if(localMotor!=null) localMotor.SetSprint(true); } }
        public void OnPointerUp(PointerEventData e) { if(sprintButton) { if(networkMotor!=null) networkMotor.SetSprint(false); else if(localMotor!=null) localMotor.SetSprint(false); } }
        public void OnPointerClick(PointerEventData e) { if(!sprintButton) { if(networkMotor!=null) networkMotor.QueueJump(); else if(localMotor!=null) localMotor.QueueJump(); } }
    }
}