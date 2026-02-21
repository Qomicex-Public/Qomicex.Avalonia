using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Abstractions;

/// <summary>
/// Mod数据提供者接口，用于从外部加载Mod数据
/// </summary>
public interface IModDataProvider
{
    /// <summary>
    /// 异步加载Mod列表
    /// </summary>
    Task<List<ModInfo>> LoadModsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步加载完整的ModList数据（包含元数据）
    /// </summary>
    Task<ModListRoot> LoadModListAsync(CancellationToken cancellationToken = default);
}
