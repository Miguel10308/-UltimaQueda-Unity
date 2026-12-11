using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Netcode;
using Unity.Networking.Transport;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Services.Relay.Http;
using Unity.Services.Multiplayer;
using UltimaQueda.Gameplay;

namespace UltimaQueda.Networking
{
    /// <summary>
    /// Relay-backed host/join bootstrap for up to 30 clients including the host.
    /// Requires a linked Unity Gaming Services project and Relay enabled in its dashboard.
    /// </summary>
    public sealed class RelayMultiplayerManager : MonoBehaviour
    {
        public static RelayMultiplayerManager Instance { get; private set; }

        [SerializeField] private string connectionType = "dtls";
        public string JoinCode { get; private set; }
        public string Status { get; private set; } = "Desconectado";
        public event Action<string> StatusChanged;

        private NetworkManager networkManager;
        private GameObject runtimePlayerPrefab;
        private bool servicesReady;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateNetworkRuntime();
        }

        private void CreateNetworkRuntime()
        {
            var networkObject = new GameObject("UltimaQueda_NetworkManager");
            DontDestroyOnLoad(networkObject);
            networkManager = networkObject.AddComponent<NetworkManager>();
            var transport = networkObject.AddComponent<UnityTransport>();
            networkManager.NetworkConfig.NetworkTransport = transport;
            networkManager.NetworkConfig.MaxConnectedClients = BattleRoyaleMatchSettings.MaxPlayers;
            networkManager.NetworkConfig.ConnectionApproval = true;
            networkManager.ConnectionApprovalCallback = ApproveConnection;

            runtimePlayerPrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            runtimePlayerPrefab.name = "RuntimeNetworkPlayer";
            runtimePlayerPrefab.AddComponent<NetworkObject>();
            runtimePlayerPrefab.AddComponent<NetworkTransform>();
            runtimePlayerPrefab.AddComponent<NetworkPlayerMotor>();
            networkManager.AddNetworkPrefab(runtimePlayerPrefab);
            networkManager.NetworkConfig.PlayerPrefab = runtimePlayerPrefab;
            runtimePlayerPrefab.SetActive(false);
        }

        private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request,
            NetworkManager.ConnectionApprovalResponse response)
        {
            response.Approved = networkManager.ConnectedClientsIds.Count < BattleRoyaleMatchSettings.MaxPlayers;
            response.CreatePlayerObject = response.Approved;
            response.Pending = false;
            if (!response.Approved) response.Reason = "Partida cheia.";
        }

        private async Task EnsureServicesAsync()
        {
            if (!servicesReady)
            {
                await UnityServices.InitializeAsync();
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                servicesReady = true;
            }
        }

        public async void CreateRoom(BattleRoyaleTeamMode mode)
        {
            try
            {
                SetStatus("Preparando partida...");
                await EnsureServicesAsync();
                if (networkManager.IsListening) throw new InvalidOperationException("Você já está conectado a uma partida.");

                int teamSize = BattleRoyaleMatchSettings.GetTeamSize(mode);
                var allocation = await RelayService.Instance.CreateAllocationAsync(
                    BattleRoyaleMatchSettings.MaxPlayers - 1);
                var relayData = AllocationUtils.ToRelayServerData(allocation, connectionType);
                networkManager.GetComponent<UnityTransport>().SetRelayServerData(relayData);
                JoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

                networkManager.NetworkConfig.MaxConnectedClients = BattleRoyaleMatchSettings.MaxPlayers;
                if (!networkManager.StartHost()) throw new InvalidOperationException("Não foi possível iniciar o host.");
                SetStatus("Sala criada. Código: " + JoinCode + " | Modo: " + mode + " | Equipe: " + teamSize);
            }
            catch (Exception exception)
            {
                SetStatus("Falha ao criar sala: " + exception.Message);
            }
        }

        public async void JoinRoom(string joinCode)
        {
            try
            {
                SetStatus("Entrando na partida...");
                await EnsureServicesAsync();
                if (networkManager.IsListening) throw new InvalidOperationException("Você já está conectado a uma partida.");
                if (string.IsNullOrWhiteSpace(joinCode)) throw new ArgumentException("Digite o código da sala.");

                var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode.Trim().ToUpperInvariant());
                var relayData = AllocationUtils.ToRelayServerData(allocation, connectionType);
                networkManager.GetComponent<UnityTransport>().SetRelayServerData(relayData);
                if (!networkManager.StartClient()) throw new InvalidOperationException("Não foi possível conectar ao host.");
                JoinCode = joinCode.Trim().ToUpperInvariant();
                SetStatus("Conectando à sala " + JoinCode + "...");
            }
            catch (Exception exception)
            {
                SetStatus("Falha ao entrar: " + exception.Message);
            }
        }

        public void LeaveRoom()
        {
            if (networkManager != null && networkManager.IsListening)
                networkManager.Shutdown();
            JoinCode = null;
            SetStatus("Você saiu da partida.");
        }

        private void SetStatus(string value)
        {
            Status = value;
            StatusChanged?.Invoke(value);
            Debug.Log("[Última Queda Multiplayer] " + value);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (networkManager != null && networkManager.IsListening) networkManager.Shutdown();
        }
    }
}
