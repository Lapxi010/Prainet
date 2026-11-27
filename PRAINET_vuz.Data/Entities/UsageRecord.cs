using PRAINET_vuz.Common.Enums;

namespace PRAINET_vuz.Data.Entities;

public class UsageRecord : BaseEntity
{
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal CreditsCharged { get; set; }
    public UsageStatus Status { get; set; } = UsageStatus.Pending;
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public ApiKey ApiKey { get; set; } = null!;
    public Model Model { get; set; } = null!;
}
