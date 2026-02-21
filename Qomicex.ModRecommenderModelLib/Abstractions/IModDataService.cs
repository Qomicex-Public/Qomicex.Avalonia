using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Abstractions;

/// <summary>
/// Mod数据服务接口
/// </summary>
public interface IModDataService
{
    /// <summary>
    /// 获取所有Mod
    /// </summary>
    Task<List<ModInfo>> GetAllModsAsync();

    /// <summary>
    /// 根据ID获取Mod
    /// </summary>
    Task<ModInfo?> GetModByIdAsync(int modId);

    /// <summary>
    /// 根据标签搜索Mod
    /// </summary>
    Task<List<ModInfo>> GetModsByTagsAsync(List<string> tags);

    /// <summary>
    /// 获取所有可用标签
    /// </summary>
    Task<List<string>> GetAllTagsAsync();

    /// <summary>
    /// 加载Mod数据（传统方式，直接传入文件路径）
    /// </summary>
    Task LoadModDataAsync(string filePath);
}
