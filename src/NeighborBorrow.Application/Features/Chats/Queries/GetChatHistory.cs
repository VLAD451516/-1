using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Chats.Queries;

public record GetChatHistoryQuery(Guid UserId, Guid ContactId) : IRequest<List<ChatMessage>>;

public class GetChatHistoryHandler(IApplicationDbContext context) : IRequestHandler<GetChatHistoryQuery, List<ChatMessage>>
{
    public async Task<List<ChatMessage>> Handle(GetChatHistoryQuery request, CancellationToken cancellationToken)
    {
        return await context.ChatMessages
            .Where(m => (m.SenderId == request.UserId && m.ReceiverId == request.ContactId) ||
                        (m.SenderId == request.ContactId && m.ReceiverId == request.UserId))
            .OrderBy(m => m.CreatedAt) 
            .ToListAsync(cancellationToken);
    }
}