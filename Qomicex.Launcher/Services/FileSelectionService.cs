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
    /// </summary>
    public class FileSelectionService : IFileSelectionService
    {
        private readonly TopLevel _topLevel;

        public FileSelectionService(TopLevel topLevel)
        {
            _topLevel = topLevel ?? throw new ArgumentNullException(nameof(topLevel));
        }

        /// <summary>
        /// 打开文件选择对话框
        /// </summary>
        public async Task<IReadOnlyList<string>> SelectFilesAsync(string title, IReadOnlyList<string>? fileFilter = null)
        {
            try
            {
                var storageProvider = _topLevel.StorageProvider;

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
    }
}
