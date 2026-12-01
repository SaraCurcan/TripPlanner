using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Validations;
    public class FutureDateValidations : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if ( value is null)
            {
            return ValidationResult.Success;
            }

        if (value is DateTime date && date.Date >= DateTime.Now.Date)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "The date must be today or in the future");
    }

    }
