using Xunit;

namespace InventoryEditor.Tests;

public class HostRulesTests
{
    [Theory]
    [InlineData(true, true, false, 1, false, true)]   // Single player
    [InlineData(true, false, true, 1, true, true)]    // Listen server
    [InlineData(false, false, true, 1, true, false)]  // Guest, even with stale local flags
    [InlineData(false, true, true, 1, true, false)]   // No server
    [InlineData(true, false, false, 0, false, false)] // Dedicated server
    [InlineData(true, false, false, 1, true, false)]
    [InlineData(true, false, true, 1, false, false)]
    [InlineData(true, false, true, 2, true, false)]
    public void AccessRequiresLocalAuthority(bool server, bool solo, bool client, int locals,
        bool owner, bool expected)
        => Assert.Equal(expected, HostRules.CanOpen(server, solo, client, locals, owner));

    [Theory]
    [InlineData(false, true, true, true, true, true)]
    [InlineData(true, true, true, true, true, false)]
    [InlineData(false, false, true, true, true, false)]
    [InlineData(false, true, false, true, true, false)]
    [InlineData(false, true, true, false, true, false)]
    [InlineData(false, true, true, true, false, false)]
    public void OnlyConnectedParticipantsInThisRoomCanBeSelected(bool solo, bool inRoom,
        bool participating, bool connected, bool serverOwned, bool expected)
        => Assert.Equal(expected, HostRules.CanTarget(solo, inRoom, participating, connected, serverOwned));

    [Theory]
    [InlineData(false, true, true, false, false, false, true)]    // Host: Dio absent from the run mask
    [InlineData(false, false, true, false, false, false, false)] // No host override
    [InlineData(false, true, false, false, false, false, false)] // Other unavailable items
    [InlineData(false, true, true, true, false, false, false)]   // Hidden
    [InlineData(false, true, true, false, true, false, false)]   // Consumed
    [InlineData(false, true, true, false, false, true, false)]   // Expansion lock
    [InlineData(true, false, false, false, false, false, true)]  // Ordinary available item
    public void OnlyOriginalDioGetsHostException(bool available, bool host, bool dio,
        bool hidden, bool consumed, bool locked, bool expected)
        => Assert.Equal(expected, HostRules.CanAddItem(available, host, dio, hidden, consumed, locked));
}
