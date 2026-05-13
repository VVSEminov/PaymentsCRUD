using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Inventory.Infrastructure;
using PaymentsCRUD.src.Modules.Orders.Infrastructure;
using PaymentsCRUD.src.Modules.Payments.Infrastructure;
using PaymentsCRUD.src.Modules.Inventory.Services;
using PaymentsCRUD.src.Modules.Payments.Services;
using PaymentsCRUD.src.Modules.Orders.Services;
using PaymentsCRUD.src.Shared.Infrastructure.Ids;

namespace PaymentsCRUD.src.Shared.Infrastructure
{
    public static class EfServiceCollectionExtensions
    {
        public static IServiceCollection AddAppDbContexts(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            services.AddDbContext<OrdersDbContext>(options => options.UseSqlServer(connectionString));
            services.AddDbContext<PaymentsDbContext>(options => options.UseSqlServer(connectionString));
            services.AddDbContext<InventoryDbContext>(options => options.UseSqlServer(connectionString));
            services.AddSingleton<IExternalIdGenerator, UuidV8ExternalIdGenerator>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<OrderService>();

            return services;
        }
    }
}
