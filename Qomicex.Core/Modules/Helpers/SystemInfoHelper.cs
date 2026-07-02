using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static Qomicex.Core.DataModules;

namespace Qomicex.Core.Modules.Helpers
{
    public class SystemInfoHelper
    {
        private static readonly Lazy<string> _osName = new(() => GetSystemInfo().OSName ?? "unknown");
        private static readonly Lazy<string> _osArch = new(() => RuntimeInformation.OSArchitecture.ToString().ToLower());
        private static readonly Lazy<string> _separator = new(() =>
        {
            var info = GetSystemInfo();
            if (info.OSName != null && info.OSName.Contains("windows", StringComparison.OrdinalIgnoreCase))
                return ";";
            return ":";
        });

        public static string OsName => _osName.Value;
        public static string OsArch => _osArch.Value;
        public static string Separator => _separator.Value;

        public static SystemInfo GetSystemInfo()
        {
            string osDescription = System.Runtime.InteropServices.RuntimeInformation.OSDescription;
            string osName;
            
            // 优先使用 API 检测（更可靠）
            if (OperatingSystem.IsWindows())
                osName = "windows";
            else if (OperatingSystem.IsLinux())
                osName = "linux";
            else if (OperatingSystem.IsMacOS())
                osName = "osx";
            else if (osDescription.Contains("Windows", StringComparison.OrdinalIgnoreCase))
                osName = "windows";
            else if (osDescription.Contains("Linux", StringComparison.OrdinalIgnoreCase))
                osName = "linux";
            else if (osDescription.Contains("Darwin", StringComparison.OrdinalIgnoreCase) || osDescription.Contains("Mac", StringComparison.OrdinalIgnoreCase))
                osName = "osx";
            else osName = "unknown";

            // 提取大版本号
            string versionId = "unknown";
            try
            {
                if (osName == "windows")
                {
                    // Windows: Environment.OSVersion.Version.Major 通常对应大版本号
                    versionId = Environment.OSVersion.Version.Major.ToString();
                }
                else if (osName == "linux")
                { // Linux: OSDescription 里通常是 "Linux 5.x.x"
                    var parts = osDescription.Split(' ');
                    if (parts.Length > 1 && int.TryParse(parts[1].Split('.')[0], out int major))
                        versionId = major.ToString();
                }
                else if (osName == "osx")
                { // macOS: Darwin 内核版本号
                    var parts = osDescription.Split(' ');
                    if (parts.Length > 1 && int.TryParse(parts[1].Split('.')[0], out int major))
                        versionId = major.ToString();
                }
            }
            catch
            {
                versionId = "unknown";
            }
            return new SystemInfo
            {
                OS = osDescription,
                OSVersion = Environment.OSVersion.VersionString,
                OSName = osName,
                Architecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString(),
                OSVersionID = versionId
            };
        }
    }
}
