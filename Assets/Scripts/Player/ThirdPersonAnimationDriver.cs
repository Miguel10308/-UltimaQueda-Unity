using UnityEngine;

namespace UltimaQueda.Player
{
    /// <summary>
    /// Feeds movement values into an Animator on the player or any child.
    /// Add this component to the Player root after importing the character FBX.
    /// The Animator Controller should define: Speed (float), IsGrounded (bool),
    /// VerticalSpeed (float), and Sprint (bool).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private float dampTime = 0.12f;
        [SerializeField] private float sprintSpeedThreshold = 4.0f;
        [SerializeField] private bool disableRootMotion = true;

        private CharacterController characterController;
        private int speedHash;
        private int groundedHash;
        private int verticalSpeedHash;
        private int sprintHash;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (characterAnimator == null)
                characterAnimator = GetComponentInChildren<Animator>();

            speedHash = Animator.StringToHash("Speed");
            groundedHash = Animator.StringToHash("IsGrounded");
            verticalSpeedHash = Animator.StringToHash("VerticalSpeed");
            sprintHash = Animator.StringToHash("Sprint");

            if (characterAnimator != null && disableRootMotion)
                characterAnimator.applyRootMotion = false;
        }

        private void Update()
        {
            if (characterAnimator == null || characterController == null)
                return;

            Vector3 velocity = characterController.velocity;
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            float speed = horizontalVelocity.magnitude;

            SetFloatIfPresent(speedHash, speed);
            SetBoolIfPresent(groundedHash, characterController.isGrounded);
            SetFloatIfPresent(verticalSpeedHash, velocity.y);
            SetBoolIfPresent(sprintHash, speed >= sprintSpeedThreshold);
        }

        private void SetFloatIfPresent(int hash, float value)
        {
            if (HasParameter(hash, AnimatorControllerParameterType.Float))
                characterAnimator.SetFloat(hash, value, dampTime, Time.deltaTime);
        }

        private void SetBoolIfPresent(int hash, bool value)
        {
            if (HasParameter(hash, AnimatorControllerParameterType.Bool))
                characterAnimator.SetBool(hash, value);
        }

        private bool HasParameter(int hash, AnimatorControllerParameterType type)
        {
            foreach (AnimatorControllerParameter parameter in characterAnimator.parameters)
                if (parameter.nameHash == hash && parameter.type == type)
                    return true;
            return false;
        }
    }
}
