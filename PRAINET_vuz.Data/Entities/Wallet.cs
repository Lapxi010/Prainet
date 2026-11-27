namespace PRAINET_vuz.Data.Entities;

public class Wallet : BaseEntity
{
    public decimal Balance { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}
