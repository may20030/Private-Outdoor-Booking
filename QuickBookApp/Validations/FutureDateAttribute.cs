using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.Validations
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            DateTime inputDate = (DateTime)value;

            if (inputDate.Date < DateTime.Today)
            {
                return new ValidationResult("Date cannot be in the past.");
            }

            return ValidationResult.Success;
        }
    }
}
