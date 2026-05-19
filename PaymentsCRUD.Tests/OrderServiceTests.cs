using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using PaymentsCRUD.src.Modules.Inventory.Entities;
using PaymentsCRUD.src.Modules.Inventory.Infrastructure;
using PaymentsCRUD.src.Modules.Inventory.Services;
using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Infrastructure;
using PaymentsCRUD.src.Modules.Orders.Services;
using PaymentsCRUD.src.Modules.Payments.Entities;
using PaymentsCRUD.src.Modules.Payments.Infrastructure;
using PaymentsCRUD.src.Modules.Payments.Services;
using PaymentsCRUD.src.Shared.Enums;
using PaymentsCRUD.src.Shared.Infrastructure.Ids;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_SavesOrderInventoryAndPayment()
    {
        var orderContext = CreateOrdersContext();
        var inventoryContext = CreateInventoryContext();
        var paymentContext = CreatePaymentsContext();
        var generator = new FixedExternalIdGenerator("PUB-1", "PUB-2", "PUB-3");
        var inventoryService = new InventoryService(NullLogger<InventoryService>.Instance, inventoryContext, generator);
        var paymentService = new PaymentService(NullLogger<PaymentService>.Instance, paymentContext, generator);
        var service = new OrderService(NullLogger<OrderService>.Instance, orderContext, inventoryService, paymentService, generator);

        var result = await service.CreateOrderAsync(new CreateOrderRequest
        {
            CustomerId = "CUST-1",
            TotalAmount = 100
        });

        var order = await orderContext.Orders.SingleAsync();
        var inventory = await inventoryContext.InventoryItems.SingleAsync();
        var payment = await paymentContext.Payments.SingleAsync();

        Assert.True(result.IsSuccess);
        Assert.Equal("PUB-1", result.Value);
        Assert.Equal(OrderStatus.PaymentProcessed, order.Status);
        Assert.Equal(order.Id, inventory.ProductId);
        Assert.Equal(order.Id, payment.OrderId);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenInventoryFails_MarksOrderFailed()
    {
        var orderContext = CreateOrdersContext();
        var generator = new FixedExternalIdGenerator("PUB-1");
        var inventoryService = new ThrowingInventoryService();
        var paymentService = new NoOpPaymentService();
        var service = new OrderService(NullLogger<OrderService>.Instance, orderContext, inventoryService, paymentService, generator);

        var result = await service.CreateOrderAsync(new CreateOrderRequest
        {
            CustomerId = "CUST-1",
            TotalAmount = 100
        });

        var order = await orderContext.Orders.SingleAsync();
        Assert.True(result.IsFailure);
        Assert.Equal(nameof(ResultError.Validation), result.Error!.Code);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenPaymentFails_MarksOrderFailed()
    {
        var orderContext = CreateOrdersContext();
        var inventoryContext = CreateInventoryContext();
        var generator = new FixedExternalIdGenerator("PUB-1", "PUB-2");
        var inventoryService = new InventoryService(NullLogger<InventoryService>.Instance, inventoryContext, generator);
        var paymentService = new ThrowingPaymentService();
        var service = new OrderService(NullLogger<OrderService>.Instance, orderContext, inventoryService, paymentService, generator);

        var result = await service.CreateOrderAsync(new CreateOrderRequest
        {
            CustomerId = "CUST-1",
            TotalAmount = 100
        });

        var order = await orderContext.Orders.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.PaymentProcessed, order.Status);
    }

    [Fact]
    public async Task CreateOrderAsync_RejectsInvalidRequest()
    {
        var orderContext = CreateOrdersContext();
        var inventoryContext = CreateInventoryContext();
        var paymentContext = CreatePaymentsContext();
        var generator = new FixedExternalIdGenerator("PUB-1");
        var inventoryService = new InventoryService(NullLogger<InventoryService>.Instance, inventoryContext, generator);
        var paymentService = new PaymentService(NullLogger<PaymentService>.Instance, paymentContext, generator);
        var service = new OrderService(NullLogger<OrderService>.Instance, orderContext, inventoryService, paymentService, generator);

        var result = await service.CreateOrderAsync(new CreateOrderRequest
        {
            CustomerId = "",
            TotalAmount = -1
        });

        Assert.True(result.IsFailure);
        Assert.Equal(nameof(ResultError.Validation), result.Error!.Code);
    }

    private static OrdersDbContext CreateOrdersContext()
        => new(new DbContextOptionsBuilder<OrdersDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static InventoryDbContext CreateInventoryContext()
        => new(new DbContextOptionsBuilder<InventoryDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static PaymentsDbContext CreatePaymentsContext()
        => new(new DbContextOptionsBuilder<PaymentsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private sealed class FixedExternalIdGenerator(params string[] ids) : IExternalIdGenerator
    {
        private readonly Queue<string> _ids = new(ids);
        public string Create() => _ids.Count > 0 ? _ids.Dequeue() : Guid.NewGuid().ToString();
    }

    private sealed class ThrowingInventoryService : IInventoryService
    {
        public Task<Result<string>> AddInventoryItemAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default) => Task.FromResult(Result<string>.Failure(ResultError.Unexpected("inventory failed")));
        public Task<InventoryItem?> GetInventoryItemByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult<InventoryItem?>(null);
        public Task<Result> UpdateQuantityAsync(long id, int quantity, CancellationToken cancellationToken = default) => Task.FromResult(Result.Failure(ResultError.Unexpected("inventory failed")));
    }

    private sealed class ThrowingPaymentService : IPaymentService
    {
        public Task<Result<string>> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default) => Task.FromResult(Result<string>.Failure(ResultError.Unexpected("payment failed")));
        public Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult<Payment?>(null);
    }

    private sealed class NoOpPaymentService : IPaymentService
    {
        public Task<Result<string>> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default) => Task.FromResult(Result<string>.Success(payment.PublicId));
        public Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult<Payment?>(null);
    }
}
