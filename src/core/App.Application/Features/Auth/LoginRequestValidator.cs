using FluentValidation;

namespace App.Application.Features.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.UsernameOrEmail)
                .NotEmpty().WithMessage("Username veya email gereklidir");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre gereklidir");
        }
    }
}
