using Core.DTO;
using FluentValidation;

namespace Core.Validators;

public class LoginRequestValidator:AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(user => user.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email address format");

        RuleFor(user => user.Password)
            .NotEmpty()
            .WithMessage("Password is required");
    }
}