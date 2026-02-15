
using Avalonia.Controls.Notifications;
using Qomicex.Launcher.Interfaces;
using System;
using Ursa.Controls;

namespace Qomicex.Launcher.Services
{
    public class UrsaToastService : IToastService
    {
        private WindowToastManager? _manager;

        public void SetManager(WindowToastManager manager)
        {
            _manager = manager;
        }

        public void Show(string message, NotificationType type = NotificationType.Information)
        {
            if (_manager == null) return;

            var toast = new Toast
            {
                Content = message,
                Type = type,
                Expiration = TimeSpan.FromSeconds(3),
                ShowIcon = true,
                ShowClose = true

            };

            _manager.Show(toast);
        }

        public void Success(string message)
            => Show(message, NotificationType.Success);

        public void Error(string message)
            => Show(message, NotificationType.Error);

        public void Info(string message)
            => Show(message, NotificationType.Information);

        public void Warning(string message)
            => Show(message, NotificationType.Warning);

    }
}