using FluentValidation;
using PaymentsCRUD.src.Modules.Orders.DTOs;

namespace PaymentsCRUD.src.Modules.Orders.Validation
{
    public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("CustomerId is required.");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("TotalAmount cannot be negative.");
        }
    }
}