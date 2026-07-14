using FluentValidation;

namespace NeighborBorrow.Application.Features.Users.Commands;

public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Некорректный формат Email");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Пароль должен быть не менее 6 символов");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
    }
}