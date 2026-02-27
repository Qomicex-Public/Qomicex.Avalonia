using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 目录管理对话框 ViewModel
    /// </summary>
    public partial class ManageDirectoriesDialogViewModel : DialogBaseViewModel
    {
        private readonly IFileSelectionService _fileSelectionService;

        [ObservableProperty]
        private ObservableCollection<GameDirectory> _directories = new();

        [ObservableProperty]
        private GameDirectory? _selectedDirectory;

        [ObservableProperty]
        private bool _isEmpty;

        /// <summary>
        /// 是否有任何更改（用于判断是否需要保存）
        /// </summary>
        [ObservableProperty]
        private bool _hasChanges = false;

        public ManageDirectoriesDialogViewModel(IEnumerable<GameDirectory> directories, IFileSelectionService fileSelectionService)
        {
            _fileSelectionService = fileSelectionService;
            // 按 Order 排序
            var sortedDirs = directories.OrderBy(d => d.Order).ToList();
            Directories = new ObservableCollection<GameDirectory>(sortedDirs);
            IsEmpty = !Directories.Any();
        }

        /// <summary>
        /// 移除目录命令
        /// </summary>
        [RelayCommand]
        private void RemoveDirectory(GameDirectory? directory)
        {
            if (directory == null) return;

            Directories.Remove(directory);
            IsEmpty = !Directories.Any();
            HasChanges = true;
        }

        /// <summary>
        /// 设为默认目录命令
        /// </summary>
        [RelayCommand]
        private void SetAsDefault(GameDirectory? directory)
        {
            if (directory == null) return;

            foreach (var dir in Directories)
            {
                dir.IsDefault = false;
            }
            directory.IsDefault = true;
            HasChanges = true;
        }

        /// <summary>
        /// 切换启用状态命令
        /// </summary>
        [RelayCommand]
        private void ToggleEnabled(GameDirectory? directory)
        {
            if (directory == null) return;
            if (directory.IsDefault) return; // 默认目录不能被禁用

            directory.IsEnabled = !directory.IsEnabled;
            HasChanges = true;
        }

        /// <summary>
        /// 编辑目录命令
        /// </summary>
        [RelayCommand]
        private async Task EditDirectoryAsync(GameDirectory? directory)
        {
            if (directory == null) return;

            // 创建编辑对话框
            var dialogVm = new AddDirectoryDialogViewModel(_fileSelectionService)
            {
                DirectoryName = directory.Name,
                DirectoryPath = directory.Path,
                IsEditMode = true
            };

            var result = await Ursa.Controls.OverlayDialog.ShowModal<Views.Dialogs.AddDirectoryDialog, AddDirectoryDialogViewModel>(
                vm: dialogVm,
                options: new Ursa.Controls.OverlayDialogOptions
                {
                    Title = "编辑目录",
                    Buttons = Ursa.Controls.DialogButton.OKCancel,
                    HorizontalAnchor = Ursa.Controls.HorizontalPosition.Center,
                    VerticalAnchor = Ursa.Controls.VerticalPosition.Center
                });

            if (result == Ursa.Controls.DialogResult.OK && dialogVm.CanConfirm)
            {
                directory.Name = dialogVm.DirectoryName;
                directory.Path = dialogVm.DirectoryPath;
                HasChanges = true;
            }
        }

        /// <summary>
        /// 打开文件夹命令
        /// </summary>
        [RelayCommand]
        private void OpenFolder(GameDirectory? directory)
        {
            if (directory == null) return;
            if (!Directory.Exists(directory.Path)) return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = directory.Path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to open folder: {ex.Message}");
            }
        }

        /// <summary>
        /// 添加新目录命令（从管理对话框内部调用）
        /// </summary>
        [RelayCommand]
        private async Task AddNewDirectoryAsync()
        {
            await AddNewDirectoryWithPathAsync(null);
        }

        /// <summary>
        /// 添加新目录（带预填路径）
        /// </summary>
        public async Task AddNewDirectoryWithPathAsync(string? prefillPath)
        {
            var dialogVm = new AddDirectoryDialogViewModel(_fileSelectionService);

            if (!string.IsNullOrEmpty(prefillPath))
            {
                dialogVm.DirectoryPath = prefillPath;
                dialogVm.DirectoryName = System.IO.Path.GetFileName(prefillPath) ?? "新目录";
            }

            var result = await Ursa.Controls.OverlayDialog.ShowModal<Views.Dialogs.AddDirectoryDialog, AddDirectoryDialogViewModel>(
                vm: dialogVm,
                options: new Ursa.Controls.OverlayDialogOptions
                {
                    Title = "添加游戏目录",
                    Buttons = Ursa.Controls.DialogButton.OKCancel,
                    HorizontalAnchor = Ursa.Controls.HorizontalPosition.Center,
                    VerticalAnchor = Ursa.Controls.VerticalPosition.Center
                });

            if (result == Ursa.Controls.DialogResult.OK && dialogVm.CanConfirm)
            {
                var newDirectory = new GameDirectory
                {
                    Name = dialogVm.DirectoryName,
                    Path = dialogVm.DirectoryPath,
                    IsEnabled = true,
                    IsDefault = !Directories.Any() // 如果是第一个目录，设为默认
                };

                Directories.Add(newDirectory);
                IsEmpty = false;
                HasChanges = true;
            }
        }

        /// <summary>
        /// 上移目录命令（排序）
        /// </summary>
        [RelayCommand]
        private void MoveUp(GameDirectory? directory)
        {
            if (directory == null) return;

            var index = Directories.IndexOf(directory);
            if (index > 0)
            {
                Directories.Move(index, index - 1);
                UpdateOrder();
                HasChanges = true;
            }
        }

        /// <summary>
        /// 下移目录命令（排序）
        /// </summary>
        [RelayCommand]
        private void MoveDown(GameDirectory? directory)
        {
            if (directory == null) return;

            var index = Directories.IndexOf(directory);
            if (index < Directories.Count - 1)
            {
                Directories.Move(index, index + 1);
                UpdateOrder();
                HasChanges = true;
            }
        }

        /// <summary>
        /// 更新所有目录的 Order 字段
        /// </summary>
        private void UpdateOrder()
        {
            for (int i = 0; i < Directories.Count; i++)
            {
                Directories[i].Order = i;
            }
        }

        /// <summary>
        /// 移动项目（用于拖拽排序）
        /// </summary>
        public void MoveItem(int sourceIndex, int targetIndex)
        {
            if (sourceIndex < 0 || sourceIndex >= Directories.Count) return;
            if (targetIndex < 0 || targetIndex >= Directories.Count) return;
            if (sourceIndex == targetIndex) return;

            var item = Directories[sourceIndex];
            Directories.RemoveAt(sourceIndex);
            Directories.Insert(targetIndex, item);

            UpdateOrder();
            HasChanges = true;
        }

        /// <summary>
        /// 拖拽开始
        /// </summary>
        [RelayCommand]
        private void DragStarted(GameDirectory? directory)
        {
            // 拖拽开始时的处理（可选）
        }

        /// <summary>
        /// 拖拽结束
        /// </summary>
        [RelayCommand]
        private void DragEnded(GameDirectory? directory)
        {
            // 拖拽结束时的处理（可选）
            UpdateOrder();
            HasChanges = true;
        }

        [RelayCommand]
        private void Confirm()
        {
            DialogResult = Ursa.Controls.DialogResult.OK;
            Close();
        }

        [RelayCommand]
        private void Cancel()
        {
            DialogResult = Ursa.Controls.DialogResult.Cancel;
            Close();
        }

    }
}
