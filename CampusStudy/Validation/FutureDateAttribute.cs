using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CampusStudy.Validation
{
    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public FutureDateAttribute()
        {
            ErrorMessage = "Session start time must be in the future.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dt && dt <= DateTime.Now)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("data-val-futuredate", ErrorMessage!);
        }
    }
}
