using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Specification;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Web.Features.OrderDetails;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.MediatorHandlers.OrdersTests;

public class GetOrderDetails
{
    private readonly IReadRepository<Order> _mockOrderRepository =  Substitute.For<IReadRepository<Order>>();
    private readonly Order _order;
    
    public GetOrderDetails()
    {
        var item = new OrderItem(new CatalogItemOrdered(1, "ProductName", "URI"), 10.00m, 10);
        var address = new Address("", "", "", "", "");
        _order = new Order("buyerId", address, new List<OrderItem> { item });
                
        _mockOrderRepository.FirstOrDefaultAsync(Arg.Any<OrderWithItemsByIdSpec>(), default)
            .Returns(_order);
    }

    [Fact]
    public async Task NotBeNullIfOrderExists()
    {
        var request = new eShopWeb.Web.Features.OrderDetails.GetOrderDetails("buyerId", 0);

        var handler = new GetOrderDetailsHandler(_mockOrderRepository);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(_order.Id, result.OrderNumber);
        Assert.Equal(_order.OrderDate, result.OrderDate);
        Assert.Same(_order.ShipToAddress, result.ShippingAddress);
        Assert.Equal(100.00m, result.Total);
        var orderItem = Assert.Single(result.OrderItems);
        Assert.Equal(1, orderItem.ProductId);
        Assert.Equal("ProductName", orderItem.ProductName);
        Assert.Equal("URI", orderItem.PictureUrl);
        Assert.Equal(10.00m, orderItem.UnitPrice);
        Assert.Equal(10, orderItem.Units);
    }

    [Fact]
    public async Task ReturnsOrderWhenUserNameDiffersOnlyByCase()
    {
        var request = new eShopWeb.Web.Features.OrderDetails.GetOrderDetails("BUYERID", 0);

        var handler = new GetOrderDetailsHandler(_mockOrderRepository);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(_order.Id, result.OrderNumber);
    }

    [Fact]
    public async Task ReturnsNullWhenUserDoesNotOwnOrder()
    {
        var request = new eShopWeb.Web.Features.OrderDetails.GetOrderDetails("SomeUserName", 0);

        var handler = new GetOrderDetailsHandler(_mockOrderRepository);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task ReturnsNullWhenOrderNotFound()
    {
        _mockOrderRepository.FirstOrDefaultAsync(Arg.Any<OrderWithItemsByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns((Order?)null);
        var request = new eShopWeb.Web.Features.OrderDetails.GetOrderDetails("buyerId", 0);

        var handler = new GetOrderDetailsHandler(_mockOrderRepository);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ReturnsNullAndSkipsRepositoryWhenUserNameIsBlank(string? userName)
    {
        var request = new eShopWeb.Web.Features.OrderDetails.GetOrderDetails(userName!, 0);

        var handler = new GetOrderDetailsHandler(_mockOrderRepository);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Null(result);
        await _mockOrderRepository.DidNotReceive()
            .FirstOrDefaultAsync(Arg.Any<ISpecification<Order>>(), Arg.Any<CancellationToken>());
    }
}
