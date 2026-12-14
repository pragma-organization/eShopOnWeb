using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.CatalogItemTests;

public class UpdatePictureUri
{
    private const string InitialPictureUri = "initial.png";
    private static readonly DateTimeOffset FixedTimestamp = new(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2));

    private static CatalogItem CreateItem() =>
        new CatalogItem(1, 1, "description", "name", 1.5m, InitialPictureUri);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyPictureUriForNullOrWhitespace(string? pictureName)
    {
        var item = CreateItem();

        item.UpdatePictureUri(pictureName);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyPictureUriForNullOrWhitespaceWithTimestamp(string? pictureName)
    {
        var item = CreateItem();

        item.UpdatePictureUri(pictureName, FixedTimestamp);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Fact]
    public void UsesForwardSlashesAndCurrentUtcTicks()
    {
        var item = CreateItem();
        const string prefix = "images/products/my-shirt.png?";

        var before = DateTimeOffset.UtcNow.UtcTicks;
        item.UpdatePictureUri("my-shirt.png");
        var after = DateTimeOffset.UtcNow.UtcTicks;

        Assert.StartsWith(prefix, item.PictureUri);
        Assert.DoesNotContain("\\", item.PictureUri);
        var ticks = long.Parse(item.PictureUri.Substring(prefix.Length));
        Assert.True(ticks > 0);
        Assert.InRange(ticks, before, after);
    }

    [Fact]
    public void TrimsNameAndUsesExactTimestamp()
    {
        var item = CreateItem();

        item.UpdatePictureUri("  my-shirt.png  ", FixedTimestamp);

        Assert.Equal($"images/products/my-shirt.png?{FixedTimestamp.UtcTicks}", item.PictureUri);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void ThrowsForPathSegments(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName));

        Assert.Equal("pictureName", ex.ParamName);
        Assert.Equal(InitialPictureUri, item.PictureUri);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void ThrowsForPathSegmentsWithTimestamp(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName, FixedTimestamp));

        Assert.Equal("pictureName", ex.ParamName);
        Assert.Equal(InitialPictureUri, item.PictureUri);
    }
}
