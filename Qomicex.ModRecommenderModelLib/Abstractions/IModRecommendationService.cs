using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Abstractions;

/// <summary>
/// Mod推荐服务接口
/// </summary>
public interface IModRecommendationService
{
    /// <summary>
    /// 冷启动推荐 - 基于初始偏好标签
    /// </summary>
    Task<RecommendationResult> GetColdStartRecommendationsAsync(
        List<string> preferredTags,
        int count = 10);

    /// <summary>
    /// 个性化推荐 - 需要用户ID
    /// </summary>
    Task<RecommendationResult> GetPersonalizedRecommendationsAsync(
        string userId,
        int count = 10);

    /// <summary>
    /// 记录用户行为
    /// </summary>
    Task RecordUserBehaviorAsync(UserBehavior behavior);

    /// <summary>
    /// 批量记录用户行为
    /// </summary>
    Task RecordUserBehaviorsAsync(List<UserBehavior> behaviors);

    /// <summary>
    /// 获取相似Mod
    /// </summary>
    Task<List<ModRecommendation>> GetSimilarModsAsync(
        int modId,
        int count = 5);

    /// <summary>
    /// 更新用户偏好
    /// </summary>
    Task UpdateUserPreferencesAsync(
        string userId,
        List<string> preferredTags,
        List<string>? excludedTags = null);

    /// <summary>
    /// 获取用户历史行为
    /// </summary>
    Task<List<UserBehavior>> GetUserBehaviorHistoryAsync(string userId);

    /// <summary>
    /// 触发模型重新训练
    /// </summary>
    Task RetrainModelAsync();

    /// <summary>
    /// 获取推荐系统统计信息
    /// </summary>
    Task<RecommendationStats> GetStatsAsync();

    /// <summary>
    /// 初始化服务（传统方式，传入文件路径）
    /// </summary>
    Task InitializeAsync(string modDataFilePath);
}

/// <summary>
/// 推荐系统统计信息
/// </summary>
public class RecommendationStats
{
    /// <summary>
    /// 总Mod数量
    /// </summary>
    public int TotalMods { get; set; }

    /// <summary>
    /// 总用户数
    /// </summary>
    public int TotalUsers { get; set; }

    /// <summary>
    /// 总行为记录数
    /// </summary>
    public int TotalBehaviors { get; set; }

    /// <summary>
    /// 总标签数
    /// </summary>
    public int TotalTags { get; set; }

    /// <summary>
    /// 模型是否已训练
    /// </summary>
    public bool IsModelTrained { get; set; }

    /// <summary>
    /// 最后训练时间
    /// </summary>
    public DateTime? LastTrainedAt { get; set; }
}
