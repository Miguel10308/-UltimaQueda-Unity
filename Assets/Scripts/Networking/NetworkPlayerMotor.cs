using UnityEngine;
using Unity.Netcode;

namespace UltimaQueda.Networking
{
    /// <summary>
    /// Starter network movement: the owning client sends input; the host simulates
    /// and NetworkTransform replicates the result. Replace capsule prefab with the
    /// imported soldier prefab after its NetworkObject setup is validated.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkPlayerMotor : NetworkBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float gravity = -18f;
        private CharacterController controller;
        private Vector2 ownerInput;
        private Vector2 serverInput;
        private float verticalVelocity;
        private float sendTimer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public override void OnNetworkSpawn()
        {
            if (!IsOwner) enabled = false;
        }

        public void SetMove(Vector2 input)
        {
            ownerInput = Vector2.ClampMagnitude(input, 1f);
        }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) return;
            sendTimer += Time.deltaTime;
            if (sendTimer >= 0.05f)
            {
                sendTimer = 0f;
                SubmitInputServerRpc(ownerInput);
            }
        }

        [ServerRpc]
        private void SubmitInputServerRpc(Vector2 input)
        {
            serverInput = Vector2.ClampMagnitude(input, 1f);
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
            controller.Move((direction * moveSpeed + Vector3.up * verticalVelocity) * Time.fixedDeltaTime);
        }
    }
}
