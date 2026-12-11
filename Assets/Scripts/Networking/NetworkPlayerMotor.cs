using UnityEngine;
using Unity.Netcode;

namespace UltimaQueda.Networking
{
    /// <summary>
    /// Starter authoritative movement. The owner sends input; the host simulates
    /// movement and NetworkTransform replicates it to all connected clients.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkPlayerMotor : NetworkBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float sprintSpeed = 5.5f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float jumpHeight = 1.1f;

        private CharacterController controller;
        private Vector2 ownerInput;
        private Vector2 serverInput;
        private bool ownerSprint;
        private bool serverSprint;
        private bool ownerJump;
        private float verticalVelocity;
        private float sendTimer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public override void OnNetworkSpawn()
        {
            // The runtime source prefab is hidden; spawned network copies are visible.
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
                renderer.enabled = true;
        }

        public void SetMove(Vector2 input) { ownerInput = Vector2.ClampMagnitude(input, 1f); }
        public void SetSprint(bool held) { ownerSprint = held; }
        public void QueueJump() { ownerJump = true; }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) return;
            sendTimer += Time.deltaTime;
            if (sendTimer >= 0.05f || ownerJump)
            {
                sendTimer = 0f;
                SubmitInputServerRpc(ownerInput, ownerSprint, ownerJump);
                ownerJump = false;
            }
        }

        [ServerRpc]
        private void SubmitInputServerRpc(Vector2 input, bool sprint, bool jump)
        {
            serverInput = Vector2.ClampMagnitude(input, 1f);
            serverSprint = sprint;
            if (jump && controller != null && controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void FixedUpdate()
        {
            if (!IsSpawned || !IsServer || controller == null) return;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.fixedDeltaTime;
            Vector3 direction = new Vector3(serverInput.x, 0f, serverInput.y);
            if (direction.sqrMagnitude > 1f) direction.Normalize();
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            float speed = serverSprint ? sprintSpeed : moveSpeed;
            controller.Move((direction * speed + Vector3.up * verticalVelocity) * Time.fixedDeltaTime);
        }
    }
}