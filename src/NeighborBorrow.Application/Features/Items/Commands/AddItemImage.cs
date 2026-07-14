using MediatR;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Items.Commands;

public record AddItemImageCommand(Guid ItemId, string ImageUrl) : IRequest<Guid>;

public class AddItemImageHandler(IApplicationDbContext context) : IRequestHandler<AddItemImageCommand, Guid>
{
    public async Task<Guid> Handle(AddItemImageCommand request, CancellationToken cancellationToken)
    {
        var itemImage = new NeighborBorrow.Domain.Entities.ItemImage
        {
            ItemId = request.ItemId,
            Url = request.ImageUrl,
            IsMain = false
        };

        context.ItemImages.Add(itemImage);
        await context.SaveChangesAsync(cancellationToken);
        return itemImage.Id;
    }
}