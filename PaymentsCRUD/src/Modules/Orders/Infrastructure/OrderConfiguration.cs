using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsCRUD.src.Modules.Orders.Entities;

namespace PaymentsCRUD.src.Modules.Orders.Infrastructure
{
    public class OrdersConfiguration: IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).ValueGeneratedOnAdd();
            builder.Property(o => o.PublicId).IsRequired().HasMaxLength(26);
            builder.HasIndex(o => o.PublicId).IsUnique();
            builder.Property(o => o.CustomerId).IsRequired();
            builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Property(o => o.Status).HasConversion<string>();
            builder.Property(o => o.RowVersion).IsRowVersion();
        }
    }
}
