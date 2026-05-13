using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Payments.Entities;

namespace PaymentsCRUD.src.Modules.Payments.Infrastructure
{
    public class PaymentsDbContext : DbContext
    {
        public DbSet<Payment> Payments => Set<Payment>();

        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentsDbContext).Assembly);
        }
    }
}
