namespace NeighborBorrow.Application.Dtos;

public record CreateReviewRequest(
    Guid BookingId,
    int Rating, // От 1 до 5
    string Comment
);