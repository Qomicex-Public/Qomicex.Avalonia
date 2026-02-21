using Avalonia.Media.Imaging;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Launcher.Models;
using SkiaSharp;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services;

public enum AvatarStyle
{
    Square,
    Round
}

public interface IAvatarService
{
    Task<Bitmap?> GetAvatarAsync(string uuid, AccountType accountType, string? authServerUrl = null, AvatarStyle style = AvatarStyle.Round);
    Task<Bitmap?> GetAvatarFromUrlAsync(string url, AvatarStyle style = AvatarStyle.Round);
    Task<Bitmap?> GetAvatarFromSkinAsync(string skinPath, AvatarStyle style = AvatarStyle.Round);
    void ClearCache();
}

public class AvatarService : IAvatarService
{
    private readonly HttpClient _httpClient;
    private readonly ConcurrentDictionary<string, Bitmap> _avatarCache = new();
    private readonly string _skinCacheDir;

    public AvatarService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
        _skinCacheDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "skins");
        Directory.CreateDirectory(_skinCacheDir);
    }

    public async Task<Bitmap?> GetAvatarAsync(string uuid, AccountType accountType, string? authServerUrl = null, AvatarStyle style = AvatarStyle.Round)
    {
        try
        {
            string? skinUrl = null;

            switch (accountType)
            {
                case AccountType.Microsoft:
                case AccountType.Offline:
                    skinUrl = $"https://sessionserver.mojang.com/session/minecraft/profile/{uuid}";
                    break;

                case AccountType.External:
                    if (!string.IsNullOrEmpty(authServerUrl))
                    {
                        skinUrl = await GetExternalSkinAsync(uuid, authServerUrl);
                    }
                    break;
            }

            if (string.IsNullOrEmpty(skinUrl))
            {
                return await GetDefaultAvatarAsync(style);
            }

            return await GetAvatarFromSkinUrlAsync(skinUrl, style);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"获取头像失败: {ex.Message}");
            return await GetDefaultAvatarAsync(style);
        }
    }

    private async Task<string?> GetExternalSkinAsync(string uuid, string authServerUrl)
    {
        try
        {
            var profileUrl = NormalizeAuthServerUrl(authServerUrl);
            if (string.IsNullOrEmpty(profileUrl)) return null;

            var url = $"{profileUrl}/sessionserver/session/minecraft/profile/{uuid}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var data = Newtonsoft.Json.Linq.JObject.Parse(json);

            var properties = data["properties"] as Newtonsoft.Json.Linq.JArray;
            if (properties == null) return null;

            foreach (var prop in properties)
            {
                if (prop["name"]?.ToString() == "textures")
                {
                    var value = prop["value"]?.ToString();
                    if (string.IsNullOrEmpty(value)) continue;

                    var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));
                    var textureData = Newtonsoft.Json.Linq.JObject.Parse(decoded);

                    if (textureData["textures"]?["SKIN"]?["url"]?.ToString() is string skinUrl)
                    {
                        return skinUrl;
                    }
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"获取外置皮肤失败: {ex.Message}");
            return null;
        }
    }

    public async Task<Bitmap?> GetAvatarFromUrlAsync(string url, AvatarStyle style = AvatarStyle.Round)
    {
        try
        {
            if (_avatarCache.TryGetValue(url, out var cached))
            {
                return cached;
            }

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return await GetDefaultAvatarAsync(style);
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            return await ProcessSkinStreamAsync(stream, style, url);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"从URL获取头像失败: {ex.Message}");
            return await GetDefaultAvatarAsync(style);
        }
    }

    private async Task<Bitmap?> GetAvatarFromSkinUrlAsync(string skinUrl, AvatarStyle style)
    {
        try
        {
            var cacheKey = $"{skinUrl}_{style}";
            if (_avatarCache.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            string? finalSkinUrl = skinUrl;
            if (skinUrl.Contains("sessionserver.mojang.com"))
            {
                finalSkinUrl = await GetSkinUrlFromMojangProfileAsync(skinUrl);
            }

            if (string.IsNullOrEmpty(finalSkinUrl))
            {
                return await GetDefaultAvatarAsync(style);
            }

            var response = await _httpClient.GetAsync(finalSkinUrl);
            if (!response.IsSuccessStatusCode)
            {
                return await GetDefaultAvatarAsync(style);
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            return await ProcessSkinStreamAsync(stream, style, cacheKey);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"从皮肤URL获取头像失败: {ex.Message}");
            return await GetDefaultAvatarAsync(style);
        }
    }

    private async Task<string?> GetSkinUrlFromMojangProfileAsync(string profileUrl)
    {
        try
        {
            var response = await _httpClient.GetAsync(profileUrl);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var data = Newtonsoft.Json.Linq.JObject.Parse(json);

            var properties = data["properties"] as Newtonsoft.Json.Linq.JArray;
            if (properties == null) return null;

            foreach (var prop in properties)
            {
                if (prop["name"]?.ToString() == "textures")
                {
                    var value = prop["value"]?.ToString();
                    if (string.IsNullOrEmpty(value)) continue;

                    var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));
                    var textureData = Newtonsoft.Json.Linq.JObject.Parse(decoded);

                    if (textureData["textures"]?["SKIN"]?["url"]?.ToString() is string skinUrl)
                    {
                        return skinUrl;
                    }
                }
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<Bitmap?> GetAvatarFromSkinAsync(string skinPath, AvatarStyle style = AvatarStyle.Round)
    {
        try
        {
            if (!File.Exists(skinPath))
            {
                return await GetDefaultAvatarAsync(style);
            }

            if (_avatarCache.TryGetValue(skinPath, out var cached))
            {
                return cached;
            }

            return await Task.Run(() =>
            {
                using var helper = new SkinHelper(skinPath);
                using var avatar = helper.GetHeadAvatar(128, includeHat: true);
                var bitmap = ConvertToAvaloniaBitmap(avatar);
                _avatarCache[skinPath] = bitmap;
                return bitmap;
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"从皮肤文件获取头像失败: {ex.Message}");
            return await GetDefaultAvatarAsync(style);
        }
    }

    private async Task<Bitmap?> ProcessSkinStreamAsync(Stream stream, AvatarStyle style, string cacheKey)
    {
        return await Task.Run(() =>
        {
            try
            {
                var tempPath = Path.Combine(_skinCacheDir, $"{Guid.NewGuid()}.png");
                using (var fileStream = File.Create(tempPath))
                {
                    stream.Position = 0;
                    stream.CopyTo(fileStream);
                }

                Bitmap? result;
                using (var helper = new SkinHelper(tempPath))
                {
                    using var avatar = helper.GetHeadAvatar(128, includeHat: true);
                    result = ConvertToAvaloniaBitmap(avatar);
                    _avatarCache[cacheKey] = result;
                }

                try { File.Delete(tempPath); } catch { }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"处理皮肤流失败: {ex.Message}");
                return null;
            }
        });
    }

    private async Task<Bitmap?> GetDefaultAvatarAsync(AvatarStyle style)
    {
        return await Task.Run(() =>
        {
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "default_avatar.png");
            if (File.Exists(defaultPath))
            {
                try
                {
                    using var bitmap = new Bitmap(defaultPath);
                    return bitmap;
                }
                catch
                {
                    return null;
                }
            }
            return null;
        });
    }

    private Bitmap ConvertToAvaloniaBitmap(SKBitmap skBitmap)
    {
        using var image = SKImage.FromBitmap(skBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = new MemoryStream(data.ToArray());
        return new Bitmap(stream);
    }

    private string? NormalizeAuthServerUrl(string url)
    {
        try
        {
            if (string.IsNullOrEmpty(url)) return null;

            var uri = new Uri(url);
            var baseUrl = $"{uri.Scheme}://{uri.Host}";
            if (!uri.IsDefaultPort)
            {
                baseUrl += $":{uri.Port}";
            }
            return baseUrl;
        }
        catch
        {
            return null;
        }
    }

    public void ClearCache()
    {
        _avatarCache.Clear();
    }
}
