using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Irihi.Avalonia.Shared.Contracts;
using System;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 对话框基类 ViewModel
    /// </summary>
    public abstract class DialogBaseViewModel : ObservableObject, IDialogContext
    {
        public event EventHandler<object?>? RequestClose;
        protected object? DialogResult { get; set; }

        public void Close() => RequestClose?.Invoke(this, DialogResult);
    }
}