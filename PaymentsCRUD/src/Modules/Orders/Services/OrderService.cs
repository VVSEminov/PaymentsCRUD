using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Entities;
using PaymentsCRUD.src.Modules.Orders.Infrastructure;
using PaymentsCRUD.src.Modules.Inventory.Entities;
using PaymentsCRUD.src.Modules.Inventory.Services;
using PaymentsCRUD.src.Modules.Payments.Entities;
using PaymentsCRUD.src.Modules.Payments.Services;
using System.Transactions;
using PaymentsCRUD.src.Shared.Enums;
using PaymentsCRUD.src.Shared.Infrastructure.Ids;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.src.Modules.Orders.Services
{
    public class OrderService
    {
        private readonly ILogger<OrderService> _logger;
        private readonly OrdersDbContext _ordersDbContext;
        private readonly IInventoryService _inventoryService;
        private readonly IPaymentService _paymentService;
        private readonly IExternalIdGenerator _externalIdGenerator;

        public OrderService(ILogger<OrderService> logger, OrdersDbContext ordersDbContext, IInventoryService inventoryService, IPaymentService paymentService, IExternalIdGenerator externalIdGenerator)
        {
            _logger = logger;
            _ordersDbContext = ordersDbContext;
            _inventoryService = inventoryService;
            _paymentService = paymentService;
            _externalIdGenerator = externalIdGenerator;
        }

        public async Task<Result<string>> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var order = new Order
            {
                PublicId = _externalIdGenerator.Create(),
                CustomerId = request.CustomerId,
                TotalAmount = request.TotalAmount,
                Status = OrderStatus.Pending,
                RowVersion = Array.Empty<byte>()
            };

            _logger.LogInformation("Adding order with public id {OrderPublicId} for customer {CustomerId}", order.PublicId, order.CustomerId);

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                _ordersDbContext.Add(order);
                await _ordersDbContext.SaveChangesAsync(cancellationToken);

                var inventoryResult = await ReserveInventoryAsync(order, cancellationToken);
                var paymentResult = await CreatePaymentAsync(order, cancellationToken);

                if (inventoryResult.IsFailure)
                {
                    return Result<string>.Failure(inventoryResult.Error!);
                }

                if (paymentResult.IsFailure)
                {
                    return Result<string>.Failure(paymentResult.Error!);
                }

                order.Status = OrderStatus.PaymentProcessed;
                await _ordersDbContext.SaveChangesAsync(cancellationToken);
                scope.Complete();
            }

            return Result<string>.Success(order.PublicId);
        }

        private async Task<Result> ReserveInventoryAsync(Order order, CancellationToken cancellationToken)
        {
            var result = await _inventoryService.AddInventoryItemAsync(new InventoryItem
            {
                PublicId = _externalIdGenerator.Create(),
                ProductId = order.Id,
                Quantity = 1,
                Location = "Main",
                LastUpdated = DateTime.UtcNow,
                RowVersion = Array.Empty<byte>()
            }, cancellationToken);

            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!);
        }

        private async Task<Result> CreatePaymentAsync(Order order, CancellationToken cancellationToken)
        {
            var result = await _paymentService.AddPaymentAsync(new Payment
            {
                PublicId = _externalIdGenerator.Create(),
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                RowVersion = Array.Empty<byte>()
            }, cancellationToken);

            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!);
        }

        public async Task<Result<Order>> GetOrderByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await _ordersDbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            return order is null
                ? Result<Order>.Failure(ResultError.NotFound($"Order '{id}' was not found."))
                : Result<Order>.Success(order);
        }

        public async Task<Result<Order>> GetOrderByPublicIdAsync(string publicId, CancellationToken cancellationToken = default)
        {
            var order = await _ordersDbContext.Orders.FirstOrDefaultAsync(o => o.PublicId == publicId, cancellationToken);

            return order is null
                ? Result<Order>.Failure(ResultError.NotFound($"Order '{publicId}' was not found."))
                : Result<Order>.Success(order);
        }

        public async Task<Result> CompleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var orderResult = await GetOrderByIdAsync(id, cancellationToken);

            if (orderResult.IsFailure)
            {
                return Result.Failure(orderResult.Error!);
            }

            var order = orderResult.Value!;
            order.Status = OrderStatus.Completed;
            await _ordersDbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
