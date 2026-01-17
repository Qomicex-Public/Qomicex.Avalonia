using Qomicex.Launcher.ViewModels.Dialogs;
using System;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    public interface IDialogService
    {
        /// <summary>
        /// 显示一个自定义对话框，并返回 ViewModel 的结果
        /// </summary>
        /// <typeparam name="TResult">对话框返回的结果类型（可以是任何类型，包括 null）</typeparam>
        /// <typeparam name="TViewModel">对话框的 ViewModel 类型（必须继承 DialogViewModelBase  TResult）</typeparam>
        Task<TResult?> ShowDialogAsync<TViewModel, TResult>(
            Func<TViewModel> viewModelFactory)
            where TViewModel : DialogViewModelBase<TResult>;

        // 快捷方法：简单确认框（未来可扩展更多重载）
        Task<bool> ShowConfirmAsync(string title, string message);
        Task<string?> ShowInputAsync(string title, string message, string defaultValue = "");
    }
}
