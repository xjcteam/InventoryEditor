using Xunit;

namespace InventoryEditor.Tests;

public class ToggleKeyTests
{
    [Fact]
    public void OpeningKeyDoesNotCloseTheWindowOnRepaintOrRepeat()
    {
        var gate = new ToggleKeyGate();
        Assert.True(gate.Press(10, true, true));
        Assert.False(gate.Press(10, false, true));
        Assert.False(gate.Press(12, false, true));
        gate.Release();
        Assert.True(gate.Press(13, false, true));
    }

    [Fact]
    public void NextPhysicalPressWorksEvenIfKeyUpWasMissed()
    {
        var gate = new ToggleKeyGate();
        Assert.True(gate.Press(10, true, true));
        Assert.True(gate.Press(20, true, true));
        Assert.False(gate.Press(20, false, true));
    }

    [Fact]
    public void ConfiguredModifiersAreRequired()
    {
        var gate = new ToggleKeyGate();
        Assert.False(gate.Press(10, true, false));
        Assert.False(gate.Press(11, false, true));
        gate.Release();
        Assert.True(gate.Press(12, true, true));
    }
}
