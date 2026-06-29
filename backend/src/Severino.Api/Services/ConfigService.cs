using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Severino.Infrastructure.Data;

namespace Severino.Api.Services;

public class ConfigService : IConfigService
{
    private readonly SeverinoDbContext _db;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "config_all";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    public ConfigService(SeverinoDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<string?> GetAsync(string key)
    {
        var entries = await GetAllCachedAsync();
        return entries.FirstOrDefault(e => e.Key == key)?.Value;
    }

    public async Task<List<ConfigEntry>> GetAllAsync()
    {
        return await GetAllCachedAsync();
    }

    public async Task<ConfigEntry?> GetEntryAsync(string key)
    {
        var entries = await GetAllCachedAsync();
        return entries.FirstOrDefault(e => e.Key == key);
    }

    public async Task UpdateAsync(string key, string value, long? adminId)
    {
        var rows = await _db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE config SET `value` = {value}, updated_by_admin_id = {adminId}, updated_at = CURRENT_TIMESTAMP WHERE `key` = {key}");

        if (rows == 0)
            throw new InvalidOperationException($"Config key '{key}' not found.");

        InvalidateCache();
    }

    public void InvalidateCache()
    {
        _cache.Remove(CacheKey);
    }

    private async Task<List<ConfigEntry>> GetAllCachedAsync()
    {
        if (_cache.TryGetValue(CacheKey, out List<ConfigEntry>? cached) && cached is not null)
            return cached;

        var entries = await _db.Database
            .SqlQuery<ConfigEntry>(
                $"SELECT id as Id, `key` as `Key`, `value` as `Value`, `type` as `Type`, description as `Description`, is_editable as `IsEditable`, updated_by_admin_id as `UpdatedByAdminId`, updated_at as `UpdatedAt`, created_at as `CreatedAt` FROM config ORDER BY `key`")
            .ToListAsync();

        _cache.Set(CacheKey, entries, CacheDuration);
        return entries;
    }
}
