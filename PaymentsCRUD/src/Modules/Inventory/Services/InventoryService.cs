using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Inventory.Entities;
using PaymentsCRUD.src.Modules.Inventory.Infrastructure;
using PaymentsCRUD.src.Shared.Infrastructure.Ids;

namespace PaymentsCRUD.src.Modules.Inventory.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ILogger<InventoryService> _logger;
        private readonly InventoryDbContext _inventoryDbContext;
        private readonly IExternalIdGenerator _externalIdGenerator;

        public InventoryService(ILogger<InventoryService> logger, InventoryDbContext inventoryDbContext, IExternalIdGenerator externalIdGenerator)
        {
            _logger = logger;
            _inventoryDbContext = inventoryDbContext;
            _externalIdGenerator = externalIdGenerator;
        }

        public async Task<string> AddInventoryItemAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(inventoryItem);

            if (inventoryItem.ProductId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(inventoryItem.ProductId), "ProductId must be a valid internal identifier.");
            }

            if (inventoryItem.Quantity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(inventoryItem.Quantity), "Quantity cannot be negative.");
            }

            inventoryItem.PublicId = string.IsNullOrWhiteSpace(inventoryItem.PublicId) ? _externalIdGenerator.Create() : inventoryItem.PublicId;
            _logger.LogInformation("Adding inventory item with id {InventoryItemId} for product {ProductId}", inventoryItem.Id, inventoryItem.ProductId);
            _inventoryDbContext.InventoryItems.Add(inventoryItem);
            await _inventoryDbContext.SaveChangesAsync(cancellationToken);
            return inventoryItem.PublicId;
        }

        public async Task<InventoryItem?> GetInventoryItemByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _inventoryDbContext.InventoryItems.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        }

        public async Task UpdateQuantityAsync(long id, int quantity, CancellationToken cancellationToken = default)
        {
            var item = await _inventoryDbContext.InventoryItems.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

            if (item != null)
            {
                item.Quantity = quantity;
                item.LastUpdated = DateTime.UtcNow;

                await _inventoryDbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
