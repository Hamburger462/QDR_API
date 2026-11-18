using FluentValidation;
using QDR_Server.Data.DTO;

namespace QDR_Server.Validators
{
    public class EventInfoValidator : AbstractValidator<IEventInfo>
    {
        public EventInfoValidator()
        {
            RuleFor(x => x.Name).MaximumLength(255);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Location).MaximumLength(255);
        }
    }

    public class CreateEventValidator : AbstractValidator<CreateEventDTO>
    {
        public CreateEventValidator()
        {
            Include(new EventInfoValidator());

            RuleFor(x => x.Name).NotEmpty().WithMessage("Event name must be present.");
            RuleFor(x => x.Location).NotEmpty().WithMessage("Location must be present.");
            RuleFor(x => x.Date).NotEmpty().WithMessage("Date must be present.");
            RuleFor(x => x.OrganizationID).NotEmpty().WithMessage("Organization must be present.");
        }
    }

    public class UpdateEventValidator : AbstractValidator<UpdateEventDTO>
    {
        public UpdateEventValidator()
        {
            Include(new EventInfoValidator());

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Event name cannot be empty.")
                .When(x => x.Name is not null);

            RuleFor(x => x.Location)
                .NotEmpty().WithMessage("Location cannot be empty.")
                .When(x => x.Location is not null);

            RuleFor(x => x.Date)
                .Must(d => d != default(DateTime)).WithMessage("Date must be a valid date.")
                .When(x => x.Date.HasValue);
        }
    }
}