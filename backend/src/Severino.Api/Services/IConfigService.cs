namespace Severino.Api.Services;

public interface IConfigService
{
    Task<string?> GetAsync(string key);
    Task<List<ConfigEntry>> GetAllAsync();
    Task<ConfigEntry?> GetEntryAsync(string key);
    Task UpdateAsync(string key, string value, long? adminId);
    void InvalidateCache();
}

public class ConfigEntry
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Type { get; set; } = "string";
    public string? Description { get; set; }
    public bool IsEditable { get; set; } = true;
    public long? UpdatedByAdminId { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
