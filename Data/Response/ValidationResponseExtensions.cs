using FluentValidation.Results;

namespace QDR_Server.Data.Response
{
    public record ValidationError(string PropertyName, string ErrorMessage);

    public static class ValidationResultExtensions
    {
        // Only the property name and message go back to the client.
        // ValidationFailure also carries AttemptedValue, which can be a password.
        public static List<ValidationError> ToErrorResponse(this ValidationResult result) =>
            result.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)).ToList();
    }
}