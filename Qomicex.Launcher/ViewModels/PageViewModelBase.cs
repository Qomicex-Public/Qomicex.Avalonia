using CommunityToolkit.Mvvm.ComponentModel;

namespace Qomicex.Launcher.ViewModels
{
    public abstract partial class PageViewModelBase : ViewModelBase
    {
        public virtual string Title { get; } = "未命名页面";
        public virtual string Icon { get; } = "Cube";
    }
}
