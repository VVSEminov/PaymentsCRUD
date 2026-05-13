using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Entities;

namespace PaymentsCRUD.src.Modules.Orders.Services
{
    public interface IOrderService
    {
        Task<string> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
        Task<Order?> GetOrderByPublicIdAsync(string publicId, CancellationToken cancellationToken = default);
        Task<Order?> GetOrderByIdAsync(long id, CancellationToken cancellationToken = default);
        Task CompleteAsync(long id, CancellationToken cancellationToken = default);
    }
}
