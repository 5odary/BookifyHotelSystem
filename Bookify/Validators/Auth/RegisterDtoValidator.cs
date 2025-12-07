using FluentValidation;
using Bookify.Core.DTOs.Auth;


namespace Bookify.PL.Validators.Auth
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Phone).NotEmpty().MaximumLength(15);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        }
    }
}