using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Domain.Common;
using NeighborBorrow.Domain.Entities;
using NeighborBorrow.Application.Interfaces; 

namespace NeighborBorrow.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext    
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ItemImage> ItemImages => Set<ItemImage>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
    }
}