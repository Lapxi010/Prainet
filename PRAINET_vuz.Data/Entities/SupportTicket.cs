using PRAINET_vuz.Common.Enums;

namespace PRAINET_vuz.Data.Entities;

public class SupportTicket : BaseEntity
{
    public string Subject { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public User User { get; set; } = null!;
    public User? AssignedHelper { get; set; }
    public ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
}
