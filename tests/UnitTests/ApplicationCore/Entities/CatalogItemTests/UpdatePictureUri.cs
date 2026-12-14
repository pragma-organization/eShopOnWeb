using System;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.CatalogItemTests;

public class UpdatePictureUri
{
    private const string InitialPictureUri = "initial.png";
    private static readonly DateTimeOffset FixedTimestamp = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2));

    private static CatalogItem CreateItem() =>
        new CatalogItem(1, 1, "Test description", "Test name", 10m, InitialPictureUri);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetsEmptyGivenNullEmptyOrWhitespaceName(string pictureName)
    {
        var item = CreateItem();

        item.UpdatePictureUri(pictureName);

        Assert.Equal(string.Empty, item.PictureUri);
    }

    [Fact]
    public void BuildsForwardSlashUriWithPositiveTicks()
    {
        var item = CreateItem();

        item.UpdatePictureUri("my-shirt.png");

        Assert.StartsWith("images/products/my-shirt.png?", item.PictureUri);
        Assert.DoesNotContain("\\", item.PictureUri);
        var ticksText = item.PictureUri.Substring(item.PictureUri.IndexOf('?') + 1);
        Assert.True(long.TryParse(ticksText, out var ticks));
        Assert.True(ticks > 0);
    }

    [Fact]
    public void TrimsNameAndUsesUtcTicksOfGivenTimestamp()
    {
        var item = CreateItem();

        item.UpdatePictureUri("  my-shirt.png  ", FixedTimestamp);

        Assert.Equal($"images/products/my-shirt.png?{FixedTimestamp.UtcTicks}", item.PictureUri);
    }

    [Theory]
    [InlineData("../secret.png")]
    [InlineData("sub/pic.png")]
    [InlineData("sub\\pic.png")]
    public void ThrowsAndKeepsPreviousUriGivenPathSegments(string pictureName)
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
    public void ThrowsGivenPathSegmentsWithTimestamp(string pictureName)
    {
        var item = CreateItem();

        var ex = Assert.Throws<ArgumentException>(() => item.UpdatePictureUri(pictureName, FixedTimestamp));

        Assert.Equal("pictureName", ex.ParamName);
        Assert.Equal(InitialPictureUri, item.PictureUri);
    }
}
