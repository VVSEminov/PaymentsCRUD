using Microsoft.AspNetCore.Mvc;
using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Services;

namespace PaymentsCRUD.src.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ILogger<OrdersController> _logger;
        private readonly IOrderService _orderService;

        public OrdersController(ILogger<OrdersController> logger, IOrderService orderService)
        {
            _logger = logger;
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<string>> Create([FromBody] CreateOrderRequest request)
        {
            _logger.LogInformation("Creating order");

            var orderId = await _orderService.CreateOrderAsync(request);

            return Ok(new { publicId = orderId });
        }

        [HttpGet("{publicId}")]
        public async Task<ActionResult<OrderResponse?>> Get([FromRoute] string publicId)
        {
            var result = await _orderService.GetOrderByPublicIdAsync(publicId);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(new OrderResponse
            {
                PublicId = result.PublicId,
                CustomerId = result.CustomerId,
                TotalAmount = result.TotalAmount,
                Status = result.Status
            });
        }
    }
}
