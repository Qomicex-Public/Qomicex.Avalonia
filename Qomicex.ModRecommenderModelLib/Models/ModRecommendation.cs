namespace Qomicex.ModRecommenderModelLib.Models;

/// <summary>
/// 推荐结果模型
/// </summary>
public class ModRecommendation
{
    /// <summary>
    /// Mod信息
    /// </summary>
    public ModInfo Mod { get; set; } = new();

    /// <summary>
    /// 推荐得分
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// 推荐原因/解释
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 推荐算法类型
    /// </summary>
    public RecommendationType RecommendationType { get; set; }

    /// <summary>
    /// 相关匹配的标签
    /// </summary>
    public List<string> MatchedTags { get; set; } = [];
}

/// <summary>
/// 推荐类型
/// </summary>
public enum RecommendationType
{
    /// <summary>
    /// 基于内容的冷启动推荐
    /// </summary>
    ContentBased,

    /// <summary>
    /// 协同过滤推荐
    /// </summary>
    CollaborativeFiltering,

    /// <summary>
    /// 混合推荐
    /// </summary>
    Hybrid,

    /// <summary>
    /// 热门推荐
    /// </summary>
    Popular,

    /// <summary>
    /// 相似Mod推荐
    /// </summary>
    SimilarItems
}

/// <summary>
/// 推荐请求参数
/// </summary>
public class RecommendationRequest
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// 请求推荐数量
    /// </summary>
    public int Count { get; set; } = 10;

    /// <summary>
    /// 排除的Mod ID列表
    /// </summary>
    public List<int> ExcludeModIds { get; set; } = [];

    /// <summary>
    /// 用户偏好标签（冷启动使用）
    /// </summary>
    public List<string> PreferredTags { get; set; } = [];

    /// <summary>
    /// 最低评分阈值
    /// </summary>
    public double MinScore { get; set; } = 0.0;
}

/// <summary>
/// 推荐结果集合
/// </summary>
public class RecommendationResult
{
    /// <summary>
    /// 推荐列表
    /// </summary>
    public List<ModRecommendation> Recommendations { get; set; } = [];

    /// <summary>
    /// 使用的推荐算法
    /// </summary>
    public string AlgorithmUsed { get; set; } = string.Empty;

    /// <summary>
    /// 生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 是否使用冷启动推荐
    /// </summary>
    public bool IsColdStart { get; set; }
}
