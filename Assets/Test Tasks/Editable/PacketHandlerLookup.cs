using System.Collections.Generic;
using TestTask.NonEditable;

namespace TestTask.Editable
{
    public static class PacketHandlerLookup
    {
        public delegate void PacketHandler(Packet packet);

        // Handlers for packets RECEIVING on the Client (from Server)
        public static Dictionary<int, PacketHandler> OnClientPacketHandlers = new Dictionary<int, PacketHandler>()
        {
            { 1, ClientPacketsHandler.LoginDataReceived },
            { 2, ClientPacketsHandler.HandleMonsterSync },
            { 5, ClientPacketsHandler.HandleColorSync }
        };

        // Handlers for packets RECEIVING on the Server (from Client)
        public static Dictionary<int, PacketHandler> OnServerPacketHandlers = new Dictionary<int, PacketHandler>()
        {
            { 1, ServerPacketsHandler.LoginRequest },
            { 2, ServerPacketsHandler.HandleDamageRequest },
            { 5, ServerPacketsHandler.HandleColorRequest }
        };
    }
}