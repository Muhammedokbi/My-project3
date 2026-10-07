using Alteruna.Multiplayer.Core.MethodArguments;
using Alteruna.Multiplayer.Unity;
using Alteruna.Multiplayer.Unity.EventArgument;
using UnityEngine;

namespace AlterunaFPS
{
    /// <summary>Starts a two-player private online room for the Host or Join menu choice.</summary>
    public class GameInitRead : CommunicationBridge
    {
        private const ushort DuoRoomPin = 4242;
        private bool _roomFlowStarted;
        private string _connectionStatus = "Connecting...";

        private void Start()
        {
            _connectionStatus = GameInitSet.Host
                ? "Host is creating the room. Ask your friend to press Join."
                : "Searching for the host. The host should start first.";

            if (Multiplayer == null)
                Multiplayer = FindAnyObjectByType<MultiplayerManager>();

            if (Multiplayer == null)
            {
                Debug.LogError("MultiplayerManager is missing from the Multiplayer scene.");
                _connectionStatus = "Multiplayer service was not found.";
                return;
            }

            Multiplayer.OnRoomJoined.AddListener(OnJoin);

            if (GameInitSet.Host)
            {
                Multiplayer.OnConnected.AddListener(HostConnected);
                Multiplayer.Host();
                if (Multiplayer.IsConnected)
                    CreateDuoRoom(Multiplayer);
            }
            else
            {
                Multiplayer.OnConnected.AddListener(ClientConnected);
                if (Multiplayer.IsConnected)
                    JoinDuoRoom(Multiplayer);
            }
        }

        private void HostConnected(ConnectedEvent args)
        {
            args.Controller.OnConnected.RemoveListener(HostConnected);
            CreateDuoRoom(args.Controller);
        }

        private void CreateDuoRoom(MultiplayerManager manager)
        {
            if (_roomFlowStarted || manager.InRoom)
                return;

            _roomFlowStarted = true;
            _connectionStatus = "Creating the private two-player room...";
            manager.CreateRoom(new RoomArgs
            {
                DisplayName = "Private Duo",
                MaxUsers = 2,
                Private = true,
                PinCode = DuoRoomPin,
                JoinRoom = true,
                OnDemand = true
            });
        }

        private void ClientConnected(ConnectedEvent args)
        {
            args.Controller.OnConnected.RemoveListener(ClientConnected);
            JoinDuoRoom(args.Controller);
        }

        private void JoinDuoRoom(MultiplayerManager manager)
        {
            if (_roomFlowStarted || manager.InRoom)
                return;

            _roomFlowStarted = true;
            _connectionStatus = "Searching for room PIN 4242...";
            manager.JoinMatchmaking(DuoRoomPin);
        }

        private void OnJoin(RoomJoinedEvent args)
        {
            args.Controller.OnRoomJoined.RemoveListener(OnJoin);
            _connectionStatus = "Connected. Your friend can join with PIN 4242.";
        }

        private void OnGUI()
        {
            const float width = 520f;
            const float height = 118f;
            Rect area = new Rect(18f, 18f, width, height);
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label("TWO PLAYER ONLINE", GUI.skin.label);
            GUILayout.Label("ROOM CODE / PIN: 4242", GUI.skin.label);
            GUILayout.Label("Friend: choose Multiplayer > Join. The code is used automatically.", GUI.skin.label);
            GUILayout.Label(_connectionStatus, GUI.skin.label);
            GUILayout.EndArea();
        }
    }
}