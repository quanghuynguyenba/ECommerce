using Core.DTO;
using FluentValidation;

namespace Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(dest => dest.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email address format");
        RuleFor(dest => dest.Password)
            .NotEmpty()
            .WithMessage("Password is required")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long")
            .Matches(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$")
            .WithMessage("password must contain at least eight characters, at least one number and both lower and uppercase letters and special characters");
        RuleFor(dest => dest.PersonName)
            .NotEmpty()
            .WithMessage("Person name is required")
            .Length(1,50)
            .WithMessage("Person name must be between 1 to 50 characters long");
        RuleFor(dest => dest.Gender)
            .IsInEnum()
            .WithMessage("Gender must be Male, Female, or Others");
    }
}