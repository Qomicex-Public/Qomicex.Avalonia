using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Abstractions;

/// <summary>
/// 推荐引擎接口
/// </summary>
public interface IRecommendationEngine
{
    /// <summary>
    /// 引擎名称
    /// </summary>
    string EngineName { get; }

    /// <summary>
    /// 是否需要用户数据
    /// </summary>
    bool RequiresUserData { get; }

    /// <summary>
    /// 初始化引擎
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// 获取推荐
    /// </summary>
    Task<List<ModRecommendation>> GetRecommendationsAsync(
        string? userId,
        int count = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取基于偏好标签的推荐（冷启动用）
    /// </summary>
    Task<List<ModRecommendation>> GetRecommendationsByTagsAsync(
        List<string> preferredTags,
        int count = 10,
        CancellationToken cancellationToken = default);
}
