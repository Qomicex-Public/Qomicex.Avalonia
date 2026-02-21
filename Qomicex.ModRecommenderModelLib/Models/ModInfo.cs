using System.Text.Json.Serialization;

namespace Qomicex.ModRecommenderModelLib.Models;

/// <summary>
/// Mod信息模型
/// </summary>
public class ModInfo
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("cn_name")]
    public string CnName { get; set; } = string.Empty;

    [JsonPropertyName("en_name")]
    public string EnName { get; set; } = string.Empty;

    [JsonPropertyName("modid")]
    public string ModId { get; set; } = string.Empty;

    [JsonPropertyName("curseforge_id")]
    public string CurseForgeId { get; set; } = string.Empty;

    [JsonPropertyName("modrinth_id")]
    public string ModrinthId { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    /// <summary>
    /// 获取显示名称（优先中文名）
    /// </summary>
    public string DisplayName => !string.IsNullOrEmpty(CnName) ? CnName : EnName;

    /// <summary>
    /// 获取所有标签文本
    /// </summary>
    public string TagsText => string.Join(", ", Tags);
}

/// <summary>
/// Mod列表根对象
/// </summary>
public class ModListRoot
{
    [JsonPropertyName("metadata")]
    public ModListMetadata Metadata { get; set; } = new();

    [JsonPropertyName("mods")]
    public List<ModInfo> Mods { get; set; } = [];
}

/// <summary>
/// Mod列表元数据
/// </summary>
public class ModListMetadata
{
    [JsonPropertyName("generated_at")]
    public DateTime GeneratedAt { get; set; }

    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }

    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    [JsonPropertyName("url_template")]
    public string UrlTemplate { get; set; } = string.Empty;
}
