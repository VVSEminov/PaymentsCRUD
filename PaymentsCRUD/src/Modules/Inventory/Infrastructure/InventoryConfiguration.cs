using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsCRUD.src.Modules.Inventory.Entities;

namespace PaymentsCRUD.src.Modules.Inventory.Infrastructure
{
    public class InventoryConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.ToTable("InventoryItems");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).ValueGeneratedOnAdd();
            builder.Property(i => i.PublicId).IsRequired().HasMaxLength(26);
            builder.HasIndex(i => i.PublicId).IsUnique();
            builder.Property(i => i.ProductId).IsRequired();
            builder.Property(i => i.Quantity).IsRequired();
            builder.Property(i => i.Location).HasMaxLength(200);
            builder.Property(i => i.LastUpdated).IsRequired();
            builder.Property(i => i.RowVersion).IsRowVersion();
        }
    }
}
