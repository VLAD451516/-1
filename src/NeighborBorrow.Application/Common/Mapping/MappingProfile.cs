using AutoMapper;
using NeighborBorrow.Application.Dtos;
using NeighborBorrow.Application.Features.Items.Commands;
using NeighborBorrow.Application.Features.Users.Commands; 
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Common.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
{
    CreateMap<CreateItemRequest, CreateItemCommand>()
        .ConstructUsing(src => new CreateItemCommand(
            src.Title, 
            src.Description, 
            src.PricePerDay, 
            src.DepositAmount, 
            src.Latitude, 
            src.Longitude, 
            Guid.Empty 
        ));

    CreateMap<CreateItemCommand, Item>();
}
}