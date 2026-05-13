using PaymentsCRUD.src.Modules.Inventory.Entities;

namespace PaymentsCRUD.src.Modules.Inventory.Services
{
    public interface IInventoryService
    {
        Task<string> AddInventoryItemAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default);
        Task<InventoryItem?> GetInventoryItemByIdAsync(long id, CancellationToken cancellationToken = default);
        Task UpdateQuantityAsync(long id, int quantity, CancellationToken cancellationToken = default);
    }
}
