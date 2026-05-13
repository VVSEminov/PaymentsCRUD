using PaymentsCRUD.src.Shared.Enums;

namespace PaymentsCRUD.src.Modules.Orders.DTOs
{
    public record OrderResponse
    {
        public string PublicId { get; init; } = default!;
        public string CustomerId { get; init; } = default!;
        public decimal TotalAmount { get; init; }
        public OrderStatus Status { get; init; } = OrderStatus.Pending;
    }
}
