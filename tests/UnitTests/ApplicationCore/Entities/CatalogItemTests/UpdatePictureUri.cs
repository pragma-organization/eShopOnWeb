using System;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.CatalogItemTests;

public class UpdatePictureUri
{
    private static readonly DateTimeOffset _fixedTimestamp = new(2024, 1, 2, 3, 4, 5, TimeSpan.Zero);

    private static CatalogItem CreateItem() => new(1, 1, "desc", "name", 1.0m, "initial");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyPictureUriGivenBlankName(string? pictureName)
    {
        var item = CreateItem();

        item.UpdatePictureUri(pictureName!);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyPictureUriGivenBlankNameAndTimestamp(string? pictureName)
    {
        var item = CreateItem();

        item.UpdatePictureUri(pictureName!, _fixedTimestamp);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Fact]
    public void UsesForwardSlashesAndNonZeroTicks()
    {
        var item = CreateItem();

        item.UpdatePictureUri("my-shirt.png");

        const string prefix = "images/products/my-shirt.png?";
        Assert.StartsWith(prefix, item.PictureUri);
        Assert.DoesNotContain("\\", item.PictureUri);
        Assert.True(long.TryParse(item.PictureUri.Substring(prefix.Length), out var ticks));
        Assert.True(ticks > 0);
    }

    [Fact]
    public void TrimsNameAndUsesGivenTimestamp()
    {
        var item = CreateItem();

        item.UpdatePictureUri("  my-shirt.png  ", _fixedTimestamp);

        Assert.Equal($"images/products/my-shirt.png?{_fixedTimestamp.UtcTicks}", item.PictureUri);
    }

    [Fact]
    public void UsesUtcTicksGivenNonZeroOffset()
    {
        var item = CreateItem();
        var timestamp = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(5));
        Assert.NotEqual(timestamp.Ticks, timestamp.UtcTicks);

        item.UpdatePictureUri("  my-shirt.png  ", timestamp);

        Assert.Equal($"images/products/my-shirt.png?{timestamp.UtcTicks}", item.PictureUri);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void ThrowsGivenPathCharacters(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName));

        Assert.Equal("pictureName", ex.ParamName);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    [InlineData("  ../x.png  ")]
    public void ThrowsGivenPathCharactersAndTimestamp(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName, _fixedTimestamp));

        Assert.Equal("pictureName", ex.ParamName);
    }
}
