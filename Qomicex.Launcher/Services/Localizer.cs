using Avalonia;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

public class Localizer : INotifyPropertyChanged
{
    public static Localizer Instance { get; } = new();

    private Dictionary<string, string> _translations = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private Localizer() { }

    public string GetString(string key)
    {
        if (_translations.TryGetValue(key, out var value))
            return value;
        return $"!{key}!";
    }

    public void LoadLanguage(string languageCode)
    {
        var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

        var uri = new Uri($"avares://{assemblyName}/Assets/Languages/{languageCode}.json");

        if (!AssetLoader.Exists(uri))
        {
            System.Diagnostics.Debug.WriteLine($"[Localizer] 文件不存在: {uri}");
            return;
        }

        try
        {
            using var stream = AssetLoader.Open(uri);
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();

            var translations = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (translations != null && translations.Count > 0)
            {
                _translations = translations;

                if (Application.Current?.Resources != null)
                {
                    var keysToRemove = new List<string>();
                    foreach (var key in Application.Current.Resources.Keys)
                    {
                        if (key is string strKey && strKey.Contains(".")) // 键都含 . 如 home.launch
                        {
                            keysToRemove.Add(strKey);
                        }
                    }
                    foreach (var key in keysToRemove)
                    {
                        Application.Current.Resources.Remove(key);
                    }

                    foreach (var kvp in translations)
                    {
                        Application.Current.Resources[kvp.Key] = kvp.Value;
                    }
                }
                // 通知所有属性变化
                NotifyPropertyChanged(string.Empty);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Localizer] 加载失败: {ex.Message}");
        }
    }

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}