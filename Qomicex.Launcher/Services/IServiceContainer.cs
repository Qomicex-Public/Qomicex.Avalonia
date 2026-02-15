using System;
using System.Collections.Generic;

namespace Qomicex.Launcher.Services
{
    public interface IServiceContainer
    {
        T? GetService<T>();
        void RegisterService<T>(T service);
    }

    public class DefaultServiceContainer : IServiceContainer
    {
        private readonly Dictionary<Type, object> _services = new();

        public T? GetService<T>()
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var service))
            {
                return (T)service;
            }
            return default;
        }

        public void RegisterService<T>(T service)
        {
            _services[typeof(T)] = service ?? throw new ArgumentNullException(nameof(service));
        }
    }
}