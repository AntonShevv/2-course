using System;
using System.ComponentModel.DataAnnotations;

namespace WindowsFormsApp2
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date < DateTime.Now)
                {
                    return new ValidationResult("Год постройки не может быть в прошлом.");
                }
            }
            return ValidationResult.Success;
        }
    }
}