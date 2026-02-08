using Avalonia.Data;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Launcher.MarkupExtensions
{
    public class L : MarkupExtension
    {
        // 构造函数支持直接传入 Key
        public L(string key)
        {
            Key = key;
        }

        public string Key { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            // 返回一个 Binding 对象
            // 这等价于你在 XAML 里手写 {Binding [Key], Source={x:Static LanguageManager.Instance}}
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = $"[{Key}]", // 绑定索引器
                Source = LanguageManager.Instance // 绑定源设为单例
            };
        }
    }
}