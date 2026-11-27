namespace PRAINET_vuz.Data.Entities;

public class UserSettings : BaseEntity
{
    public bool NotifyByEmail { get; set; } = true;
    public bool NotifyByTelegram { get; set; }

    public User User { get; set; } = null!;
}
