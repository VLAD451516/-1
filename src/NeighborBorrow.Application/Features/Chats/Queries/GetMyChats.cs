using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;

namespace NeighborBorrow.Application.Features.Chats.Queries;

public record GetMyChatsQuery(Guid UserId) : IRequest<List<ChatContactDto>>;

public record ChatContactDto(Guid ContactId, string ContactName, string LastMessage, DateTime LastMessageDate);

public class GetMyChatsHandler(IApplicationDbContext context) : IRequestHandler<GetMyChatsQuery, List<ChatContactDto>>
{
    public async Task<List<ChatContactDto>> Handle(GetMyChatsQuery request, CancellationToken cancellationToken)
    {
        var messages = await context.ChatMessages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == request.UserId || m.ReceiverId == request.UserId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);

        return messages
            .GroupBy(m => m.SenderId == request.UserId ? m.ReceiverId : m.SenderId)
            .Select(g => {
                var lastMsg = g.First();
                var contact = lastMsg.SenderId == request.UserId ? lastMsg.Receiver : lastMsg.Sender;
                return new ChatContactDto(
                    contact.Id,
                    contact.FullName,
                    lastMsg.Text,
                    lastMsg.CreatedAt
                );
            })
            .ToList();
    }
}