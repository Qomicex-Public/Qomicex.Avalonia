using System.Collections.Generic;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 文件选择服务接口
    /// </summary>
    public interface IFileSelectionService
    {
        /// <summary>
        /// 打开文件选择对话框
        /// </summary>
        /// <param name="title">对话框标题</param>
        /// <param name="fileFilter">文件扩展名过滤器，例如 ["*.exe", "*.cmd"]</param>
        /// <returns>选中的文件路径列表</returns>
        Task<IReadOnlyList<string>> SelectFilesAsync(string title, IReadOnlyList<string>? fileFilter = null);
    }
}
