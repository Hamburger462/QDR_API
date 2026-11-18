using FluentValidation;
using QDR_Server.Data.DTO;

namespace QDR_Server.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDTO>
    {
        public CreateUserValidator()
        {
            Include(new AuthCredValidator());

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username must be present.")
                .Length(6, 255).WithMessage("The username must be at least 6 characters long.");
        }
    }

    public class UpdateUserValidator : AbstractValidator<UpdateUserDTO>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.Username)
                .Length(6, 255).WithMessage("The username must be at least 6 characters long.")
                .When(x => x.Username is not null);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email cannot be empty.")
                .EmailAddress().WithMessage("Email must be in the correct format.")
                .MaximumLength(255)
                .When(x => x.Email is not null);
        }
    }
}