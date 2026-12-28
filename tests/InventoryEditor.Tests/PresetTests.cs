using System;
using System.IO;
using Xunit;
using static InventoryEditor.PresetRules;

namespace InventoryEditor.Tests;

public class PresetTests
{
    [Theory]
    [InlineData(5, 10, 0, 10)]
    [InlineData(15, 10, 0, 10)]
    [InlineData(5, 10, 1, 15)]
    [InlineData(5, 10, 2, 10)]
    [InlineData(15, 10, 2, 15)]
    public void LoadModeAppliesToExistingCount(int current, int requested, int mode, int expected)
        => Assert.Equal(expected, Desired(current, requested, mode));

    [Fact]
    public void AdditionRejectsOverflow()
        => Assert.Throws<OverflowException>(() => Desired(int.MaxValue, 1, 1));

    [Fact]
    public void EquipmentOnlyIsValidButEmptyPresetIsRejected()
    {
        var preset = new Preset { version = 1, name = "Gear", items = new() };
        Assert.Throws<InvalidDataException>(() => Validate(preset));
        preset.equipment = "CommandMissile";
        Validate(preset);
    }

    [Fact]
    public void RejectsInvalidCountsAndDuplicateItems()
    {
        var entry = new StackEntry { id = "Syringe", count = 0 };
        var preset = new Preset { version = 1, name = "Test", items = new() { entry } };
        Assert.Throws<InvalidDataException>(() => Validate(preset));
        entry.count = 10;
        Validate(preset);
        preset.items.Add(new StackEntry { id = "Syringe", count = 1 });
        Assert.Throws<InvalidDataException>(() => Validate(preset));
    }
}
