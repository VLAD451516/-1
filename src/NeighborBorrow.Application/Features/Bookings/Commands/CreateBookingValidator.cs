using FluentValidation;

namespace NeighborBorrow.Application.Features.Bookings.Commands;

public class CreateBookingValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty();
        RuleFor(x => x.StartDate).GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Дата начала не может быть в прошлом");
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate).WithMessage("Дата окончания должна быть позже даты начала");
    }
}