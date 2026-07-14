using FluentValidation;

namespace NeighborBorrow.Application.Features.Items.Commands;

public class CreateItemValidator : AbstractValidator<CreateItemCommand>
{
    public CreateItemValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(10);
        RuleFor(x => x.PricePerDay).GreaterThan(0).WithMessage("Цена должна быть больше нуля");
        RuleFor(x => x.DepositAmount).GreaterThanOrEqualTo(0);
    }
}