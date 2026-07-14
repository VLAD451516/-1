using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Items.Queries;

public record GetAllItemsQuery : IRequest<List<Item>>;

public class GetAllItemsHandler(IApplicationDbContext context) : IRequestHandler<GetAllItemsQuery, List<Item>>
{
    public async Task<List<Item>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken)
    {
        return await context.Items
            .Include(i => i.Owner)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}