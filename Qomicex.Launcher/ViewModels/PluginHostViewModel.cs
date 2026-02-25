using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Launcher.ViewModels
{
    public class PluginHostViewModel : PageViewModelBase
    {
        private readonly string _title;

        public UserControl PluginView { get; }
        public ObservableObject InnerViewModel { get; }

        public PluginHostViewModel(string title, UserControl pluginView, ObservableObject innerViewModel)
        {
            _title = title;
            PluginView = pluginView;
            InnerViewModel = innerViewModel;

            // 把插件自己的 ViewModel 绑到它的 UserControl 上
            pluginView.DataContext = innerViewModel;
        }

        public override string Title => _title;
        public override string Icon => "icon_plugin";   // 以后改成动态
    }
}
