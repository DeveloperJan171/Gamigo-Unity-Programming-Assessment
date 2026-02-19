using System.Collections.Generic;
using TestTask.NonEditable;
using UnityEngine;

namespace TestTask.Editable
{
    public static class ClientPacketsHandler
    {
        // Keeps track of the current monster's ID so we know who we are damaging
        public static int LastReceivedMonsterId = -1;

        // --- OUTGOING REQUESTS (CLIENT TO SERVER) ---

        // Tells the server we want to log in
        public static void SendLoginRequest()
        {
            using (Packet packet = new Packet(1)) // Packet ID 1: Login
            {
                packet.Write("Player1");
                ClientManager.Instance.PacketSenderClient.SendToServer(packet);
            }
        }

        // Asks the server for the list of available colors
        public static void RequestColors()
        {
            using (Packet packet = new Packet(5)) // Packet ID 5: Color Request
            {
                ClientManager.Instance.PacketSenderClient.SendToServer(packet);
            }
        }

        // Tells the server we hit the monster
        public static void SendDamageRequest()
        {
            // Safety: Don't send damage if we don't have a monster loaded
            if (LastReceivedMonsterId == -1) return;

            using (Packet packet = new Packet(2)) // Packet ID 2: Damage
            {
                packet.Write(LastReceivedMonsterId); // Which monster?
                packet.Write(10.0f);                // How much damage?
                ClientManager.Instance.PacketSenderClient.SendToServer(packet);
            }
        }

        // --- INCOMING RESPONSES (SERVER TO CLIENT) ---

        // Processes the server's reply to our login attempt
        public static void LoginDataReceived(Packet packet)
        {
            int status = packet.ReadInt(); // 0 = Success, 1 = Fail
            int id = packet.ReadInt();     // Our assigned Client ID

            // Updates the ClientManager and triggers the UI screen switch
            ClientManager.Instance.SetClientLogInStatus(status, id);
        }

        // Receives new monster data and updates the game screen
        public static void HandleMonsterSync(Packet packet)
        {
            int id = packet.ReadInt();
            LastReceivedMonsterId = id; // Store ID for future damage requests

            MonsterNames type = (MonsterNames)packet.ReadInt(); // Goblin, Orc, etc.
            float maxHealth = packet.ReadFloat();
            float currentHealth = packet.ReadFloat();

            // Tell the UI Manager to update the image and health bar
            if (ClientMobsManager.Instance != null)
            {
                ClientMobsManager.Instance.UpdateMonster(id, type, maxHealth, currentHealth);
            }
        }

        // Receives the list of colors and updates the color UI
        public static void HandleColorSync(Packet packet)
        {
            int count = packet.ReadInt(); // How many colors are we getting?
            List<Color> colors = new List<Color>();

            // Read each color's RGB values one by one
            for (int i = 0; i < count; i++)
            {
                colors.Add(new Color(packet.ReadFloat(), packet.ReadFloat(), packet.ReadFloat(), 1f));
            }

            // Hand the list over to the UI to display them
            if (ClientColors.Instance != null)
            {
                ClientColors.Instance.ReceiveColors(colors);
            }
        }
    }
}