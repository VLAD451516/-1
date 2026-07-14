namespace NeighborBorrow.Domain.Entities;

public class ItemImage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ItemId { get; set; }
    public required string Url { get; set; }
    public bool IsMain { get; set; }
}