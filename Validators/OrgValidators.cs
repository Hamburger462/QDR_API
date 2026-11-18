using FluentValidation;
using QDR_Server.Data.DTO;

namespace QDR_Server.Validators
{
    public class OrgInfoValidator : AbstractValidator<IOrgInfo>
    {
        public OrgInfoValidator()
        {
            RuleFor(x => x.Name).MaximumLength(255);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email must be in the correct format.")
                .MaximumLength(255);
        }
    }

    public class CreateOrgValidator : AbstractValidator<CreateOrgDTO>
    {
        public CreateOrgValidator()
        {
            Include(new OrgInfoValidator());

            RuleFor(x => x.Name).NotEmpty().WithMessage("Organization name must be present.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email must be present.");
        }
    }

    public class UpdateOrgValidator : AbstractValidator<UpdateOrgDTO>
    {
        public UpdateOrgValidator()
        {
            Include(new OrgInfoValidator());

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Organization name cannot be empty.")
                .When(x => x.Name is not null);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email cannot be empty.")
                .When(x => x.Email is not null);
        }
    }
}