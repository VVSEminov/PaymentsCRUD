using PaymentsCRUD.src.Shared.Enums;

namespace PaymentsCRUD.src.Modules.Orders.Entities
{
    public class Order
    {
        public long Id { get; set; }
        public string PublicId { get; set; } = default!;
        public string CustomerId { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
