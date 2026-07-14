using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;
using NeighborBorrow.Domain.Enums;

namespace NeighborBorrow.Application.Features.Reviews.Commands;

public record CreateReviewCommand(Guid BookingId, Guid AuthorId, int Rating, string Comment) : IRequest<bool>;

public class CreateReviewHandler(IApplicationDbContext context) : IRequestHandler<CreateReviewCommand, bool>
{
    public async Task<bool> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var booking = await context.Bookings
            .Include(b => b.Item)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking == null || booking.Status != BookingStatus.Completed || booking.RenterId != request.AuthorId)
            return false;

        var owner = await context.Users.FindAsync([booking.Item.OwnerId], cancellationToken);
        if (owner != null)
        {
            owner.RatingAsOwner = (owner.RatingAsOwner + request.Rating) / 2.0;
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}