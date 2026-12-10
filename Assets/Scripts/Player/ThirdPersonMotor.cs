using UnityEngine;

namespace UltimaQueda.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float sprintSpeed = 5.2f;
        [SerializeField] private float turnSpeed = 540f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float jumpHeight = 1.15f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool sprintHeld;
        private bool jumpQueued;

        private void Awake() { controller = GetComponent<CharacterController>(); }

        // UI móvel pode chamar SetMove, SetSprint e QueueJump.
        public void SetMove(Vector2 input) { moveInput = Vector2.ClampMagnitude(input, 1f); }
        public void SetSprint(bool held) { sprintHeld = held; }
        public void QueueJump() { jumpQueued = true; }

        private void Update()
        {
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            Vector3 direction = Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpQueued = false;
            verticalVelocity.y += gravity * Time.deltaTime;

            float speed = sprintHeld ? sprintSpeed : walkSpeed;
            controller.Move((direction * speed + verticalVelocity) * Time.deltaTime);
        }
    }
}
