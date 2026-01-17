using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.IO;
using System.Reflection;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// Avalonia 图片加载辅助工具类
    /// Bitmap 实现了 IDisposable 接口，若后续需要频繁切换图片，建议在替换 Icon 前释放旧的 Bitmap 实例，避免内存泄漏
    /// // 示例：切换图片时释放旧资源
    ///if (someVersionEntry.Icon is IDisposable oldBitmap)
    ///{
    ///    oldBitmap.Dispose();
    ///}
    ///someVersionEntry.Icon = ImageHelper.LoadEmbeddedImageToBitmap(assemblyName, newImagePath);
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// 加载内嵌资源图片并转换为 IBitmap
        /// </summary>
        /// <param name="assetUriString">avares:// 格式的资源 URI 字符串</param>
        /// <returns>Bitmap 实例（加载失败返回 null）</returns>
        public static Bitmap? LoadEmbeddedImageToBitmap(string assetUriString)
        {
            if (string.IsNullOrWhiteSpace(assetUriString))
            {
                Console.WriteLine("图片资源 URI 不能为空或空白");
                return null;
            }

            try
            {
                var assetUri = new Uri(assetUriString);
                using var stream = AssetLoader.Open(assetUri);

                if (stream == null || stream.Length == 0)
                {
                    Console.WriteLine("无法读取图片资源，流为空或无效");
                    return null;
                }

                // 4. 转换为 Bitmap（IBitmap 实现类）并返回
                return new Bitmap(stream);
            }
            catch (UriFormatException ex)
            {
                Console.WriteLine($"图片 URI 格式错误：{ex.Message}");
                return null;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"图片资源不存在：{ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载内嵌图片失败：{ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 重载：根据程序集名称和资源相对路径，自动构建 avares:// URI 并加载图片
        /// </summary>
        /// <param name="assemblyName">程序集名称</param>
        /// <param name="relativeResourcePath">图片相对路径（如 Assets/Images/Blocks/Grass.png）</param>
        /// <returns>Bitmap 实例（加载失败返回 null）</returns>
        public static Bitmap? LoadEmbeddedImageToBitmap(string assemblyName, string relativeResourcePath)
        {
            // 校验参数
            if (string.IsNullOrWhiteSpace(assemblyName) || string.IsNullOrWhiteSpace(relativeResourcePath))
            {
                Console.WriteLine("程序集名称或图片相对路径不能为空");
                return null;
            }

            // 自动构建 avares:// 格式 URI（去除相对路径开头的 /，避免格式错误）
            var cleanRelativePath = relativeResourcePath.TrimStart('/');
            var assetUriString = $"avares://{assemblyName}/{cleanRelativePath}";

            // 调用核心方法加载图片
            return LoadEmbeddedImageToBitmap(assetUriString);
        }
    }
}

