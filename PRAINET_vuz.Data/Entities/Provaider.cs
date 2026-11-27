namespace PRAINET_vuz.Data.Entities;

public class Provaider : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string? ApiKey { get; set; }

    public ICollection<Model> Models { get; set; } = new List<Model>();
}
