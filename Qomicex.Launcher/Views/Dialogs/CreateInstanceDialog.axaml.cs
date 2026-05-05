using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using Qomicex.Launcher.ViewModels.Dialogs;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class CreateInstanceDialog : UserControl
    {
        public CreateInstanceDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void OnFilterChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (DataContext is CreateInstanceDialogViewModel vm && sender is RadioButton rb)
            {
                vm.SelectedFilter = rb.Content?.ToString() ?? "正式版";
            }
        }

        private void OnVanillaSelected(object? sender, PointerPressedEventArgs e)
        {
            if (DataContext is CreateInstanceDialogViewModel vm)
            {
                vm.SelectedForgeVersion = null;
                vm.SelectedFabricVersion = null;
                vm.SelectedNeoForgeVersion = null;
                vm.SelectedQuiltVersion = null;
                vm.SelectedLiteLoaderVersion = null;
                vm.SelectedOptifineVersion = null;
                vm.LoaderType = "Vanilla";
                vm.LoaderVersion = string.Empty;
            }
        }

        private async void OnImportModpackPressed(object? sender, PointerPressedEventArgs e)
        {
            if (DataContext is CreateInstanceDialogViewModel vm)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                if (topLevel == null) return;

                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "选择整合包文件",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("Modpack") { Patterns = new[] { "*.zip", "*.mrpack" } },
                        new FilePickerFileType("ZIP") { Patterns = new[] { "*.zip" } },
                        new FilePickerFileType("All") { Patterns = new[] { "*.*" } }
                    }
                });

                if (files.Count > 0)
                {
                    await vm.ImportModpackAsync(files[0].Path.LocalPath);
                }
            }
        }
    }
}
