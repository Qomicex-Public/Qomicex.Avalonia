using Qomicex.ModRecommenderModelLib.Abstractions;
using Qomicex.ModRecommenderModelLib.Models;

namespace Qomicex.ModRecommenderModelLib.RecommendationEngines;

/// <summary>
/// 混合推荐引擎（内容推荐 + 协同过滤）
/// </summary>
public class HybridRecommendationEngine : IRecommendationEngine
{
    private readonly ColdStartRecommendationEngine _coldStartEngine;
    private readonly CollaborativeFilteringEngine _collaborativeEngine;

    // 可配置的权重
    public double ContentWeight { get; set; } = 0.4;
    public double CollaborativeWeight { get; set; } = 0.6;

    public string EngineName => "Hybrid-Content+Collaborative";
    public bool RequiresUserData => true;

    public HybridRecommendationEngine(
        ColdStartRecommendationEngine coldStartEngine,
        CollaborativeFilteringEngine collaborativeEngine)
    {
        _coldStartEngine = coldStartEngine;
        _collaborativeEngine = collaborativeEngine;
    }

    public async Task InitializeAsync()
    {
        await _coldStartEngine.InitializeAsync();
        await _collaborativeEngine.InitializeAsync();
    }

    public async Task<List<ModRecommendation>> GetRecommendationsAsync(
        string? userId,
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        // 获取两种算法的推荐结果
        var contentRecommendations = await _coldStartEngine.GetRecommendationsAsync(userId, count * 2, cancellationToken);
        var collaborativeRecommendations = await _collaborativeEngine.GetRecommendationsAsync(userId, count * 2, cancellationToken);

        // 合并推荐结果
        var mergedScores = new Dictionary<int, (ModInfo Mod, double Score, string Reason, List<string> MatchedTags)>();

        // 添加内容推荐分数
        foreach (var rec in contentRecommendations)
        {
            var weightedScore = rec.Score * ContentWeight;
            mergedScores[rec.Mod.Id] = (rec.Mod, weightedScore, rec.Reason, rec.MatchedTags);
        }

        // 添加协同过滤推荐分数
        foreach (var rec in collaborativeRecommendations)
        {
            var weightedScore = rec.Score * CollaborativeWeight;
            if (mergedScores.TryGetValue(rec.Mod.Id, out var existing))
            {
                // 如果已经存在，累加分数
                var combinedScore = existing.Score + weightedScore;
                var combinedReason = $"内容匹配 + 协同过滤（综合得分: {combinedScore:F2}）";
                var combinedTags = existing.MatchedTags.Union(rec.MatchedTags).ToList();
                mergedScores[rec.Mod.Id] = (existing.Mod, combinedScore, combinedReason, combinedTags);
            }
            else
            {
                mergedScores[rec.Mod.Id] = (rec.Mod, weightedScore, rec.Reason, rec.MatchedTags);
            }
        }

        // 排序并返回结果
        return mergedScores.Values
            .OrderByDescending(v => v.Score)
            .Take(count)
            .Select(v => new ModRecommendation
            {
                Mod = v.Mod,
                Score = v.Score,
                Reason = v.Reason,
                RecommendationType = RecommendationType.Hybrid,
                MatchedTags = v.MatchedTags
            })
            .ToList();
    }

    public async Task<List<ModRecommendation>> GetRecommendationsByTagsAsync(
        List<string> preferredTags,
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        // 混合引擎在冷启动场景下使用冷启动引擎
        return await _coldStartEngine.GetRecommendationsByTagsAsync(preferredTags, count, cancellationToken);
    }
}
