using Avalonia.Controls.Notifications;

namespace Qomicex.PluginSDK.Interfaces
{
    public interface IToastService
    {
        void Show(string message, NotificationType type = NotificationType.Information);
        void Success(string message);
        void Error(string message);
        void Info(string message);
        void Warning(string message);
    }
}
