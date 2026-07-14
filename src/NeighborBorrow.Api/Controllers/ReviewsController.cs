using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeighborBorrow.Application.Dtos;
using NeighborBorrow.Application.Features.Reviews.Commands;

namespace NeighborBorrow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReviewsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateReviewRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var success = await mediator.Send(new CreateReviewCommand(
            request.BookingId, userId, request.Rating, request.Comment));

        return success ? Ok(new { Message = "Отзыв оставлен" }) : BadRequest("Ошибка при создании отзыва");
    }
}