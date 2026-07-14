using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;
using NeighborBorrow.Domain.Enums;

namespace NeighborBorrow.Application.Features.Bookings.Commands;

public record CreateBookingCommand(
    Guid ItemId,
    Guid RenterId,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<Guid>;

public class CreateBookingHandler(IApplicationDbContext context) : IRequestHandler<CreateBookingCommand, Guid>
{
    public async Task<Guid> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var item = await context.Items.FindAsync([request.ItemId], cancellationToken);
        if (item == null) throw new Exception("Вещь не найдена");

        if (item.OwnerId == request.RenterId)
            throw new Exception("Вы не можете арендовать свою вещь");

        var isOccupied = await context.Bookings.AnyAsync(b =>
            b.ItemId == request.ItemId &&
            b.Status != BookingStatus.Cancelled &&
            request.StartDate < b.EndDate &&
            request.EndDate > b.StartDate, cancellationToken);

        if (isOccupied) throw new Exception("Даты уже заняты");

        var days = (request.EndDate - request.StartDate).Days;
        if (days <= 0) days = 1;

        var booking = new Booking
        {
            ItemId = request.ItemId,
            RenterId = request.RenterId,
            StartDate = request.StartDate.ToUniversalTime(),
            EndDate = request.EndDate.ToUniversalTime(),
            TotalPrice = days * item.PricePerDay,
            Status = BookingStatus.Pending
        };

        context.Bookings.Add(booking);
        await context.SaveChangesAsync(cancellationToken);
        return booking.Id;
    }
}