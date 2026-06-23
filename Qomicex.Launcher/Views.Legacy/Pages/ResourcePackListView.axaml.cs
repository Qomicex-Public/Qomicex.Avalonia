using Avalonia.Controls;
using Avalonia.Input;

namespace Qomicex.Launcher.Views.Pages
{
    public partial class ResourcePackListView : UserControl
    {
        public ResourcePackListView()
        {
            InitializeComponent();
            WaterfallScroll.AddHandler(ScrollViewer.ScrollChangedEvent, OnScrollChanged);
            CardScroll.AddHandler(ScrollViewer.ScrollChangedEvent, OnScrollChanged);
            ListScroll.AddHandler(ScrollViewer.ScrollChangedEvent, OnScrollChanged);
        }

        private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (sender is not ScrollViewer sv) return;
            if (sv.Offset.Y + sv.Viewport.Height >= sv.Extent.Height - 50)
            {
                if (DataContext is ViewModels.Pages.ResourcePackListViewModel vm
                    && vm.LoadMoreCommand.CanExecute(null))
                    vm.LoadMoreCommand.Execute(null);
            }
        }
    }
}
