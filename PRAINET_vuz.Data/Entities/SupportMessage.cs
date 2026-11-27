namespace PRAINET_vuz.Data.Entities;

public class SupportMessage : BaseEntity
{
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public SupportTicket Ticket { get; set; } = null!;
    public User Sender { get; set; } = null!;
}
