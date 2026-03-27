using Qomicex.Core.Common;
using Qomicex.PluginSDK.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.PluginSDK.Interfaces
{
    public interface IPlugin
    {
        string Id { get; }
        string Name { get; }
        Version Version { get; }
        string Description { get; }
        bool IsEnabled { get; set; }

        Task<Result<bool, PluginError>> InitializeAsync(IServiceProvider services);
        Task<Result<bool, PluginError>> ShutdownAsync();
    }
}
