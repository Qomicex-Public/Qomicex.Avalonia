using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.ViewModels.Dialogs;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class ManageDirectoriesDialog : UserControl
    {
        private bool _isDragging = false;
        private int _dragSourceIndex = -1;
        private Point _dragStartPoint;
        private const int DragThreshold = 5; // 拖拽阈值像素

        public ManageDirectoriesDialog()
        {
            InitializeComponent();
            AddHandler(DragDrop.DragOverEvent, OnAddDirectoryDragOver);
            AddHandler(DragDrop.DropEvent, OnAddDirectoryDrop);
        }

        private void OnAddDirectoryDragOver(object? sender, DragEventArgs e)
        {
            if (e.DataTransfer.Contains(DataFormat.File))
            {
                var files = e.DataTransfer.TryGetFiles();
                if (files?.Length > 0)
                {
                    var path = files[0].Path.LocalPath;
                    if (Directory.Exists(path))
                    {
                        e.DragEffects = DragDropEffects.Copy;
                        e.Handled = true;
                        return;
                    }
                }
            }
            e.DragEffects = DragDropEffects.None;
            e.Handled = true;
        }

        private async void OnAddDirectoryDrop(object? sender, DragEventArgs e)
        {
            if (e.DataTransfer.Contains(DataFormat.File))
            {
                var files = e.DataTransfer.TryGetFiles();
                if (files?.Length > 0)
                {
                    var path = files[0].Path.LocalPath;
                    if (Directory.Exists(path) && DataContext is ManageDirectoriesDialogViewModel vm)
                    {
                        await vm.AddNewDirectoryWithPathAsync(path);
                        e.Handled = true;
                    }
                }
            }
        }

        private void OnToggleSwitchClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // 当 ToggleSwitch 被点击时，标记 ViewModel 为有更改
            if (DataContext is ManageDirectoriesDialogViewModel vm)
            {
                if (sender is ToggleSwitch toggleSwitch && toggleSwitch.DataContext is GameDirectory directory)
                {
                    // ToggleSwitch 已经通过 TwoWay 绑定修改了 IsEnabled
                    // 我们只需要标记有更改
                    vm.HasChanges = true;
                }
            }
        }

        /// <summary>
        /// 指针按下事件 - 开始拖拽
        /// </summary>
        private void OnItemPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Grid grid) return;
            if (DataContext is not ManageDirectoriesDialogViewModel vm) return;

            // 获取当前项的索引
            var listBox = this.FindControl<ListBox>("DirectoriesListBox");
            if (listBox == null) return;

            var item = grid.DataContext as GameDirectory;
            if (item == null) return;

            _dragSourceIndex = vm.Directories.IndexOf(item);
            if (_dragSourceIndex < 0) return;

            _dragStartPoint = e.GetPosition(grid);
            _isDragging = false; // 还没有真正开始拖拽

            // 捕获指针
            e.Pointer.Capture(grid);
        }

        /// <summary>
        /// 指针移动事件 - 处理拖拽
        /// </summary>
        private void OnItemPointerMoved(object? sender, PointerEventArgs e)
        {
            if (sender is not Grid grid) return;
            if (_dragSourceIndex < 0) return;
            if (DataContext is not ManageDirectoriesDialogViewModel vm) return;

            var currentPosition = e.GetPosition(grid);
            var delta = currentPosition - _dragStartPoint;

            // 检查是否超过拖拽阈值
            if (!_isDragging && (System.Math.Abs(delta.X) > DragThreshold || System.Math.Abs(delta.Y) > DragThreshold))
            {
                _isDragging = true;
            }

            if (_isDragging)
            {
                // 获取目标项
                var listBox = this.FindControl<ListBox>("DirectoriesListBox");
                if (listBox == null) return;

                // 通过视觉树查找目标项
                var targetElement = listBox.InputHitTest(e.GetPosition(listBox)) as Control;
                if (targetElement == null) return;

                // 向上查找到 Grid
                var targetGrid = FindParentGrid(targetElement);
                if (targetGrid == null || targetGrid == grid) return;

                var targetItem = targetGrid.DataContext as GameDirectory;
                if (targetItem == null) return;

                var targetIndex = vm.Directories.IndexOf(targetItem);
                if (targetIndex < 0 || targetIndex == _dragSourceIndex) return;

                // 执行移动
                vm.MoveItem(_dragSourceIndex, targetIndex);
                _dragSourceIndex = targetIndex;
            }
        }

        /// <summary>
        /// 指针释放事件 - 结束拖拽
        /// </summary>
        private void OnItemPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (sender is not Grid grid) return;

            // 释放指针捕获
            e.Pointer.Capture(null);

            // 重置拖拽状态
            _isDragging = false;
            _dragSourceIndex = -1;
        }

        /// <summary>
        /// 向上查找到 Grid 控件
        /// </summary>
        private Grid? FindParentGrid(Control? control)
        {
            var current = control;
            while (current != null)
            {
                if (current is Grid grid && grid.DataContext is GameDirectory)
                {
                    return grid;
                }
                current = current.Parent as Control;
            }
            return null;
        }
    }
}
