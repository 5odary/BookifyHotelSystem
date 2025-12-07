using FluentValidation;
using Bookify.Core.DTOs.Booking;


namespace Bookify.PL.Validators.Booking
{
    public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingDtoValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.RoomId).GreaterThan(0);
            RuleFor(x => x.CheckIn).LessThan(x => x.CheckOut).WithMessage("CheckIn must be before CheckOut");
        }
    }
}