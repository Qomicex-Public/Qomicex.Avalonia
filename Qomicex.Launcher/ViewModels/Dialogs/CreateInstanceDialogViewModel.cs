using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 创建新实例对话框 ViewModel
    /// </summary>
    public partial class CreateInstanceDialogViewModel : DialogBaseViewModel
    {
        [ObservableProperty]
        private string _instanceName = string.Empty;

        [ObservableProperty]
        private string _minecraftVersion = string.Empty;

        [ObservableProperty]
        private string _loaderType = "Vanilla";

        [ObservableProperty]
        private string _loaderVersion = string.Empty;

        [ObservableProperty]
        private string _gameDirectory = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canConfirm = false;

        [ObservableProperty]
        private ObservableCollection<string> _availableVersions = new();

        [ObservableProperty]
        private ObservableCollection<string> _loaderTypes = new() { "Vanilla", "Forge", "Fabric", "NeoForge", "Quilt" };

        partial void OnInstanceNameChanged(string value)
        {
            Validate();
        }

        partial void OnMinecraftVersionChanged(string value)
        {
            Validate();
        }

        partial void OnGameDirectoryChanged(string value)
        {
            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(InstanceName))
            {
                ErrorMessage = "请输入实例名称";
                CanConfirm = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(MinecraftVersion))
            {
                ErrorMessage = "请选择 Minecraft 版本";
                CanConfirm = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(GameDirectory))
            {
                ErrorMessage = "请选择游戏目录";
                CanConfirm = false;
                return;
            }

            if (!Directory.Exists(GameDirectory))
            {
                ErrorMessage = "游戏目录不存在";
                CanConfirm = false;
                return;
            }

            // 检查实例名称是否已存在
            string versionDir = Path.Combine(GameDirectory, "versions", InstanceName);
            if (Directory.Exists(versionDir))
            {
                ErrorMessage = "该实例名称已存在";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        [RelayCommand]
        private async Task BrowseDirectoryAsync()
        {
            // TODO: 打开文件夹选择对话框
            await Task.CompletedTask;
        }
    }
}
