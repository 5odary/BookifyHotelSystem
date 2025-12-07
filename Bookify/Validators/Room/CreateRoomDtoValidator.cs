using FluentValidation;
using Bookify.Core.DTOs.Room;


namespace Bookify.PL.Validators.Room
{
    public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
    {
        public CreateRoomDtoValidator()
        {
            RuleFor(x => x.RoomNumber).NotEmpty().MaximumLength(10);
            RuleFor(x => x.FloorNumber).GreaterThanOrEqualTo(0);
            RuleFor(x => x.RoomTypeId).GreaterThan(0);
        }
    }
}