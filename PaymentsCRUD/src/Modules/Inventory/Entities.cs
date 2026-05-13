namespace PaymentsCRUD.src.Modules.Inventory.Entities
{
    public class InventoryItem
    {
        public long Id { get; set; }
        public string PublicId { get; set; } = default!;
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Location { get; set; }
        public DateTime LastUpdated { get; set; }
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
