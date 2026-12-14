using System;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.CatalogItemTests;

public class UpdatePictureUri
{
    private readonly DateTimeOffset _fixedTimestamp = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.Zero);

    private static CatalogItem CreateItem() => new CatalogItem(1, 1, "desc", "name", 1m, "");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyUriForMissingName(string? pictureName)
    {
        var item = CreateItem();
        item.UpdatePictureUri("existing.png", _fixedTimestamp);

        item.UpdatePictureUri(pictureName!);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyUriForMissingNameWithTimestamp(string? pictureName)
    {
        var item = CreateItem();
        item.UpdatePictureUri("existing.png", _fixedTimestamp);

        item.UpdatePictureUri(pictureName!, _fixedTimestamp);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Fact]
    public void BuildsTrimmedForwardSlashUriWithUtcTicks()
    {
        var item = CreateItem();

        item.UpdatePictureUri("  my-shirt.png  ", _fixedTimestamp);

        Assert.Equal($"images/products/my-shirt.png?{_fixedTimestamp.UtcTicks}", item.PictureUri);
    }

    [Fact]
    public void UsesUtcTicksForOffsetTimestamp()
    {
        var item = CreateItem();
        var timestamp = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2));

        item.UpdatePictureUri("my-shirt.png", timestamp);

        Assert.Equal($"images/products/my-shirt.png?{timestamp.UtcTicks}", item.PictureUri);
    }

    [Fact]
    public void DefaultOverloadUsesCurrentTicks()
    {
        var item = CreateItem();

        item.UpdatePictureUri("my-shirt.png");

        Assert.StartsWith("images/products/my-shirt.png?", item.PictureUri);
        Assert.DoesNotContain("\\", item.PictureUri);
        var ticksText = item.PictureUri.Substring(item.PictureUri.IndexOf('?') + 1);
        Assert.True(long.TryParse(ticksText, out var ticks));
        Assert.True(ticks > 0);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void RejectsPathSegments(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName));

        Assert.Equal("pictureName", ex.ParamName);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void RejectsPathSegmentsWithTimestamp(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName, _fixedTimestamp));

        Assert.Equal("pictureName", ex.ParamName);
    }
}
