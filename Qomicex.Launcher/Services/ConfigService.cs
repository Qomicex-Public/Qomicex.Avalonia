using Qomicex.Launcher.Models.Config;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Timers;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 配置管理服务
    /// </summary>
    public class ConfigService
    {
        private static ConfigService? _instance;
        public static ConfigService Instance => _instance ??= new ConfigService();

        private LauncherConfig _config = new();
        private readonly string _configPath;
        private readonly Timer _saveTimer;
        private bool _isDirty = false;

        /// <summary>
        /// 配置变更事件
        /// </summary>
        public event Action<LauncherConfig>? ConfigChanged;

        private ConfigService()
        {
            // 配置文件路径：%AppData%/Qomicex.Launcher/config.json
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var configDir = Path.Combine(appData, "Qomicex.Launcher");
            Directory.CreateDirectory(configDir);
            _configPath = Path.Combine(configDir, "config.json");

            // 防抖保存定时器（500ms）
            _saveTimer = new Timer(500);
            _saveTimer.Elapsed += OnSaveTimerElapsed;
            _saveTimer.AutoReset = false;

            LoadConfig();
        }

        /// <summary>
        /// 当前配置
        /// </summary>
        public LauncherConfig Config => _config;

        /// <summary>
        /// 加载配置
        /// </summary>
        public void LoadConfig()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var loadedConfig = JsonSerializer.Deserialize<LauncherConfig>(json);
                    
                    if (loadedConfig != null)
                    {
                        _config = loadedConfig;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载配置失败: {ex.Message}");
                // 使用默认配置
                _config = new LauncherConfig();
            }
        }

        /// <summary>
        /// 保存配置（防抖）
        /// </summary>
        public void SaveConfig()
        {
            _isDirty = true;
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        /// <summary>
        /// 立即保存配置
        /// </summary>
        public async Task SaveConfigAsync()
        {
            if (!_isDirty) return;

            try
            {
                var json = JsonSerializer.Serialize(_config, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_configPath, json);
                _isDirty = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存配置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新配置
        /// </summary>
        public void UpdateConfig(Action<LauncherConfig> updateAction)
        {
            updateAction(_config);
            ConfigChanged?.Invoke(_config);
            SaveConfig();
        }

        /// <summary>
        /// 应用程序退出时确保保存
        /// </summary>
        public void Shutdown()
        {
            _saveTimer.Stop();
            if (_isDirty)
            {
                SaveConfigAsync().Wait();
            }
        }

        private void OnSaveTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            if (_isDirty)
            {
                _ = SaveConfigAsync();
            }
        }
    }
}
