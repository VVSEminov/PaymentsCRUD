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

public class ConcurrencyTests
{
    [Fact]
    public async Task InventoryUpdate_UsesLatestTrackedEntityState()
    {
        using var context = CreateInventoryContext();
        context.InventoryItems.Add(new InventoryItem
        {
            PublicId = "PUB-INV-1",
            ProductId = 10,
            Quantity = 5,
            Location = "Main",
            LastUpdated = DateTime.UtcNow,
            RowVersion = [1]
        });
        await context.SaveChangesAsync();

        var service = new InventoryService(NullLogger<InventoryService>.Instance, context, new FixedExternalIdGenerator("PUB-X"));
        var item = await context.InventoryItems.SingleAsync();

        Assert.NotNull(item);
        item!.Quantity = 7;

        var result = await service.UpdateQuantityAsync(item.Id, 7);

        Assert.True(result.IsSuccess);

        var stored = await context.InventoryItems.SingleAsync();
        Assert.Equal(7, stored.Quantity);
    }

    [Fact]
    public async Task PaymentUpdate_UsesLatestTrackedEntityState()
    {
        using var context = CreatePaymentsContext();
        context.Payments.Add(new Payment
        {
            PublicId = "PUB-PAY-1",
            OrderId = 10,
            TotalAmount = 100,
            RowVersion = [1]
        });
        await context.SaveChangesAsync();

        var payment = await context.Payments.SingleAsync();
        payment.TotalAmount = 120;
        payment.RowVersion = [1];
        await context.SaveChangesAsync();

        var stored = await context.Payments.SingleAsync();
        Assert.Equal(120, stored.TotalAmount);
    }

    [Fact]
    public async Task OrderService_CompleteAsync_UpdatesFinalStatus()
    {
        using var orderContext = CreateOrdersContext();
        orderContext.Orders.Add(new PaymentsCRUD.src.Modules.Orders.Entities.Order
        {
            PublicId = "PUB-ORDER-1",
            CustomerId = "CUST-1",
            TotalAmount = 100,
            Status = OrderStatus.Pending,
            RowVersion = [1]
        });
        await orderContext.SaveChangesAsync();

        var service = new OrderService(
            NullLogger<OrderService>.Instance,
            orderContext,
            new NoOpInventoryService(),
            new NoOpPaymentService(),
            new FixedExternalIdGenerator("PUB-X"));

        var result = await service.CompleteAsync(1);

        Assert.True(result.IsSuccess);

        var order = await orderContext.Orders.SingleAsync();
        Assert.Equal(OrderStatus.Completed, order.Status);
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

    private sealed class NoOpInventoryService : IInventoryService
    {
        public Task<Result<string>> AddInventoryItemAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default) => Task.FromResult(Result<string>.Success(inventoryItem.PublicId));
        public Task<InventoryItem?> GetInventoryItemByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult<InventoryItem?>(null);
        public Task<Result> UpdateQuantityAsync(long id, int quantity, CancellationToken cancellationToken = default) => Task.FromResult(Result.Success());
    }

    private sealed class NoOpPaymentService : IPaymentService
    {
        public Task<Result<string>> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default) => Task.FromResult(Result<string>.Success(payment.PublicId));
        public Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult<Payment?>(null);
    }
}
