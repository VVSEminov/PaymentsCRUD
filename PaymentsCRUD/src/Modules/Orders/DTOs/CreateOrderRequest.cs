namespace PaymentsCRUD.src.Modules.Orders.DTOs
{
    public record CreateOrderRequest
    {
        public string CustomerId { get; init; } = default!;
        public decimal TotalAmount { get; init; }
    }
}
