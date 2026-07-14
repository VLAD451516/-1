namespace NeighborBorrow.Application.Dtos;

public record CreateItemRequest(
    string Title,
    string Description,
    decimal PricePerDay,
    decimal DepositAmount,
    double Latitude,
    double Longitude
);