using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Enums;

namespace NeighborBorrow.Application.Features.Bookings.Commands;

public record UpdateBookingStatusCommand(Guid BookingId, Guid UserId, BookingStatus NewStatus) : IRequest<bool>;

public class UpdateBookingStatusHandler(IApplicationDbContext context) : IRequestHandler<UpdateBookingStatusCommand, bool>
{
    public async Task<bool> Handle(UpdateBookingStatusCommand request, CancellationToken cancellationToken)
    {
        var booking = await context.Bookings
            .Include(b => b.Item)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking == null || booking.Item.OwnerId != request.UserId)
            return false;

        booking.Status = request.NewStatus;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}