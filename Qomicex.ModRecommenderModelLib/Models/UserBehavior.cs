namespace Qomicex.ModRecommenderModelLib.Models;

/// <summary>
/// 用户行为类型
/// </summary>
public enum BehaviorType
{
    /// <summary>
    /// 查看详情
    /// </summary>
    View,

    /// <summary>
    /// 下载
    /// </summary>
    Download,

    /// <summary>
    /// 收藏
    /// </summary>
    Favorite,

    /// <summary>
    /// 评分
    /// </summary>
    Rate,

    /// <summary>
    /// 忽略/不感兴趣
    /// </summary>
    Ignore
}

/// <summary>
/// 用户行为数据模型
/// </summary>
public class UserBehavior
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Mod ID
    /// </summary>
    public int ModId { get; set; }

    /// <summary>
    /// 行为类型
    /// </summary>
    public BehaviorType BehaviorType { get; set; }

    /// <summary>
    /// 评分值 (0-5分，仅当BehaviorType为Rate时有效)
    /// </summary>
    public float Rating { get; set; }

    /// <summary>
    /// 行为发生时间
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 获取行为权重值
    /// </summary>
    public float GetBehaviorWeight()
    {
        return BehaviorType switch
        {
            BehaviorType.View => 1.0f,
            BehaviorType.Download => 3.0f,
            BehaviorType.Favorite => 4.0f,
            BehaviorType.Rate => Rating,
            BehaviorType.Ignore => -1.0f,
            _ => 1.0f
        };
    }
}

/// <summary>
/// 用户偏好设置
/// </summary>
public class UserPreference
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 用户选择的偏好标签（冷启动用）
    /// </summary>
    public List<string> PreferredTags { get; set; } = [];

    /// <summary>
    /// 显式排除的标签
    /// </summary>
    public List<string> ExcludedTags { get; set; } = [];

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}
