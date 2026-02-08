using Avalonia.Controls;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Qomicex.Launcher.Services
{
    public class LanguageManager : INotifyPropertyChanged
    {
        private static LanguageManager? _instance;
        public static LanguageManager Instance => _instance ??= new LanguageManager();

        private Dictionary<string, string> _resources = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        // 当前语言代码
        private string _currentCulture = "zh-CN";

        public List<LanguageInfo> AvailableLanguages { get; } = new()
        {
            new LanguageInfo("简体中文", "zh-CN"),
            new LanguageInfo("English", "en-US")
        };

        private LanguageManager()
        {
            // 关键优化：如果是设计模式，不加载真实文件，避免报错
            if (Design.IsDesignMode) return;

            LoadLanguage(_currentCulture);
        }

        // 核心索引器
        public string this[string key]
        {
            get
            {
                //设计模式下，直接返回 Key，方便预览布局！
                // 例如：界面上会显示 "[App_Title]"，让你知道这里有字
                if (Design.IsDesignMode)
                {
                    return $"[{key}]";
                }

                if (_resources.TryGetValue(key, out var value))
                {
                    return value;
                }
                return $"#{key}#"; // 运行时找不到 Key 的提示
            }
        }

        public string CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (_currentCulture != value)
                {
                    _currentCulture = value;
                    LoadLanguage(value);
                    // 通知索引器更新，所有绑定了 {L Key} 的界面会自动刷新
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
                }
            }
        }

        private void LoadLanguage(string culture)
        {
            var uri = new Uri($"avares://Qomicex.Launcher/Assets/Languages/{culture}.json");
            try
            {
                if (AssetLoader.Exists(uri))
                {
                    using var stream = AssetLoader.Open(uri);
                    using var reader = new StreamReader(stream);
                    _resources = JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd()) ?? new();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载语言失败: {ex.Message}");
            }
        }
    }

    public record LanguageInfo(string Name, string Code);
}