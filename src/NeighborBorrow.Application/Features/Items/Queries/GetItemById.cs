using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Items.Queries;

public record GetItemByIdQuery(Guid Id) : IRequest<Item?>;

public class GetItemByIdHandler(IApplicationDbContext context) : IRequestHandler<GetItemByIdQuery, Item?>
{
    public async Task<Item?> Handle(GetItemByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.Items
            .Include(i => i.Owner)
            .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);
    }
}