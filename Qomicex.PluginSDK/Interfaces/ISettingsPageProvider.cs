
namespace Qomicex.PluginSDK.Interfaces
{
    public interface ISettingsPageProvider : IPlugin
    {
        string PageTitle { get; }
        string PageIcon { get; }
        object GetViewModel();  // PageViewModelBase
        object GetView();  // UserControl
    }
}
