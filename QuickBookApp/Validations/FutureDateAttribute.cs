using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.Validations
{
    public class FutureDateAttribute : ValidationAttribute , IClientModelValidator
    {
        public FutureDateAttribute()
        {
            ErrorMessage = "Date must be in the future";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success; 

            if (value is DateTime dateTimeValue)
            {
                if (dateTimeValue.Date < DateTime.Today)
                    return new ValidationResult("choose a future date");
                else
                    return ValidationResult.Success;
            }

            return new ValidationResult("Invalid date");
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-futuredate", ErrorMessage);
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
                attributes.Add(key, value);
        }
    }
}