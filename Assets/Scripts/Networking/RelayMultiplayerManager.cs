using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UltimaQueda.Gameplay;

namespace UltimaQueda.Networking
{
    public sealed class RelayMultiplayerManager : MonoBehaviour
    {
        public static RelayMultiplayerManager Instance { get; private set; }
        [SerializeField] private GameObject networkPlayerPrefab;
        [SerializeField] private string connectionType = "dtls";
        public string JoinCode { get; private set; }
        public string Status { get; private set; } = "Desconectado";
        public BattleRoyaleTeamMode SelectedMode { get; private set; } = BattleRoyaleTeamMode.Solo;
        public event Action<string> StatusChanged;
        public event Action<NetworkPlayerMotor> LocalPlayerReady;
        private NetworkManager networkManager;
        private bool servicesReady;
        private bool initialized;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize(GameObject playerPrefab)
        {
            if (initialized) return;
            networkPlayerPrefab = playerPrefab != null ? playerPrefab : Resources.Load<GameObject>("NetworkPlayer");
            if (networkPlayerPrefab == null)
            {
                SetStatus("Prefab de rede ausente. Execute Ultima Queda > Criar prefab de rede no Editor.");
                return;
            }
            var go = new GameObject("UltimaQueda_NetworkManager");
            DontDestroyOnLoad(go);
            networkManager = go.AddComponent<NetworkManager>();
            var transport = go.AddComponent<UnityTransport>();
            networkManager.NetworkConfig.NetworkTransport = transport;
            networkManager.NetworkConfig.MaxConnectedClients = BattleRoyaleMatchSettings.MaxPlayers;
            networkManager.NetworkConfig.ConnectionApproval = true;
            networkManager.NetworkConfig.PlayerPrefab = networkPlayerPrefab;
            networkManager.ConnectionApprovalCallback = ApproveConnection;
            networkManager.OnClientConnectedCallback += HandleClientConnected;
            initialized = true;
        }

        private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            response.Approved = networkManager.ConnectedClientsIds.Count < BattleRoyaleMatchSettings.MaxPlayers;
            response.CreatePlayerObject = response.Approved;
            response.Pending = false;
            if (!response.Approved) response.Reason = "Partida cheia.";
        }

        private void HandleClientConnected(ulong clientId)
        {
            if (!networkManager.IsServer) return;
            if (networkManager.ConnectedClients.TryGetValue(clientId, out var client) && client.PlayerObject != null)
            {
                var player = client.PlayerObject.GetComponent<NetworkPlayerMotor>();
                if (player != null)
                {
                    int index = 0;
                    foreach (ulong connectedId in networkManager.ConnectedClientsIds)
                    {
                        if (connectedId == clientId) break;
                        index++;
                    }
                    player.SetTeamOnServer(index / BattleRoyaleMatchSettings.GetTeamSize(SelectedMode));
                    if (player.IsOwner) LocalPlayerReady?.Invoke(player);
                }
            }
        }

        public void NotifyLocalPlayer(NetworkPlayerMotor player)
        {
            if (player != null && player.IsOwner) LocalPlayerReady?.Invoke(player);
        }

        private async Task EnsureServicesAsync()
        {
            if (servicesReady) return;
            await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            servicesReady = true;
        }

        public async void CreateRoom(BattleRoyaleTeamMode mode)
        {
            try
            {
                if (!initialized) throw new InvalidOperationException("Prefab de rede não configurado.");
                if (networkManager.IsListening) throw new InvalidOperationException("Você já está conectado.");
                SelectedMode = mode;
                SetStatus("Preparando sala " + mode + "...");
                await EnsureServicesAsync();
                var allocation = await RelayService.Instance.CreateAllocationAsync(BattleRoyaleMatchSettings.MaxPlayers - 1);
                networkManager.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
                JoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                if (!networkManager.StartHost()) throw new InvalidOperationException("Não foi possível iniciar o host.");
                SetStatus("Sala " + mode + " criada. Código: " + JoinCode);
                if (networkManager.LocalClient?.PlayerObject != null)
                {
                    var player = networkManager.LocalClient.PlayerObject.GetComponent<NetworkPlayerMotor>();
                    if (player != null) { player.SetTeamOnServer(0); LocalPlayerReady?.Invoke(player); }
                }
            }
            catch (Exception e) { SetStatus("Erro ao criar sala: " + e.Message); }
        }

        public async void JoinRoom(string code)
        {
            try
            {
                if (!initialized) throw new InvalidOperationException("Prefab de rede não configurado.");
                if (networkManager.IsListening) throw new InvalidOperationException("Você já está conectado.");
                if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Digite o código da sala.");
                SetStatus("Entrando na sala...");
                await EnsureServicesAsync();
                var allocation = await RelayService.Instance.JoinAllocationAsync(code.Trim().ToUpperInvariant());
                networkManager.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
                if (!networkManager.StartClient()) throw new InvalidOperationException("Não foi possível conectar.");
                JoinCode = code.Trim().ToUpperInvariant();
                SetStatus("Conectando à sala " + JoinCode + "...");
            }
            catch (Exception e) { SetStatus("Erro ao entrar: " + e.Message); }
        }

        public void LeaveRoom()
        {
            if (networkManager != null && networkManager.IsListening) networkManager.Shutdown();
            JoinCode = null;
            SetStatus("Você saiu da sala.");
        }

        private void SetStatus(string value)
        {
            Status = value;
            StatusChanged?.Invoke(value);
            Debug.Log("[Última Queda] " + value);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (networkManager != null)
            {
                networkManager.OnClientConnectedCallback -= HandleClientConnected;
                if (networkManager.IsListening) networkManager.Shutdown();
            }
        }
    }
}