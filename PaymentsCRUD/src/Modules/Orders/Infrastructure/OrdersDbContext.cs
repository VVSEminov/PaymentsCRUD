using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Orders.Entities;

namespace PaymentsCRUD.src.Modules.Orders.Infrastructure
{
    public class OrdersDbContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();

        public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersDbContext).Assembly);
        }
    }
}
