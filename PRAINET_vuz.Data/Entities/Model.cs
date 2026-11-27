namespace PRAINET_vuz.Data.Entities;

public class Model : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public decimal InputPrice { get; set; }
    public decimal OutputPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Provaider Provaider { get; set; } = null!;
    public ICollection<UsageRecord> UsageRecords { get; set; } = new List<UsageRecord>();
}
