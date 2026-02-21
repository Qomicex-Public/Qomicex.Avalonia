using System.Text.Json;
using Qomicex.ModRecommenderModelLib.Abstractions;
using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Data;

/// <summary>
/// 用户行为数据仓库实现（JSON文件存储）
/// </summary>
public class UserBehaviorRepository : IUserBehaviorRepository
{
    private readonly string _dataDirectory;
    private readonly string _behaviorsFilePath;
    private readonly string _preferencesFilePath;
    private readonly List<UserBehavior> _behaviors;
    private readonly Dictionary<string, UserPreference> _preferences;
    private readonly JsonSerializerOptions _jsonOptions;

    public UserBehaviorRepository(string? dataDirectory = null)
    {
        _dataDirectory = dataDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        _behaviorsFilePath = Path.Combine(_dataDirectory, "user_behaviors.json");
        _preferencesFilePath = Path.Combine(_dataDirectory, "user_preferences.json");

        _behaviors = [];
        _preferences = new Dictionary<string, UserPreference>();
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // 确保目录存在并加载数据
        Directory.CreateDirectory(_dataDirectory);
        LoadDataAsync().GetAwaiter().GetResult();
    }

    private async Task LoadDataAsync()
    {
        if (File.Exists(_behaviorsFilePath))
        {
            var json = await File.ReadAllTextAsync(_behaviorsFilePath);
            var behaviors = JsonSerializer.Deserialize<List<UserBehavior>>(json, _jsonOptions);
            if (behaviors != null)
            {
                _behaviors.Clear();
                _behaviors.AddRange(behaviors);
            }
        }

        if (File.Exists(_preferencesFilePath))
        {
            var json = await File.ReadAllTextAsync(_preferencesFilePath);
            var preferences = JsonSerializer.Deserialize<Dictionary<string, UserPreference>>(json, _jsonOptions);
            if (preferences != null)
            {
                _preferences.Clear();
                foreach (var kvp in preferences)
                {
                    _preferences[kvp.Key] = kvp.Value;
                }
            }
        }
    }

    private async Task SaveBehaviorsAsync()
    {
        var json = JsonSerializer.Serialize(_behaviors, _jsonOptions);
        await File.WriteAllTextAsync(_behaviorsFilePath, json);
    }

    private async Task SavePreferencesAsync()
    {
        var json = JsonSerializer.Serialize(_preferences, _jsonOptions);
        await File.WriteAllTextAsync(_preferencesFilePath, json);
    }

    public async Task AddAsync(UserBehavior behavior)
    {
        _behaviors.Add(behavior);
        await SaveBehaviorsAsync();
    }

    public async Task AddRangeAsync(List<UserBehavior> behaviors)
    {
        _behaviors.AddRange(behaviors);
        await SaveBehaviorsAsync();
    }

    public Task<List<UserBehavior>> GetByUserIdAsync(string userId)
    {
        var result = _behaviors
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.Timestamp)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<List<UserBehavior>> GetByModIdAsync(int modId)
    {
        var result = _behaviors
            .Where(b => b.ModId == modId)
            .OrderByDescending(b => b.Timestamp)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<List<UserBehavior>> GetAllAsync()
    {
        return Task.FromResult(_behaviors.ToList());
    }

    public Task<int> GetCountAsync()
    {
        return Task.FromResult(_behaviors.Count);
    }

    public Task<int> GetCountByUserAsync(string userId)
    {
        var count = _behaviors.Count(b => b.UserId == userId);
        return Task.FromResult(count);
    }

    public Task SaveChangesAsync()
    {
        return Task.WhenAll(SaveBehaviorsAsync(), SavePreferencesAsync());
    }

    public Task<UserPreference> GetOrCreateUserPreferenceAsync(string userId)
    {
        if (!_preferences.TryGetValue(userId, out var preference))
        {
            preference = new UserPreference
            {
                UserId = userId,
                PreferredTags = [],
                ExcludedTags = [],
                CreatedAt = DateTime.UtcNow,
                LastUpdatedAt = DateTime.UtcNow
            };
            _preferences[userId] = preference;
        }
        return Task.FromResult(preference);
    }

    public async Task UpdateUserPreferenceAsync(UserPreference preference)
    {
        preference.LastUpdatedAt = DateTime.UtcNow;
        _preferences[preference.UserId] = preference;
        await SavePreferencesAsync();
    }
}
