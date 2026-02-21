using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 确认对话框 ViewModel
    /// </summary>
    public partial class ConfirmDialogViewModel : DialogBaseViewModel
    {
        [ObservableProperty]
        private string _title = "确认";

        [ObservableProperty]
        private string _message = string.Empty;

        [ObservableProperty]
        private string _confirmButtonText = "确认";

        [ObservableProperty]
        private string _cancelButtonText = "取消";

        [ObservableProperty]
        private bool _isDestructive = false;

        public ConfirmDialogViewModel(string message, string title = "确认", bool isDestructive = false)
        {
            Message = message;
            Title = title;
            IsDestructive = isDestructive;

            if (isDestructive)
            {
                ConfirmButtonText = "删除";
            }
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
