using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MediatR;
using NeighborBorrow.Application.Features.Chats.Commands;

namespace NeighborBorrow.Infrastructure.Hubs;

[Authorize]
public class ChatHub(IMediator mediator) : Hub
{
    public async Task SendMessage(string receiverId, string message)
    {
        var senderIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(senderIdStr)) return;

        var senderId = Guid.Parse(senderIdStr);
        var targetReceiverId = Guid.Parse(receiverId);

        await mediator.Send(new SaveChatMessageCommand(senderId, targetReceiverId, message));

        await Clients.User(receiverId).SendAsync("ReceiveMessage", senderIdStr, message);
    }
}