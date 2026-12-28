namespace InventoryEditor
{
    internal static class HostRules
    {
        internal static bool CanOpen(bool server, bool singlePlayer, bool localClient,
            int localUsers, bool localServerPlayer)
        {
            return server && localUsers == 1 && (singlePlayer || (localClient && localServerPlayer));
        }

        // The run's availability mask can omit Dio even though the host can grant it.
        internal static bool CanAddItem(bool available, bool multiplayerHost, bool isDio,
            bool hidden, bool consumed, bool expansionLocked)
        {
            if (hidden) return false;
            return available || (multiplayerHost && isDio && !consumed && !expansionLocked);
        }

        internal static bool CanTarget(bool singlePlayer, bool inRoom,
            bool participating, bool connected, bool serverOwned)
        {
            return !singlePlayer && inRoom && participating && connected && serverOwned;
        }
    }
}
