namespace PRAINET_vuz.Data.Entities;

public class UserRole : BaseEntity
{
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
