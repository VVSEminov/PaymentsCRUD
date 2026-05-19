using PaymentsCRUD.src.Api.Results;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Services;
using PaymentsCRUD.src.Shared;

namespace PaymentsCRUD.src.Api.Controllers
{
    [ApiController]
    [ApiVersion(ApiVersions.V1)]
    [Route("api/v{version:apiVersion}/[controller]")]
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
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            _logger.LogInformation("Creating order");

            var result = await _orderService.CreateOrderAsync(request);

            return this.ToActionResult(result, publicId => this.CreatedAtVersionedAction(nameof(Get), new { publicId }, new { publicId }));
        }

        [HttpGet("{publicId}")]
        public async Task<IActionResult> Get([FromRoute] string publicId)
        {
            var result = await _orderService.GetOrderByPublicIdAsync(publicId);

            return this.ToActionResult(result, order => Ok(new OrderResponse
            {
                PublicId = order.PublicId,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            }));
        }
    }
}
