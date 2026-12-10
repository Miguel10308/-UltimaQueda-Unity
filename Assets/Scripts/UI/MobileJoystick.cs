using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UltimaQueda.Player;

namespace UltimaQueda.UI
{
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private float radius = 85f;

        public void Configure(ThirdPersonMotor playerMotor, RectTransform joystickHandle)
        {
            motor = playerMotor;
            handle = joystickHandle;
        }

        public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransform rect = transform as RectTransform;
            Vector2 local;
            if (rect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out local)) return;

            Vector2 input = Vector2.ClampMagnitude(local / radius, 1f);
            if (handle != null) handle.anchoredPosition = input * radius;
            if (motor != null) motor.SetMove(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (motor != null) motor.SetMove(Vector2.zero);
        }
    }
}