using MediatR;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Items.Commands;

public record CreateItemCommand(
    string Title = "", 
    string Description = "", 
    decimal PricePerDay = 0, 
    decimal DepositAmount = 0, 
    double Latitude = 0, 
    double Longitude = 0,
    Guid OwnerId = default
) : IRequest<Guid>;

public class CreateItemHandler(IApplicationDbContext context, AutoMapper.IMapper mapper) 
    : IRequestHandler<CreateItemCommand, Guid>
{
    public async Task<Guid> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        var item = mapper.Map<Item>(request);

        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item.Id;
    }
}