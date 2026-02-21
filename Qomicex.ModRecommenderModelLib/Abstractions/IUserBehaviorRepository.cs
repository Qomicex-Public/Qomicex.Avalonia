using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.Abstractions;

/// <summary>
/// 用户行为数据仓库接口
/// </summary>
public interface IUserBehaviorRepository
{
    /// <summary>
    /// 添加行为记录
    /// </summary>
    Task AddAsync(UserBehavior behavior);

    /// <summary>
    /// 批量添加行为记录
    /// </summary>
    Task AddRangeAsync(List<UserBehavior> behaviors);

    /// <summary>
    /// 根据用户ID获取行为记录
    /// </summary>
    Task<List<UserBehavior>> GetByUserIdAsync(string userId);

    /// <summary>
    /// 根据Mod ID获取行为记录
    /// </summary>
    Task<List<UserBehavior>> GetByModIdAsync(int modId);

    /// <summary>
    /// 获取所有行为记录
    /// </summary>
    Task<List<UserBehavior>> GetAllAsync();

    /// <summary>
    /// 获取行为记录总数
    /// </summary>
    Task<int> GetCountAsync();

    /// <summary>
    /// 获取特定用户的行为记录数
    /// </summary>
    Task<int> GetCountByUserAsync(string userId);

    /// <summary>
    /// 保存更改
    /// </summary>
    Task SaveChangesAsync();

    /// <summary>
    /// 获取或创建用户偏好设置
    /// </summary>
    Task<UserPreference> GetOrCreateUserPreferenceAsync(string userId);

    /// <summary>
    /// 更新用户偏好设置
    /// </summary>
    Task UpdateUserPreferenceAsync(UserPreference preference);
}
