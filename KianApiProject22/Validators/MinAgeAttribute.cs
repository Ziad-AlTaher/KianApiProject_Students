using System.ComponentModel.DataAnnotations;

namespace KianApiProject22.Validators;

public class MinAgeAttribute(int minAge) : ValidationAttribute
{
    private readonly int _minAge = minAge;
    //public MinAgeAttribute(int minAge)
    //{
    //    _minAge = minAge;
    //    ErrorMessage = $"Age must be at least {_minAge} years.";
    //}
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime dateOfBirth)
        {
            if (DateTime.Today < dateOfBirth.AddYears(_minAge))
                return new ValidationResult($"{validationContext.DisplayName} should be at least {_minAge} Yo");


            return ValidationResult.Success;
        }
        else
            return new ValidationResult("value Must be a date ");
    }

    //public override bool IsValid(object? value)
    //{
    //    if (value is DateTime dateOfBirth)
    //    {
    //        if (DateTime.Today < dateOfBirth.AddYears(_minAge))
    //            return false;

    //        return true;
    //    }
    //    else
    //        return false;
    //}
}
