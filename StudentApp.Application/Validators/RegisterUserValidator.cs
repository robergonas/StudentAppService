using FluentValidation;
using StudentApp.Application.Features.Users.Commands.RegisterUser;

namespace StudentApp.Application.Validators
{
    public class RegisterUserValidator: AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserValidator() {
            RuleFor(x => x.Username).NotEmpty().MinimumLength(5);
            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .Matches(@"[A-Z]").WithMessage("Debe tener al menos una mayúscula")
                .Matches(@"[0-9]").WithMessage("Debe tener al menos un número");
            RuleFor(x => x.DocumentNumber).NotEmpty();
        }
    }
}
