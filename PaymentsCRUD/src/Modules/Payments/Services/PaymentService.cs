using Microsoft.EntityFrameworkCore;
using PaymentsCRUD.src.Modules.Payments.Entities;
using PaymentsCRUD.src.Modules.Payments.Infrastructure;
using PaymentsCRUD.src.Shared.Infrastructure.Ids;

namespace PaymentsCRUD.src.Modules.Payments.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ILogger<PaymentService> _logger;
        private readonly PaymentsDbContext _paymentsDbContext;
        private readonly IExternalIdGenerator _externalIdGenerator;

        public PaymentService(ILogger<PaymentService> logger, PaymentsDbContext paymentsDbContext, IExternalIdGenerator externalIdGenerator)
        {
            _logger = logger;
            _paymentsDbContext = paymentsDbContext;
            _externalIdGenerator = externalIdGenerator;
        }

        public async Task<string> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (payment.OrderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(payment.OrderId), "OrderId must be a valid internal identifier.");
            }

            if (payment.TotalAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(payment.TotalAmount), "TotalAmount cannot be negative.");
            }

            payment.PublicId = string.IsNullOrWhiteSpace(payment.PublicId) ? _externalIdGenerator.Create() : payment.PublicId;
            _logger.LogInformation("Adding payment with id {PaymentId} for order {OrderId}", payment.Id, payment.OrderId);
            _paymentsDbContext.Payments.Add(payment);
            await _paymentsDbContext.SaveChangesAsync(cancellationToken);
            return payment.PublicId;
        }

        public async Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _paymentsDbContext.Payments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
    }
}
