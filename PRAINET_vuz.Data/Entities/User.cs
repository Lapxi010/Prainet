using PRAINET_vuz.Common.Enums;

namespace PRAINET_vuz.Data.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime CreatedAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public Wallet? Wallet { get; set; }
    public UserSettings? Settings { get; set; }
    public ApiKey? ApiKey { get; set; }
    public ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<UsageRecord> UsageRecords { get; set; } = new List<UsageRecord>();
    public ICollection<SupportTicket> Tickets { get; set; } = new List<SupportTicket>();
    public ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
}
