using FluentValidation;
using QDR_Server.Data.DTO;

namespace QDR_Server.Validators
{
    public class AuthCredValidator: AbstractValidator<IAuthCred>
    {
        public AuthCredValidator() {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email must be present.")
                .EmailAddress().WithMessage("Email must be in the correct format.")
                .MaximumLength(255);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password must be present.")
                .Length(8, 128).WithMessage("Password must be at least 8 characters long.");
        }
    }

    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            Include(new AuthCredValidator());
        }
    }

    public class RegisterValidator : AbstractValidator<RegisterDTO> {
        public RegisterValidator() {
            Include(new AuthCredValidator());

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username must be present.")
                .Length(6, 255).WithMessage("The username must be at least 6 characters long.");
        }
    }
}
