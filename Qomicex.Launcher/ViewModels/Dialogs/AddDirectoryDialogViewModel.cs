using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Services;
using System.IO;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 添加目录对话框 ViewModel
    /// </summary>
    public partial class AddDirectoryDialogViewModel : ObservableObject
    {
        private readonly IFileSelectionService _fileSelectionService;

        [ObservableProperty]
        private string _directoryName = string.Empty;

        [ObservableProperty]
        private string _directoryPath = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canConfirm = false;

        [ObservableProperty]
        private bool _isEditMode = false;

        public AddDirectoryDialogViewModel(IFileSelectionService fileSelectionService)
        {
            _fileSelectionService = fileSelectionService;
        }

        partial void OnDirectoryNameChanged(string value)
        {
            Validate();
        }

        partial void OnDirectoryPathChanged(string value)
        {
            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(DirectoryName))
            {
                ErrorMessage = "请输入目录名称";
                CanConfirm = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(DirectoryPath))
            {
                ErrorMessage = "请选择目录路径";
                CanConfirm = false;
                return;
            }

            if (!Directory.Exists(DirectoryPath))
            {
                ErrorMessage = "目录不存在";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        /// <summary>
        /// 浏览目录命令
        /// </summary>
        [RelayCommand]
        private async Task BrowseDirectoryAsync()
        {
            var path = await _fileSelectionService.PickFolderAsync("选择 Minecraft 游戏目录");
            
            if (!string.IsNullOrEmpty(path))
            {
                DirectoryPath = path;
                
                // 如果名称为空，自动从路径提取
                if (string.IsNullOrWhiteSpace(DirectoryName))
                {
                    DirectoryName = Path.GetFileName(path) ?? "新目录";
                }
            }
        }
    }
}
