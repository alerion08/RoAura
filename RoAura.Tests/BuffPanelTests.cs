using System.Text.Json;
using RoAura.Controls;
using RoAura.Models;
using Xunit;

namespace RoAura.Tests;

public sealed class BuffPanelTests
{
    [Fact]
    public void RemovingPanelPreservesEffectsAndDoesNotRecreatePanel()
    {
        var settings = new AppSettings();
        var effect = new TrackedEffect { GroupNumber = 4, ShowOnBuffPanel = true };
        settings.Effects.Add(effect);
        settings.SyncBuffPanelGroups();

        Assert.True(settings.RemoveBuffPanel(Assert.Single(settings.BuffPanelGroups)));
        settings.SyncBuffPanelGroups();

        Assert.Empty(settings.BuffPanelGroups);
        Assert.Same(effect, Assert.Single(settings.Effects));
        Assert.Equal(4, effect.GroupNumber);
        Assert.False(effect.ShowOnBuffPanel);
    }

    [Fact]
    public void OrderAndGridSurviveSettingsRoundTrip()
    {
        var settings = new AppSettings();
        var first = new TrackedEffect { GroupNumber = 1, ShowOnBuffPanel = true };
        var last = new TrackedEffect { GroupNumber = 1, ShowOnBuffPanel = true };
        settings.Effects.Add(first);
        settings.Effects.Add(last);
        settings.SyncBuffPanelGroups();
        var panel = Assert.Single(settings.BuffPanelGroups);
        panel.PanelRows = 2;
        panel.EffectsPerRow = 3;

        Assert.True(settings.MoveBuffPanelEffect(panel, last, 0));
        var restored = JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(settings))!;
        restored.SyncBuffPanelGroups();

        panel = Assert.Single(restored.BuffPanelGroups);
        Assert.Equal(new[] { last.Id, first.Id }, panel.Effects.Select(effect => effect.Id));
        Assert.Equal(2, panel.PanelRows);
        Assert.Equal(3, panel.EffectsPerRow);
    }

    [Theory]
    [InlineData(5, 0, 0, false, 1, 5)]
    [InlineData(5, 0, 0, true, 5, 1)]
    [InlineData(5, 2, 0, false, 2, 3)]
    [InlineData(5, 0, 2, true, 3, 2)]
    [InlineData(7, 2, 3, false, 3, 3)]
    [InlineData(7, 2, 3, true, 2, 4)]
    public void GridKeepsAllEffectsVisible(int count, int rows, int columns, bool vertical,
        int expectedRows, int expectedColumns) =>
        Assert.Equal((expectedRows, expectedColumns), BuffPanelLayout.GetDimensions(count, rows, columns, vertical));
}
