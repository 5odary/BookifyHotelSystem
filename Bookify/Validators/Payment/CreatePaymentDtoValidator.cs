using FluentValidation;
using Bookify.Core.DTOs.Payment;


namespace Bookify.PL.Validators.Payment
{
    public class CreatePaymentDtoValidator : AbstractValidator<CreatePaymentDto>
    {
        public CreatePaymentDtoValidator()
        {
            RuleFor(x => x.BookingId).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0);
        }
    }
}