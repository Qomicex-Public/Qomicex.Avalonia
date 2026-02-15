using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 对话框基类 ViewModel
    /// </summary>
    public partial class DialogBaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private DialogResult _dialogResult = DialogResult.None;

        /// <summary>
        /// 关闭对话框并返回结果
        /// </summary>
        [RelayCommand]
        protected void CloseDialog(DialogResult result)
        {
            DialogResult = result;
        }

        /// <summary>
        /// 确认并关闭
        /// </summary>
        [RelayCommand]
        protected virtual void Confirm()
        {
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// 取消并关闭
        /// </summary>
        [RelayCommand]
        protected virtual void Cancel()
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
