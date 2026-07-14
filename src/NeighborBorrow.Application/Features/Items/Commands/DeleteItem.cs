using MediatR;
using NeighborBorrow.Application.Interfaces;

namespace NeighborBorrow.Application.Features.Items.Commands;

public record DeleteItemCommand(Guid Id, Guid UserId) : IRequest<bool>;

public class DeleteItemHandler(IApplicationDbContext context) : IRequestHandler<DeleteItemCommand, bool>
{
    public async Task<bool> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
    {
        var item = await context.Items.FindAsync([request.Id], cancellationToken);
        
        if (item == null || item.OwnerId != request.UserId) 
            return false;

        item.DeletedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        
        return true;
    }
}