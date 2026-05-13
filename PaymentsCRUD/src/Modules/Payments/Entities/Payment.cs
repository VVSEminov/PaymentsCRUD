using PaymentsCRUD.src.Shared.Enums;

namespace PaymentsCRUD.src.Modules.Payments.Entities
{
    public class Payment
    {
        public long Id { get; set; }
        public string PublicId { get; set; } = default!;
        public long OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
