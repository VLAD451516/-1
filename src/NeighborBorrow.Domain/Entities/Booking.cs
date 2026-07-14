using NeighborBorrow.Domain.Common;
using NeighborBorrow.Domain.Enums;

namespace NeighborBorrow.Domain.Entities;

public class Booking : BaseEntity
{
    public Guid ItemId { get; set; }
    public virtual Item Item { get; set; } = null!;
    public Guid RenterId { get; set; }
    public virtual User Renter { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
}