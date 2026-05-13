using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Inventory.Entities;

namespace PaymentsCRUD.src.Modules.Inventory.Infrastructure
{
    public class InventoryDbContext : DbContext
    {
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
        }
    }
}
