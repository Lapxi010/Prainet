namespace PRAINET_vuz.Data.Entities;

public class Payment : BaseEntity
{
    public decimal TotalSum { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
