using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeighborBorrow.Application.Dtos;
using NeighborBorrow.Application.Features.Bookings.Commands;
using NeighborBorrow.Application.Features.Bookings.Queries;
using NeighborBorrow.Domain.Enums;

namespace NeighborBorrow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookingsController(IMediator mediator) : ControllerBase
{
    // Создать бронь
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var bookingId = await mediator.Send(new CreateBookingCommand(request.ItemId, userId, request.StartDate, request.EndDate));
        return Ok(new { Id = bookingId });
    }

    // GET /api/Bookings/my-rents
    [HttpGet("my-rents")]
    public async Task<IActionResult> GetMyRents()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await mediator.Send(new GetMyRentsQuery(userId));
        return Ok(result);
    }

    // GET /api/Bookings/my-items-requests
    [HttpGet("my-items-requests")]
    public async Task<IActionResult> GetMyItemsRequests()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await mediator.Send(new GetMyItemsRequestsQuery(userId));
        return Ok(result);
    }

    // PATCH /api/Bookings/{id}/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingStatus newStatus)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await mediator.Send(new UpdateBookingStatusCommand(id, userId, newStatus));
        return success ? Ok(new { Message = "Статус обновлен" }) : Forbid();
    }
}