using MediatR;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Features.Chats.Commands;

public record SaveChatMessageCommand(Guid SenderId, Guid ReceiverId, string Text) : IRequest<Guid>;

public class SaveChatMessageHandler(IApplicationDbContext context) : IRequestHandler<SaveChatMessageCommand, Guid>
{
    public async Task<Guid> Handle(SaveChatMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new ChatMessage
        {
            SenderId = request.SenderId,
            ReceiverId = request.ReceiverId,
            Text = request.Text
        };

        context.ChatMessages.Add(message);
        await context.SaveChangesAsync(cancellationToken);

        return message.Id;
    }
}