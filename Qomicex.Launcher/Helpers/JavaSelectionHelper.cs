using Qomicex.Core.Modules.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// Java 选择助手，用于处理 Java 环境的选择和验证
    /// </summary>
    public static class JavaSelectionHelper
    {
        /// <summary>
        /// 从选中的文件路径验证并提取 Java 信息
        /// </summary>
        /// <param name="filePath">选中的文件路径（通常是 java.exe 或 java）</param>
        /// <returns>验证后的 Java 信息，如果验证失败则返回 null</returns>
        public static async Task<DataDetails.Java?> ValidateAndExtractJavaAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return null;
            }

            try
            {
                var javaHome = ExtractJavaHome(filePath);
                if (string.IsNullOrEmpty(javaHome))
                {
                    return null;
                }

                // 使用 SearchJava 来验证和获取 Java 信息
                var options = new JavaHelper.JavaSearchOptions
                {
                    Mode = JavaHelper.JavaSearchMode.Quick,
                    CustomRootPath = javaHome,
                    MaxResults = 1
                };

                var javaInfoList = await Task.Run(() => JavaHelper.SearchJava(options).ToList());
                
                if (javaInfoList.Count == 0)
                {
                    return null;
                }

                var javaInfo = javaInfoList[0];
                return new DataDetails.Java
                {
                    Name = javaInfo.Name,
                    Path = javaInfo.Path,
                    Version = javaInfo.Version,
                    VersionID = javaInfo.VersionID,
                    Type = javaInfo.Type,
                    Arch = javaInfo.Arch
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to validate Java at {filePath}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 从 java 可执行文件路径提取 JAVA_HOME 目录
        /// </summary>
        /// <remarks>
        /// 假设结构为: JAVA_HOME/bin/java.exe 或 JAVA_HOME/bin/java
        /// </remarks>
        private static string? ExtractJavaHome(string javaExecutablePath)
        {
            try
            {
                var fileInfo = new FileInfo(javaExecutablePath);
                var binDir = fileInfo.Directory;

                if (binDir?.Name.Equals("bin", StringComparison.OrdinalIgnoreCase) != true)
                {
                    return null;
                }

                var javaHome = binDir.Parent?.FullName;
                return !string.IsNullOrEmpty(javaHome) && Directory.Exists(javaHome) ? javaHome : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取 Java 可执行文件的有效扩展名列表
        /// </summary>
        public static IReadOnlyList<string> GetJavaExecutablePatterns()
        {
            return System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Windows)
                ? new[] { "*.exe" }
                : new[] { "java" };
        }
    }
}
