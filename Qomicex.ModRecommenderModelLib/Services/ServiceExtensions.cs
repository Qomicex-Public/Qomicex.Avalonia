using Microsoft.Extensions.DependencyInjection;
using Qomicex.ModRecommenderModelLib.Abstractions;
using Qomicex.ModRecommenderModelLib.Data;
using Qomicex.ModRecommenderModelLib.Models;
using Qomicex.ModRecommenderModelLib.RecommendationEngines;

namespace Qomicex.ModRecommenderModelLib.Services;

/// <summary>
/// 服务注册扩展方法
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// 方式1：使用自定义数据提供者
    /// </summary>
    public static IServiceCollection AddModRecommender(
        this IServiceCollection services,
        IModDataProvider dataProvider)
    {
        services.AddSingleton(dataProvider);
        services.AddSingleton<IModDataService, ModDataService>();
        RegisterCoreServices(services);
        return services;
    }

    /// <summary>
    /// 方式2：使用文件数据提供者
    /// </summary>
    public static IServiceCollection AddModRecommender(
        this IServiceCollection services,
        string modListFilePath)
    {
        services.AddSingleton<IModDataProvider>(
            new FileModDataProvider(modListFilePath));
        services.AddSingleton<IModDataService, ModDataService>();
        RegisterCoreServices(services);
        return services;
    }

    /// <summary>
    /// 方式3：直接传入Mod列表（用于测试或数据已在内存中的场景）
    /// </summary>
    public static IServiceCollection AddModRecommender(
        this IServiceCollection services,
        List<ModInfo> mods,
        ModListMetadata? metadata = null)
    {
        services.AddSingleton<IModDataService>(
            new ModDataService(mods, metadata));
        RegisterCoreServices(services);
        return services;
    }

    /// <summary>
    /// 方式4：使用数据提供者工厂（延迟初始化）
    /// </summary>
    public static IServiceCollection AddModRecommender(
        this IServiceCollection services,
        Func<IServiceProvider, IModDataProvider> dataProviderFactory)
    {
        services.AddSingleton(dataProviderFactory);
        services.AddSingleton<IModDataService, ModDataService>();
        RegisterCoreServices(services);
        return services;
    }

    /// <summary>
    /// 注册核心服务
    /// </summary>
    private static void RegisterCoreServices(IServiceCollection services)
    {
        // 数据仓库
        services.AddSingleton<IUserBehaviorRepository, UserBehaviorRepository>();

        // 推荐引擎
        services.AddSingleton<ColdStartRecommendationEngine>();
        services.AddSingleton<CollaborativeFilteringEngine>();
        services.AddSingleton<HybridRecommendationEngine>();

        // 主推荐服务
        services.AddSingleton<IModRecommendationService, ModRecommendationService>();
    }

    /// <summary>
    /// 配置用户行为数据目录
    /// </summary>
    public static IServiceCollection ConfigureUserBehaviorDataDirectory(
        this IServiceCollection services,
        string dataDirectory)
    {
        services.AddSingleton<IUserBehaviorRepository>(
            sp => new UserBehaviorRepository(dataDirectory));
        return services;
    }
}
