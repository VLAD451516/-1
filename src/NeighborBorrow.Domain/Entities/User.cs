using NeighborBorrow.Domain.Common;

namespace NeighborBorrow.Domain.Entities;

public class User : BaseEntity
{
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public double RatingAsOwner { get; set; }
    public double RatingAsRenter { get; set; }
    public virtual ICollection<Item> Items { get; set; } = [];
    public virtual ICollection<Booking> Bookings { get; set; } = [];
}