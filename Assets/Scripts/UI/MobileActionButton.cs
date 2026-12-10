using UnityEngine;
using UnityEngine.EventSystems;
using UltimaQueda.Player;

namespace UltimaQueda.UI
{
    public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        private ThirdPersonMotor motor;
        private bool sprintButton;

        public void Configure(ThirdPersonMotor playerMotor, bool isSprintButton)
        {
            motor = playerMotor;
            sprintButton = isSprintButton;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (sprintButton && motor != null) motor.SetSprint(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (sprintButton && motor != null) motor.SetSprint(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!sprintButton && motor != null) motor.QueueJump();
        }
    }
}