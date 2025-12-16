using Microsoft.AspNetCore.Mvc;
using SignatureSecurity.Models;

namespace SignatureSecurity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ILogger<OrdersController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductName))
        {
            return BadRequest(new { error = "ProductName is required" });
        }

        if (request.Quantity <= 0)
        {
            return BadRequest(new { error = "Quantity must be greater than 0" });
        }

        if (request.Price <= 0)
        {
            return BadRequest(new { error = "Price must be greater than 0" });
        }

        var orderId = Guid.NewGuid().ToString();
        var totalAmount = request.Quantity * request.Price;

        var response = new CreateOrderResponse
        {
            OrderId = orderId,
            ProductName = request.ProductName,
            Quantity = request.Quantity,
            Price = request.Price,
            TotalAmount = totalAmount,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        _logger.LogInformation("Order created: {OrderId} for product: {ProductName}", orderId, request.ProductName);

        return Ok(response);
    }
}
