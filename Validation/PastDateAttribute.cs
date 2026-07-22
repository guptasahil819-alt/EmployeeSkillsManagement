using System.ComponentModel.DataAnnotations;

namespace EmployeeSkillsManagement.Validation;

public class PastDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("Date of Birth is required");

        DateTime dob = (DateTime)value;

        if (dob >= DateTime.Today)
            return new ValidationResult("Date of Birth must be in the past");

        return ValidationResult.Success;
    }
}