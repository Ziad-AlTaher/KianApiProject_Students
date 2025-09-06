using FluentValidation;
using KianApiProject22.Contracts.DTOs;

namespace KianApiProject22.Validators;

public class StudentValidator : AbstractValidator<WriteStudentDto>
{
    public StudentValidator()
    {
        RuleFor(s => s.FirstName)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(100).WithMessage("First Name cannot exceed 100 characters.");
        RuleFor(s => s.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .MaximumLength(100).WithMessage("Last Name cannot exceed 100 characters.");
        RuleFor(s => s.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters.");
        RuleFor(s => s.Phone)
            .Matches(RegexPatterns.NumbersOnly).When(s => !string.IsNullOrEmpty(s.Phone))
            .WithMessage("Phone number can contain numbers only.");
        RuleFor(s => s.DateOfBirth)
            .LessThan(DateTime.Now.AddYears(-18)).WithMessage("Student must be at least 18 years old.");
        RuleFor(s => s.EnrollmentDate)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("Enrollment date cannot be in the future.");
    }
}
public static class ErrorMessages
{
    public static string Required = "{PropertyName} is required.";
}