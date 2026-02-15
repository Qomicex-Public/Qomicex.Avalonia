using Qomicex.Launcher.Models.Config;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 配置服务接口
    /// 提供统一的配置持久化接口，支持 Protobuf 序列化
    /// </summary>
    public interface IConfigurationService
    {
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="config">配置对象</param>
        /// <param name="key">配置键名</param>
        /// <param name="encrypt">是否加密</param>
        /// <param name="compress">是否压缩</param>
        /// <param name="password">加密密码（如需加密）</param>
        void Save<T>(T config, string key, bool encrypt = false, bool compress = false, string? password = null) where T : class;

        /// <summary>
        /// 异步保存配置
        /// </summary>
        Task SaveAsync<T>(T config, string key, bool encrypt = false, bool compress = false, string? password = null) where T : class;

        /// <summary>
        /// 加载配置
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="key">配置键名</param>
        /// <param name="password">解密密码（如已加密）</param>
        /// <returns>配置对象，不存在时返回 null</returns>
        T? Load<T>(string key, string? password = null) where T : class;

        /// <summary>
        /// 异步加载配置
        /// </summary>
        Task<T?> LoadAsync<T>(string key, string? password = null) where T : class;

        /// <summary>
        /// 删除配置
        /// </summary>
        void Delete(string key);

        /// <summary>
        /// 异步删除配置
        /// </summary>
        Task DeleteAsync(string key);

        /// <summary>
        /// 检查配置是否存在
        /// </summary>
        bool Exists(string key);

        /// <summary>
        /// 获取配置文件的完整路径
        /// </summary>
        string GetConfigPath(string key);
    }
}
