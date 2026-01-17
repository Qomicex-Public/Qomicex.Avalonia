using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public abstract partial class DialogViewModelBase<TResult> : ViewModelBase
    {
        public string Title { get; set; } = "对话框";
        protected TaskCompletionSource<TResult?> Result { get; } = new();

        public Task<TResult?> Task => Result.Task;

        protected void SetResult(TResult? value)
        {
            if (Result.TrySetResult(value))
            {
                // TODO: 可以在这里加关闭动画逻辑等
            }
        }

        public void Cancel() => SetResult(default);
    }
}
