using System;
using System.ComponentModel.DataAnnotations;

namespace MediQuick.Filters
{
    /// <summary>
    /// Validates that a DateTime value is today or in the future.
    /// Usage: [FutureDate] on AppointmentRequest.RequestedDate
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class FutureDateAttribute : ValidationAttribute
    {
        public FutureDateAttribute()
        {
            ErrorMessage = "The appointment date must be today or a future date.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date < DateTime.Today)
                    return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }
}
