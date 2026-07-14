using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Bookings.Queries;

public record GetMyRentsQuery(Guid UserId) : IRequest<List<Booking>>;

public class GetMyRentsHandler(IApplicationDbContext context) : IRequestHandler<GetMyRentsQuery, List<Booking>>
{
    public async Task<List<Booking>> Handle(GetMyRentsQuery request, CancellationToken cancellationToken)
    {
        return await context.Bookings
            .Include(b => b.Item)
            .Where(b => b.RenterId == request.UserId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}