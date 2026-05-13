using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Orders.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsCRUD.src.Modules.Payments.Entities;

namespace PaymentsCRUD.src.Modules.Payments.Infrastructure
{
    public class PaymentsConfiguration: IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).ValueGeneratedOnAdd();
            builder.Property(o => o.PublicId).IsRequired().HasMaxLength(26);
            builder.HasIndex(o => o.PublicId).IsUnique();
            builder.HasOne<Order>()
                .WithMany()
                .HasForeignKey(o => o.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Property(o => o.RowVersion).IsRowVersion();
        }
    }
}
