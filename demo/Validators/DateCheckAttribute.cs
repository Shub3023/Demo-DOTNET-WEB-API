using System.ComponentModel.DataAnnotations;

namespace DemoApp.Validators
{
    public class DateCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var date = (DateTime?)value;
            if (date < DateTime.Now)
            {
                return new ValidationResult("The must be greater or equal to today's date");
            }
            return ValidationResult.Success;
        }
    }
}
