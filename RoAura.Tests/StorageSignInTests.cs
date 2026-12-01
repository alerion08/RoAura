using System.Text.Json;
using RoAura.Models;
using Xunit;

namespace RoAura.Tests;

public sealed class StorageSignInTests
{
    [Theory]
    [InlineData("https://ragnarok.plus/login", true)]
    [InlineData("https://ragnarok.plus/login/?returnTo=%2Fstorage", true)]
    [InlineData("https://ragnarok.plus/storage?next=/login", false)]
    [InlineData("https://ragnarok.plus.example/login", false)]
    [InlineData("http://ragnarok.plus/login", false)]
    public void RecognizesOnlyRagnarokPlusSignInPage(string url, bool expected) =>
        Assert.Equal(expected, RagnarokPlusMarketWindow.IsSignInPage(url));

    [Fact]
    public void CraftPrefixDefaultsToOnAndSavesIndependentlyOfColorHighlighting()
    {
        var channel = JsonSerializer.Deserialize<RewardChannelSettings>(
            """{"HighlightCraftMaterials":true}""")!;
        Assert.True(channel.ShowCraftLootPrefix);

        channel.ShowCraftLootPrefix = false;
        channel = JsonSerializer.Deserialize<RewardChannelSettings>(JsonSerializer.Serialize(channel))!;
        Assert.False(channel.ShowCraftLootPrefix);
        Assert.True(channel.HighlightCraftMaterials);
    }
}
