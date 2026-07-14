using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeighborBorrow.Application.Features.Chats.Queries;

namespace NeighborBorrow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ChatsController(IMediator mediator) : ControllerBase
{
    [HttpGet("history/{contactId}")]
    public async Task<IActionResult> GetHistory(Guid contactId)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var history = await mediator.Send(new GetChatHistoryQuery(userId, contactId));
        
        return Ok(history);
    }

    [HttpGet("my-contacts")]
    public async Task<IActionResult> GetMyContacts()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var contacts = await mediator.Send(new GetMyChatsQuery(userId));
        
        return Ok(contacts);
    }
}