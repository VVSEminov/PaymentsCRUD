using PaymentsCRUD.src.Modules.Payments.Entities;

namespace PaymentsCRUD.src.Modules.Payments.Services
{
    public interface IPaymentService
    {
        Task<string> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default);
    }
}
