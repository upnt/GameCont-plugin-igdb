using System.Text.Json;

namespace GameCont.Plugin.Igdb.Tests;

public sealed class CoverTests
{
    [Theory]
    [InlineData("""{"cover":{"image_id":"co1"},"artworks":[{"image_id":"ar1"}]}""", "https://images.igdb.com/igdb/image/upload/t_screenshot_med/ar1.jpg")]
    [InlineData("""{"cover":{"image_id":"co1"}}""", "https://images.igdb.com/igdb/image/upload/t_cover_big/co1.jpg")]
    [InlineData("""{"cover":{"image_id":"../x"}}""", null)]
    [InlineData("{}", null)]
    public void Igdb_image_url(string json, string? expected) =>
        Assert.Equal(expected, IgdbTagService.CoverUrlOf(JsonDocument.Parse(json).RootElement));
}
