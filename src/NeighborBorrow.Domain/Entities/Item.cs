using NeighborBorrow.Domain.Common;

namespace NeighborBorrow.Domain.Entities;

public class Item : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public decimal PricePerDay { get; set; }
    public decimal DepositAmount { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Guid OwnerId { get; set; }
    public virtual User Owner { get; set; } = null!;
    public virtual ICollection<ItemImage> Images { get; set; } = [];
    public virtual ICollection<Booking> Bookings { get; set; } = [];
}