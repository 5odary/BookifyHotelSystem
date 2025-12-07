using FluentValidation;
using Bookify.Core.DTOs.RoomType;


namespace Bookify.PL.Validators.RoomType
{
    public class CreateRoomTypeDtoValidator : AbstractValidator<CreateRoomTypeDto>
    {
        public CreateRoomTypeDtoValidator()
        {
            RuleFor(x => x.RName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        }
    }
}