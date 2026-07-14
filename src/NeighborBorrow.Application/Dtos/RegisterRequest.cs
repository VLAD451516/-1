namespace NeighborBorrow.Application.Dtos;

public record RegisterRequest(
    string Email,
    string Password,
    string FullName
);