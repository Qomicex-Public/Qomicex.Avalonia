using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Qomicex.Launcher.ViewModels;
using System;
using System.Collections.Generic;

namespace Qomicex.Launcher
{
    public class ViewLocator : IDataTemplate
    {
        // 可选：添加命名空间映射，增加灵活性
        private static readonly Dictionary<string, string> NamespaceMap = new()
        {
            { "ViewModels", "Views.Pages" }  // ViewModel 命名空间 → 实际视图命名空间
        };

        private static readonly Dictionary<Type, Type> TypeCache = []; // 缓存，提升性能

        public Control? Build(object? param)
        {
            if (param == null)
                return new TextBlock { Text = "[Null ViewModel]" };

            var vmType = param.GetType();

            if (TypeCache.TryGetValue(vmType, out var cachedViewType))
            {
                return CreateView(cachedViewType, param);
            }

            // 获取原始完整名称
            var fullName = vmType.FullName;
            if (fullName == null)
                return new TextBlock { Text = "[Invalid VM Type]" };

            // 替换命名空间
            var viewNamespace = fullName;
            foreach (var (fromNs, toNs) in NamespaceMap)
            {
                viewNamespace = viewNamespace.Replace(fromNs, toNs);
            }

            // 替换类名后缀
            var viewName = viewNamespace
                .Replace("ViewModel", "Page"); // LibraryPageViewModel → LibraryPage

            var viewType = Type.GetType(viewName);

            if (viewType != null)
            {
                TypeCache[vmType] = viewType; // 缓存
                return CreateView(viewType, param);
            }

            return new TextBlock
            {
                Text = $"View not found for:\n{vmType.FullName}\nExpected: {viewName}",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            };
        }

        private static Control CreateView(Type viewType, object viewModel)
        {
            var control = Activator.CreateInstance(viewType) as Control;
            if (control != null)
            {
                control.DataContext = viewModel; // 确保绑定
            }
            return control ?? new TextBlock { Text = "Failed to create view" };
        }

        public bool Match(object? data)
        {
            return data is ViewModelBase;
        }
    }
}