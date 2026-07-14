using System.Security.Claims;
using MediatR;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeighborBorrow.Application.Dtos;
using NeighborBorrow.Application.Features.Items.Commands;
using NeighborBorrow.Application.Features.Items.Queries;
using NeighborBorrow.Application.Interfaces; 

namespace NeighborBorrow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(IMediator mediator, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() 
        => Ok(await mediator.Send(new GetAllItemsQuery()));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var item = await mediator.Send(new GetItemByIdQuery(id));
        return item is not null ? Ok(item) : NotFound("Вещь не найдена");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateItemRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var command = mapper.Map<CreateItemCommand>(request) with { OwnerId = userId };
        var itemId = await mediator.Send(command);
        return Ok(new { Id = itemId });
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await mediator.Send(new DeleteItemCommand(id, userId));
        return success ? Ok(new { message = "Удалено" }) : Forbid();
    }

    [Authorize]
    [HttpPost("{id}/images")]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file, [FromServices] IPhotoService photoService)
    {
        if (file == null || file.Length == 0) return BadRequest("Файл не выбран");

        using var stream = file.OpenReadStream();

        var imageUrl = await photoService.UploadPhotoAsync(stream, file.FileName);

        if (string.IsNullOrEmpty(imageUrl)) return BadRequest("Ошибка при загрузке в облако");

        var imageId = await mediator.Send(new AddItemImageCommand(id, imageUrl));

        return Ok(new { ImageId = imageId, Url = imageUrl });
    }
}