using PaymentsCRUD.src.Modules.Orders.DTOs;
using PaymentsCRUD.src.Modules.Orders.Entities;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.src.Modules.Orders.Services
{
    public interface IOrderService
    {
        Task<Result<string>> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
        Task<Result<Order>> GetOrderByPublicIdAsync(string publicId, CancellationToken cancellationToken = default);
        Task<Result<Order>> GetOrderByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result> CompleteAsync(long id, CancellationToken cancellationToken = default);
    }
}
