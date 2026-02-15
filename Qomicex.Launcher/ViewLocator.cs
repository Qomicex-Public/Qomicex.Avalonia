using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Qomicex.Launcher.ViewModels;
using System;

namespace Qomicex.Launcher
{
    public class ViewLocator : IDataTemplate
    {
        public Control? Build(object? param)
        {
            if (param == null)
                return new TextBlock { Text = "Data is null" };

            // 根据 ViewModel 类型计算对应的 View 类型（约定命名）
            var vmType = param.GetType();
            var viewName = vmType.FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
            var viewType = Type.GetType(viewName);

            if (viewType == null)
            {
                return new TextBlock { Text = $"View not found for {vmType.Name}" };
            }

            // 创建 View 实例（View 通常是无参构造）
            var control = (Control)Activator.CreateInstance(viewType)!;

            // 设置 DataContext 为传入的 ViewModel 实例（已经由 DI 创建好的）
            control.DataContext = param;

            return control;
        }

        public bool Match(object? data)
        {
            // 匹配所有你的 ViewModel 基类
            return data is ViewModelBase;
        }
    }
}