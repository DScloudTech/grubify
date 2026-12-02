using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GrubifyApi.Tests;

public class CartControllerTests
{
    [Fact]
    public void AddItemToCart_RepeatedAddsDoNotRetainLargeBuffers()
    {
        var controller = new CartController();
        var userId = Guid.NewGuid().ToString();
        var request = new AddCartItemRequest { FoodItemId = 1, Quantity = 1 };

        controller.AddItemToCart(userId, request);
        var baselineBytes = GC.GetTotalMemory(forceFullCollection: true);

        ActionResult<Cart>? result = null;
        for (var i = 0; i < 8; i++)
        {
            result = controller.AddItemToCart(userId, request);
        }

        var cart = Assert.IsType<Cart>(Assert.IsType<OkObjectResult>(result!.Result).Value);
        Assert.Equal(9, Assert.Single(cart.Items).Quantity);

        var retainedBytes = GC.GetTotalMemory(forceFullCollection: true) - baselineBytes;
        Assert.True(retainedBytes < 20L * 1024 * 1024,
            $"Eight small add-to-cart requests retained {retainedBytes / (1024 * 1024)} MB.");
    }
}
