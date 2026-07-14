using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Bookings.Queries;

public record GetMyItemsRequestsQuery(Guid UserId) : IRequest<List<Booking>>;

public class GetMyItemsRequestsHandler(IApplicationDbContext context) : IRequestHandler<GetMyItemsRequestsQuery, List<Booking>>
{
    public async Task<List<Booking>> Handle(GetMyItemsRequestsQuery request, CancellationToken cancellationToken)
    {
        // Ищем все бронирования, где ВЛАДЕЛЕЦ вещи - текущий пользователь
        return await context.Bookings
            .Include(b => b.Item)
            .Include(b => b.Renter)
            .Where(b => b.Item.OwnerId == request.UserId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}