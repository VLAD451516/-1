using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Domain.Entities;

namespace NeighborBorrow.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Item> Items { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<ItemImage> ItemImages { get; }

    DbSet<ChatMessage> ChatMessages { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}