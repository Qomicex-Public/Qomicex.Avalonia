using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Analyzers
{
    /// <summary>
    /// 崩溃报告分析器
    /// 解析 crash-reports/*.txt 文件格式
    /// </summary>
    public class CrashReportAnalyzer
    {
        /// <summary>
        /// 分析崩溃报告文件
        /// </summary>
        public async Task<CrashReportInfo> AnalyzeAsync(string filePath)
        {
            var content = await File.ReadAllTextAsync(filePath);
            return AnalyzeContent(content, filePath);
        }

        /// <summary>
        /// 分析崩溃报告内容
        /// </summary>
        public CrashReportInfo AnalyzeContent(string content, string fileName = "")
        {
            var info = new CrashReportInfo
            {
                FilePath = fileName,
                AnalysisTime = DateTime.Now
            };

            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            // 1. 解析标题行获取时间
            ParseHeader(lines, info);

            // 2. 提取游戏版本信息
            ExtractVersionInfo(lines, info);

            // 3. 提取Mod Loader信息
            ExtractModLoaderInfo(lines, info);

            // 4. 提取Mod列表
            ExtractModList(lines, info);

            // 5. 提取异常堆栈
            ExtractStackTrace(lines, info);

            // 6. 提取原始日志摘录（前100行）
            ExtractLogExcerpt(lines, info);

            return info;
        }

        /// <summary>
        /// 解析文件头
        /// </summary>
        private void ParseHeader(string[] lines, CrashReportInfo info)
        {
            if (lines.Length == 0) return;

            // 标题行格式: "---- Minecraft Crash Report ----"
            // 时间行格式: "Time: 2/8/26, 3:45 PM" 或 "Time: 2026-02-08 15:45:00"
            foreach (var line in lines.Take(5))
            {
                if (line.StartsWith("Time:", StringComparison.OrdinalIgnoreCase))
                {
                    var timeStr = line.Substring(5).Trim();
                    if (DateTime.TryParse(timeStr, out var crashTime))
                    {
                        info.CrashTime = crashTime;
                    }
                    break;
                }
            }

            // 从文件名解析时间（如果头部解析失败）
            if (info.CrashTime == default && !string.IsNullOrEmpty(info.FilePath))
            {
                var fileName = Path.GetFileNameWithoutExtension(info.FilePath);
                var match = Regex.Match(fileName, @"crash-(\d{4}-\d{2}-\d{2})");
                if (match.Success && DateTime.TryParse(match.Groups[1].Value, out var fileTime))
                {
                    info.CrashTime = fileTime;
                }
            }
        }

        /// <summary>
        /// 提取版本信息
        /// </summary>
        private void ExtractVersionInfo(string[] lines, CrashReportInfo info)
        {
            // 查找 Minecraft Version 行（崩溃报告格式）
            foreach (var line in lines)
            {
                if (line.StartsWith("Minecraft Version:", StringComparison.OrdinalIgnoreCase))
                {
                    info.MinecraftVersion = line.Substring(18).Trim();
                    break;
                }
            }

            // 如果在详情部分
            var detailsMatch = lines.FirstOrDefault(l => l.Contains("-- System Details --"));
            if (string.IsNullOrEmpty(info.MinecraftVersion) && detailsMatch != null)
            {
                var versionLine = lines.FirstOrDefault(l => 
                    l.Contains("Minecraft Version") || l.Contains("minecraft version"));
                if (versionLine != null)
                {
                    var parts = versionLine.Split(':');
                    if (parts.Length >= 2)
                    {
                        info.MinecraftVersion = parts[1].Trim();
                    }
                }
            }

            // 从日志内容提取（如："Loading Minecraft 1.20.1-Quilt"）
            if (string.IsNullOrEmpty(info.MinecraftVersion))
            {
                foreach (var line in lines)
                {
                    // Quilt/Fabric 启动日志格式: "Loading Minecraft 1.20.1-Quilt"
                    var quiltMatch = Regex.Match(line, @"Loading Minecraft\s+(\d+\.\d+\.?\d*)", RegexOptions.IgnoreCase);
                    if (quiltMatch.Success)
                    {
                        info.MinecraftVersion = quiltMatch.Groups[1].Value;
                        break;
                    }

                    // 其他格式: "Minecraft version: 1.20.1"
                    var genericMatch = Regex.Match(line, @"Minecraft[\s\w]*[:\s]+(\d+\.\d+\.?\d*)", RegexOptions.IgnoreCase);
                    if (genericMatch.Success && string.IsNullOrEmpty(info.MinecraftVersion))
                    {
                        info.MinecraftVersion = genericMatch.Groups[1].Value;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 提取Mod Loader信息
        /// </summary>
        private void ExtractModLoaderInfo(string[] lines, CrashReportInfo info)
        {
            // Quilt（优先检查，因为Quilt日志中也可能包含"Fabric"）
            var quiltLine = lines.FirstOrDefault(l => l.Contains("Quilt") || l.Contains("quilt"));
            if (quiltLine != null)
            {
                info.ModLoader = "Quilt";
                // 提取Quilt版本，如 "Quilt Loader 0.16.0"
                var versionMatch = Regex.Match(quiltLine, @"Quilt\s+Loader\s+(\d+\.\d+\.?\d*)", RegexOptions.IgnoreCase);
                if (versionMatch.Success)
                {
                    info.ModLoaderVersion = versionMatch.Groups[1].Value;
                }
                return;
            }

            // Forge
            var forgeLine = lines.FirstOrDefault(l => 
                l.Contains("Forge") || l.Contains("FML") || l.Contains("modloader"));
            if (forgeLine != null)
            {
                info.ModLoader = "Forge";
                
                // 提取Forge版本
                var versionMatch = Regex.Match(forgeLine, @"Forge[^\d]*(\d+\.\d+\.\d+)");
                if (versionMatch.Success)
                {
                    info.ModLoaderVersion = versionMatch.Groups[1].Value;
                }
                return;
            }

            // Fabric
            var fabricLine = lines.FirstOrDefault(l => l.Contains("Fabric") && !l.Contains("quilt"));
            if (fabricLine != null)
            {
                info.ModLoader = "Fabric";
                var versionMatch = Regex.Match(fabricLine, @"Fabric[^\d]*(\d+\.\d+\.\d+)");
                if (versionMatch.Success)
                {
                    info.ModLoaderVersion = versionMatch.Groups[1].Value;
                }
                return;
            }

            // NeoForge
            var neoforgeLine = lines.FirstOrDefault(l => l.Contains("NeoForge"));
            if (neoforgeLine != null)
            {
                info.ModLoader = "NeoForge";
                return;
            }

            // 检查是否是Vanilla（没有Mod Loader）
            info.ModLoader = "Vanilla";
        }

        /// <summary>
        /// 提取Mod列表
        /// </summary>
        private void ExtractModList(string[] lines, CrashReportInfo info)
        {
            info.LoadedMods = new List<ModInfo>();

            // 查找Mod列表部分
            int modListStart = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("-- Loaded Mods --") || 
                    lines[i].Contains("Loaded coremods") ||
                    lines[i].Contains("Loading X mods"))
                {
                    modListStart = i;
                    break;
                }
            }

            if (modListStart == -1) return;

            // 解析Mod列表
            for (int i = modListStart + 1; i < lines.Length && i < modListStart + 200; i++)
            {
                var line = lines[i];
                
                // 检查是否到达下一个部分
                if (line.StartsWith("-- ") || line.StartsWith("===="))
                    break;

                // Forge格式: | ID | Version | Source |
                var forgeMatch = Regex.Match(line, @"^\|\s*([^|]+)\s*\|\s*([^|]+)\s*\|\s*([^|]+)\s*\|$");
                if (forgeMatch.Success)
                {
                    info.LoadedMods.Add(new ModInfo
                    {
                        Id = forgeMatch.Groups[1].Value.Trim(),
                        Version = forgeMatch.Groups[2].Value.Trim(),
                        FileName = forgeMatch.Groups[3].Value.Trim()
                    });
                    continue;
                }

                // Fabric格式: - modid version
                var fabricMatch = Regex.Match(line, @"^-\s+(\S+)\s+(\S+)");
                if (fabricMatch.Success)
                {
                    info.LoadedMods.Add(new ModInfo
                    {
                        Id = fabricMatch.Groups[1].Value,
                        Version = fabricMatch.Groups[2].Value
                    });
                    continue;
                }

                // 简单格式: modid-version.jar
                var simpleMatch = Regex.Match(line, @"(\S+)-(\d[\d.]+.*)\.jar", RegexOptions.IgnoreCase);
                if (simpleMatch.Success)
                {
                    info.LoadedMods.Add(new ModInfo
                    {
                        Id = simpleMatch.Groups[1].Value,
                        Version = simpleMatch.Groups[2].Value
                    });
                }
            }
        }

        /// <summary>
        /// 提取异常堆栈
        /// </summary>
        private void ExtractStackTrace(string[] lines, CrashReportInfo info)
        {
            info.StackTrace = new List<string>();

            // 查找异常描述
            int descriptionStart = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("Description:") || 
                    lines[i].Contains("Exception:") ||
                    lines[i].StartsWith("java.lang."))
                {
                    descriptionStart = i;
                    break;
                }
            }

            if (descriptionStart == -1) return;

            // 提取堆栈（通常以 "at " 开头的行）
            for (int i = descriptionStart; i < lines.Length && i < descriptionStart + 100; i++)
            {
                var line = lines[i].Trim();
                
                // 遇到空行或分隔符停止
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("===="))
                    break;

                // 包含异常信息的行
                if (line.StartsWith("java.lang.") || 
                    line.StartsWith("at ") ||
                    line.StartsWith("Caused by:") ||
                    line.Contains("Exception:") ||
                    line.Contains("Error:"))
                {
                    info.StackTrace.Add(line);
                }
            }

            // 如果没有找到，尝试从其他部分提取
            if (info.StackTrace.Count == 0)
            {
                var stackLines = lines.Where(l => 
                    l.TrimStart().StartsWith("at ") ||
                    l.Contains("Exception in thread"));
                info.StackTrace.AddRange(stackLines.Take(50));
            }
        }

        /// <summary>
        /// 提取日志摘录
        /// </summary>
        private void ExtractLogExcerpt(string[] lines, CrashReportInfo info)
        {
            var excerptLines = new List<string>();
            
            // 获取前100行，但跳过纯分隔符行
            for (int i = 0; i < Math.Min(lines.Length, 100); i++)
            {
                var line = lines[i];
                if (!line.All(c => c == '-' || c == '=' || c == '#'))
                {
                    excerptLines.Add(line);
                }
            }

            info.RawLogExcerpt = string.Join(Environment.NewLine, excerptLines);
        }
    }

    /// <summary>
    /// 崩溃报告信息
    /// </summary>
    public class CrashReportInfo
    {
        public string FilePath { get; set; } = string.Empty;
        public DateTime AnalysisTime { get; set; }
        public DateTime CrashTime { get; set; }
        public string MinecraftVersion { get; set; } = string.Empty;
        public string ModLoader { get; set; } = string.Empty;
        public string ModLoaderVersion { get; set; } = string.Empty;
        public List<ModInfo> LoadedMods { get; set; } = new();
        public List<string> StackTrace { get; set; } = new();
        public string RawLogExcerpt { get; set; } = string.Empty;
    }
}
