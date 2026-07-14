using NeighborBorrow.Domain.Common;

namespace NeighborBorrow.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public required string Text { get; set; }
    
    public Guid SenderId { get; set; }
    public virtual User Sender { get; set; } = null!;
    
    public Guid ReceiverId { get; set; }
    public virtual User Receiver { get; set; } = null!;

    public bool IsRead { get; set; } = false;
}