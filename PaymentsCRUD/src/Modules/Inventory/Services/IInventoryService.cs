using PaymentsCRUD.src.Modules.Inventory.Entities;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.src.Modules.Inventory.Services
{
    public interface IInventoryService
    {
        Task<Result<string>> AddInventoryItemAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default);
        Task<InventoryItem?> GetInventoryItemByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result> UpdateQuantityAsync(long id, int quantity, CancellationToken cancellationToken = default);
    }
}
