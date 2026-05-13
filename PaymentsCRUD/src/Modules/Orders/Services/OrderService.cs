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

        public async Task<string> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (string.IsNullOrWhiteSpace(request.CustomerId))
            {
                throw new ArgumentException("CustomerId is required.", nameof(request.CustomerId));
            }

            if (request.TotalAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(request.TotalAmount), "TotalAmount cannot be negative.");
            }

            var order = new Order
            {
                PublicId = _externalIdGenerator.Create(),
                CustomerId = request.CustomerId,
                TotalAmount = request.TotalAmount,
                Status = OrderStatus.Pending,
                RowVersion = Array.Empty<byte>()
            };

            _logger.LogInformation("Adding order with public id {OrderPublicId} for customer {CustomerId}", order.PublicId, order.CustomerId);

            try
            {
                using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                _ordersDbContext.Add(order);
                await _ordersDbContext.SaveChangesAsync(cancellationToken);

                await ReserveInventoryAsync(order, cancellationToken);
                await CreatePaymentAsync(order, cancellationToken);
                order.Status = OrderStatus.PaymentProcessed;
                await _ordersDbContext.SaveChangesAsync(cancellationToken);
                scope.Complete();
            }
            catch
            {
                await MarkOrderFailedAsync(order, cancellationToken);
                throw;
            }

            return order.PublicId;
        }

        private async Task ReserveInventoryAsync(Order order, CancellationToken cancellationToken)
        {
            if (order is null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            await _inventoryService.AddInventoryItemAsync(new InventoryItem
            {
                PublicId = _externalIdGenerator.Create(),
                ProductId = order.Id,
                Quantity = 1,
                Location = "Main",
                LastUpdated = DateTime.UtcNow,
                RowVersion = Array.Empty<byte>()
            }, cancellationToken);
        }

        private async Task CreatePaymentAsync(Order order, CancellationToken cancellationToken)
        {
            if (order is null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            await _paymentService.AddPaymentAsync(new Payment
            {
                PublicId = _externalIdGenerator.Create(),
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                RowVersion = Array.Empty<byte>()
            }, cancellationToken);
        }

        private async Task MarkOrderFailedAsync(Order order, CancellationToken cancellationToken)
        {
            if (order is null)
            {
                return;
            }

            order.Status = OrderStatus.Failed;

            _ordersDbContext.Entry(order).State = EntityState.Modified;

            try
            {
                await _ordersDbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogWarning("Order {OrderPublicId} could not be updated to Failed because it was modified concurrently.", order.PublicId);
            }
        }

        public async Task<Order?> GetOrderByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _ordersDbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        public async Task<Order?> GetOrderByPublicIdAsync(string publicId, CancellationToken cancellationToken = default)
        {
            return await _ordersDbContext.Orders.FirstOrDefaultAsync(o => o.PublicId == publicId, cancellationToken);
        }

        public async Task CompleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await GetOrderByIdAsync(id, cancellationToken);

            if (order != null)
            {
                order.Status = OrderStatus.Completed;
                await _ordersDbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
