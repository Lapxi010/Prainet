namespace PRAINET_vuz.Data.Entities;

public class ApiKey : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
