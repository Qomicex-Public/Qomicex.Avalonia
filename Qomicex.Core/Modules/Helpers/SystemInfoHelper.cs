using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using static Qomicex.Core.DataModules;

namespace Qomicex.Core.Modules.Helpers
{
    public class SystemInfoHelper
    {
    
        public static string OsName {
            get
            {
                if value != null {
                    return value;
                }
                else
                {
                    SystemInfo info = GetSystemInfo();
                    if (info != null) {
                        value = info.Name;
                        return info.Name;
                    }
                }
            }
        }
        public static string OsArch
    {
        get
        {
            if value != null {
                return value;
            }
            else
            {
                SystemInfo info = GetSystemInfo();
                if (info != null)
                {
                    value = info.Arch;
                    return info.Arch;
                }
            }
        }
    }
        public static string Separator
    {
        get
        {
            if value != null {
                return value;
            }
            else
            {
                SystemInfo info = GetSystemInfo();
                if (info != null)
                {
                    if (info.Name.ToLower().Contains("windows"))
                    {
                        value = ";";
                    }
                    else
                    {
                        value = ":";
                    }
                    return value;
                }
            }
        }
    }

        public static SystemInfo GetSystemInfo()
        {
            string osDescription = System.Runtime.InteropServices.RuntimeInformation.OSDescription;
            string osName;
            if (osDescription.Contains("Windows", StringComparison.OrdinalIgnoreCase))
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
