using Qomicex.ModRecommenderModelLib.Abstractions;
using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Services;

/// <summary>
/// Mod数据服务实现
/// </summary>
public class ModDataService : IModDataService
{
    private readonly IModDataProvider? _dataProvider;
    private List<ModInfo> _mods = [];
    private readonly Dictionary<int, ModInfo> _modDict = new();
    private readonly HashSet<string> _allTags = new();
    private ModListMetadata? _metadata;

    /// <summary>
    /// 方式1：通过构造函数传入数据提供者
    /// </summary>
    public ModDataService(IModDataProvider dataProvider)
    {
        _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
    }

    /// <summary>
    /// 方式2：直接传入Mod列表（简化场景）
    /// </summary>
    public ModDataService(List<ModInfo> mods, ModListMetadata? metadata = null)
    {
        _mods = mods ?? throw new ArgumentNullException(nameof(mods));
        _metadata = metadata;
        BuildIndex();
    }

    /// <summary>
    /// 方式3：通过数据提供者异步初始化（传统方式）
    /// </summary>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_dataProvider == null) return;

        var root = await _dataProvider.LoadModListAsync(cancellationToken);
        _mods = root.Mods;
        _metadata = root.Metadata;
        BuildIndex();
    }

    /// <summary>
    /// 构建索引
    /// </summary>
    private void BuildIndex()
    {
        _modDict.Clear();
        _allTags.Clear();

        foreach (var mod in _mods)
        {
            _modDict[mod.Id] = mod;

            foreach (var tag in mod.Tags)
            {
                _allTags.Add(tag);
            }
        }
    }

    /// <summary>
    /// 加载Mod数据（传统方式，直接传入文件路径）
    /// </summary>
    public async Task LoadModDataAsync(string filePath)
    {
        var fileProvider = new Data.FileModDataProvider(filePath);
        var root = await fileProvider.LoadModListAsync();
        _mods = root.Mods;
        _metadata = root.Metadata;
        BuildIndex();
    }

    /// <summary>
    /// 获取所有Mod
    /// </summary>
    public Task<List<ModInfo>> GetAllModsAsync()
    {
        return Task.FromResult(_mods.ToList());
    }

    /// <summary>
    /// 根据ID获取Mod
    /// </summary>
    public Task<ModInfo?> GetModByIdAsync(int modId)
    {
        _modDict.TryGetValue(modId, out var mod);
        return Task.FromResult(mod);
    }

    /// <summary>
    /// 根据标签搜索Mod
    /// </summary>
    public Task<List<ModInfo>> GetModsByTagsAsync(List<string> tags)
    {
        if (tags == null || tags.Count == 0)
        {
            return Task.FromResult<List<ModInfo>>([]);
        }

        var result = _mods.Where(mod =>
            tags.Any(tag =>
                mod.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)))
            .ToList();

        return Task.FromResult(result);
    }

    /// <summary>
    /// 获取所有可用标签
    /// </summary>
    public Task<List<string>> GetAllTagsAsync()
    {
        return Task.FromResult(_allTags.ToList());
    }

    /// <summary>
    /// 获取Mod列表元数据
    /// </summary>
    public Task<ModListMetadata?> GetMetadataAsync()
    {
        return Task.FromResult(_metadata);
    }
}
