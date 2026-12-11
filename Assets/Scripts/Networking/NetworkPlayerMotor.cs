using UnityEngine;
using Unity.Netcode;

namespace UltimaQueda.Networking
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkPlayerMotor : NetworkBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float sprintSpeed = 5.5f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float jumpHeight = 1.1f;
        public NetworkVariable<int> TeamId = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private CharacterController controller;
        private Vector2 ownerInput, serverInput;
        private bool ownerSprint, serverSprint, ownerJump;
        private float verticalVelocity, sendTimer;

        private void Awake() { controller = GetComponent<CharacterController>(); }
        public override void OnNetworkSpawn()
        {
            if (IsOwner && RelayMultiplayerManager.Instance != null)
                RelayMultiplayerManager.Instance.NotifyLocalPlayer(this);
        }
        public void SetTeamOnServer(int teamId) { if (IsServer) TeamId.Value = teamId; }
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
            Vector3 dir = new Vector3(serverInput.x, 0f, serverInput.y);
            if (dir.sqrMagnitude > 1f) dir.Normalize();
            if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            controller.Move((dir * (serverSprint ? sprintSpeed : moveSpeed) + Vector3.up * verticalVelocity) * Time.fixedDeltaTime);
        }
    }
}