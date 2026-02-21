using System.Text.Json;
using Qomicex.ModRecommenderModelLib.Abstractions;
using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Data;

/// <summary>
/// 从JSON文件加载Mod数据的提供者实现
/// </summary>
public class FileModDataProvider : IModDataProvider
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public FileModDataProvider(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<ModInfo>> LoadModsAsync(CancellationToken cancellationToken = default)
    {
        var root = await LoadModListAsync(cancellationToken);
        return root.Mods;
    }

    public async Task<ModListRoot> LoadModListAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException($"ModList文件未找到: {_filePath}");
        }

        var json = await File.ReadAllTextAsync(_filePath, cancellationToken);
        var root = JsonSerializer.Deserialize<ModListRoot>(json, _jsonOptions);

        if (root == null || root.Mods == null)
        {
            throw new InvalidDataException("ModList文件格式无效");
        }

        return root;
    }
}
