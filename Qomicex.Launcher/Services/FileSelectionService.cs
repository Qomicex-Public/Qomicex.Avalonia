using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 文件选择服务实现
    /// 使用 Avalonia 的 TopLevel.GetTopLevel 动态获取当前顶级窗口
    /// </summary>
    public class FileSelectionService : IFileSelectionService
    {
        private TopLevel? GetTopLevel()
        {
            // 获取当前应用程序的主窗口或顶级控件
            if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow;
            }
            return null;
        }

        /// <summary>
        /// 打开文件选择对话框
        /// </summary>
        public async Task<IReadOnlyList<string>> SelectFilesAsync(string title, IReadOnlyList<string>? fileFilter = null)
        {
            try
            {
                var topLevel = GetTopLevel();
                if (topLevel == null)
                {
                    System.Diagnostics.Debug.WriteLine("No TopLevel available for file selection.");
                    return new List<string>();
                }

                var storageProvider = topLevel.StorageProvider;

                var fileTypeFilter = fileFilter == null ? null : new[]
                {
                    new FilePickerFileType("Selected Files")
                    {
                        Patterns = fileFilter.ToList()
                    }
                };

                var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = title,
                    AllowMultiple = false,
                    FileTypeFilter = fileTypeFilter ?? new[]
                    {
                        new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
                    }
                });

                return files.Select(f => f.Path.LocalPath).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"File selection failed: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 打开文件夹选择对话框
        /// </summary>
        public async Task<string?> PickFolderAsync(string title)
        {
            try
            {
                var topLevel = GetTopLevel();
                if (topLevel == null)
                {
                    System.Diagnostics.Debug.WriteLine("No TopLevel available for folder selection.");
                    return null;
                }

                var storageProvider = topLevel.StorageProvider;

                var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                {
                    Title = title,
                    AllowMultiple = false
                });

                return folders.Count > 0 ? folders[0].Path.LocalPath : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Folder selection failed: {ex.Message}");
                return null;
            }
        }
    }
}
