namespace NeighborBorrow.Application.Dtos;

public record CreateBookingRequest(
    Guid ItemId,
    DateTime StartDate,
    DateTime EndDate
);