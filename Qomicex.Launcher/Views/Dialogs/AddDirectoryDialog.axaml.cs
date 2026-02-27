using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System.IO;
using System.Linq;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class AddDirectoryDialog : UserControl
    {
        public AddDirectoryDialog()
        {
            InitializeComponent();
            AddHandler(DragDrop.DragOverEvent, OnDragOver);
            AddHandler(DragDrop.DropEvent, OnDrop);
        }

        private void OnDragOver(object? sender, DragEventArgs e)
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

        private void OnDrop(object? sender, DragEventArgs e)
        {
            if (e.DataTransfer.Contains(DataFormat.File))
            {
                var files = e.DataTransfer.TryGetFiles();
                if (files?.Length > 0)
                {
                    var path = files[0].Path.LocalPath;
                    if (Directory.Exists(path) && DataContext is ViewModels.Dialogs.AddDirectoryDialogViewModel vm)
                    {
                        vm.DirectoryPath = path;
                        if (string.IsNullOrWhiteSpace(vm.DirectoryName))
                        {
                            vm.DirectoryName = Path.GetFileName(path) ?? "新目录";
                        }
                        e.Handled = true;
                    }
                }
            }
        }
    }
}
