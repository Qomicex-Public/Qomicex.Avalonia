using CurseForge = Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;
using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    public class ResourceService
    {
        private const string CF_API_KEY = ApiKeysConfig.CF_API_KEY;

        public async Task<List<ResourceItem>> GetResourcesAsync(
            ResourceType type, ResourceSourceType source,
            int categoryId = 0, ResourceSortType sort = ResourceSortType.Downloads,
            int page = 1, int pageSize = 20)
        {
            if (source == ResourceSourceType.CurseForge)
                return await GetCurseForgeResourcesAsync(type, categoryId, sort, page, pageSize);
            return new List<ResourceItem>();
        }

        private async Task<List<ResourceItem>> GetCurseForgeResourcesAsync(
            ResourceType type, int categoryId, ResourceSortType sort, int page, int pageSize)
        {
            try
            {
                int? sortField = MapSort(sort);
                int?[]? categories = categoryId > 0 ? new int?[] { categoryId } : Array.Empty<int?>();
                string?[] gameVersions = Array.Empty<string?>();
                string[] emptyModLoaders = Array.Empty<string>();

                List<CurseForge.CurseForgeBase.CurseForgeSearchResult> results;

                switch (type)
                {
                    case ResourceType.Mod:
                        results = await new CurseForge.Mods(CF_API_KEY)
                            .SearchAsync("", gameVersions, categories, emptyModLoaders, sortField, page, pageSize);
                        break;
                    case ResourceType.Modpack:
                        results = await new CurseForge.Modpacks(CF_API_KEY)
                            .SearchAsync("", gameVersions, categories, emptyModLoaders, sortField, page, pageSize);
                        break;
                    case ResourceType.Shader:
                        results = await new CurseForge.Shaders(CF_API_KEY)
                            .SearchAsync("", gameVersions, categories, sortField, page, pageSize);
                        break;
                    case ResourceType.Material:
                        results = await new CurseForge.ResourcePacks(CF_API_KEY)
                            .SearchAsync("", gameVersions, categories, sortField, page, pageSize);
                        break;
                    case ResourceType.Map:
                        results = await new CurseForge.Worlds(CF_API_KEY)
                            .SearchAsync("", gameVersions, categories, sortField, page, pageSize);
                        break;
                    default:
                        return new List<ResourceItem>();
                }

                return MapToItems(results, type, ResourceSourceType.CurseForge);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ResourceService] GetResources failed for {type}: {ex.Message}");
                return new List<ResourceItem>();
            }
        }

        public async Task<List<ResourceItem>> SearchResourcesAsync(
            string keyword, ResourceType? type = null,
            ResourceSourceType source = ResourceSourceType.CurseForge,
            int page = 1, int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return new List<ResourceItem>();
            if (source != ResourceSourceType.CurseForge) return new List<ResourceItem>();

            var allResults = new List<ResourceItem>();
            var types = type.HasValue ? new[] { type.Value } : Enum.GetValues<ResourceType>();
            var gameVersions = Array.Empty<string?>();
            var emptyCategories = Array.Empty<int?>();
            var emptyModLoaders = Array.Empty<string>();
            int? sortField = (int?)CurseForge.CurseForgeBase.SortField.TotalDownloads;

            foreach (var t in types)
            {
                try
                {
                    List<CurseForge.CurseForgeBase.CurseForgeSearchResult> results = t switch
                    {
                        ResourceType.Mod => await new CurseForge.Mods(CF_API_KEY)
                            .SearchAsync(keyword, gameVersions, emptyCategories, emptyModLoaders, sortField, page, pageSize),
                        ResourceType.Modpack => await new CurseForge.Modpacks(CF_API_KEY)
                            .SearchAsync(keyword, gameVersions, emptyCategories, emptyModLoaders, sortField, page, pageSize),
                        ResourceType.Shader => await new CurseForge.Shaders(CF_API_KEY)
                            .SearchAsync(keyword, gameVersions, emptyCategories, sortField, page, pageSize),
                        ResourceType.Material => await new CurseForge.ResourcePacks(CF_API_KEY)
                            .SearchAsync(keyword, gameVersions, emptyCategories, sortField, page, pageSize),
                        ResourceType.Map => await new CurseForge.Worlds(CF_API_KEY)
                            .SearchAsync(keyword, gameVersions, emptyCategories, sortField, page, pageSize),
                        _ => new List<CurseForge.CurseForgeBase.CurseForgeSearchResult>()
                    };
                    allResults.AddRange(MapToItems(results, t, ResourceSourceType.CurseForge));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ResourceService] Search failed for {t}: {ex.Message}");
                }
            }
            return allResults;
        }

        private static int MapSort(ResourceSortType sort) => sort switch
        {
            ResourceSortType.Downloads => 6,
            ResourceSortType.LastUpdated => 3,
            ResourceSortType.Name => 4,
            ResourceSortType.Newest => 11,
            _ => 6
        };

        private static List<ResourceItem> MapToItems(
            List<CurseForge.CurseForgeBase.CurseForgeSearchResult> results,
            ResourceType type, ResourceSourceType source)
        {
            return results.Select(item => new ResourceItem
            {
                Id = item.Id,
                Name = item.Name ?? "",
                Description = WebUtility.HtmlDecode(item.Summary ?? ""),
                Author = item.Authors?.FirstOrDefault()?.Name ?? "",
                IconUrl = item.IconUrl ?? "",
                ScreenshotUrl = item.Screenshots?.FirstOrDefault()?.Url ?? "",
                ResourceType = type,
                Source = source,
                CategoryId = item.Categories?.FirstOrDefault()?.Id ?? 0,
                DownloadCount = long.TryParse(item.DownloadCount, out var d) ? d : 0,
                Version = item.GameVersion?.Split(',')[0]?.Trim() ?? "",
                GameVersion = item.GameVersion?.Split(',')[0]?.Trim() ?? "",
            }).ToList();
        }
    }
}
