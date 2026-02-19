using TestTask.NonEditable;
using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestTask.Editable
{
    public static class ServerPacketsHandler
    {
        public static void LoginRequest(Packet packet)
        {
            string username = packet.ReadString();
            if (ServerMock.Instance == null) return;

            // Attempt to connect and get a unique Client ID
            var loginStatus = ServerMock.Instance.TryConnectClient(out int assignedId);

            // LOGIC FIX: ClientManager.cs expects 0 for success, but LoginResponse.Success is 1.
            int statusValue = (loginStatus.ResponseCode == LoginResponse.Success) ? 0 : 1;

            // 1. Send the login result back to the client immediately
            using (Packet response = new Packet(1))
            {
                response.Write(statusValue);
                response.Write(assignedId);
                ServerMock.Instance.PacketSenderServer.SendToClient(response);
            }

            // 2. If login was successful, immediately push the monster data
            if (statusValue == 0)
            {
                if (ServerMock.Instance.ServerMobsManager != null)
                {
                    // Synchronizes the current monster state with the new client
                    SendMonsterToClient(ServerMock.Instance.ServerMobsManager.MonsterData);
                    Debug.Log($"[SERVER] {username} logged in. Monster pushed.");
                }
            }
        }

        // Handles damage dealt by the client
        public static void HandleDamageRequest(Packet packet)
        {
            int monsterId = packet.ReadInt();
            float damage = packet.ReadFloat();

            // Apply damage to the authoritative data on the server side
            if (ServerMock.Instance.ServerMobsManager != null)
                ServerMock.Instance.ServerMobsManager.ApplyDamage(monsterId, damage);
        }

        // Handles the client's request for the list of server colors
        public static void HandleColorRequest(Packet packet)
        {
            if (ServerMock.Instance == null || ServerMock.Instance.ServerColors == null) return;

            // Get the list of colors from the server's data provider
            IEnumerable<Color> colors = ServerMock.Instance.ServerColors.GetServerColors();
            using (Packet response = new Packet(5))
            {
                List<Color> colorList = new List<Color>(colors);
                response.Write(colorList.Count); // Tell the client how many colors to expect
                foreach (Color color in colorList)
                {
                    // Write RGBA values into the packet
                    response.Write(color.r); response.Write(color.g);
                    response.Write(color.b); response.Write(color.a);
                }
                ServerMock.Instance.PacketSenderServer.SendToClient(response);
            }
        }

        // Helper method to package monster data into a packet and send it
        public static void SendMonsterToClient(MonsterData monster)
        {
            if (monster == null) return;
            using (Packet packet = new Packet(2)) // Packet ID 2: Monster Sync
            {
                packet.Write(monster.MonsterId);
                packet.Write((int)monster.MonsterType); // Cast enum to int for network travel
                packet.Write(monster.MonsterMaxHealth);
                packet.Write(monster.MonsterCurrentHealth);
                ServerMock.Instance.PacketSenderServer.SendToClient(packet);
            }
        }
    }
}