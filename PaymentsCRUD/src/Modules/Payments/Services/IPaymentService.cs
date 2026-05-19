using PaymentsCRUD.src.Modules.Payments.Entities;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.src.Modules.Payments.Services
{
    public interface IPaymentService
    {
        Task<Result<string>> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<Payment?> GetPaymentByIdAsync(long id, CancellationToken cancellationToken = default);
    }
}
