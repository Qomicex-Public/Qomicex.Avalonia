using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.LogAnalysis;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.ViewModels;
using System;
using System.Diagnostics;
using System.Linq;
using Ursa.Controls;

namespace Qomicex.Launcher.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();

        //Modrinth整合包
        //var mpHelper = new ModpackHelper(@"K:\Deskep\Temp\publish\Fabulously.Optimized-v12.0.2.mrpack");
        //var info = mpHelper.GetModpackInfo();
        //CurseForge整合包
        //mpHelper = new ModpackHelper(@"K:\Deskep\Temp\publish\Boosted FPS Fabric-1.21.11-1.6.7.zip");
        //info = mpHelper.GetModpackInfo();

        Debug.WriteLine($"Machine Code:{CryptHelper.GetMachineCode()}");
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var analyzer = new MinecraftLogAnalyzer();
        var result = await analyzer.AnalyzeAsync(@"E:\App\Mc\.minecraft\versions\Fabulously Optimized\crash-reports\crash-2026-02-10_21.14.19-client.txt");

        // 检查分析结果是否成功
        if (result.IsSuccess)
        {
            PrintResult(result.Value);  // 传递实际的 LogAnalysisResult
        }
        else
        {
            Debug.WriteLine($"日志分析失败: {result.Error.Message}");
        }
    }

    // 将 PrintResult 修改为使用 Debug.WriteLine，并优化为更专业的表格输出
    private static void PrintResult(LogAnalysisResult result)
    {
        Debug.WriteLine("=== 日志分析结果 ===");
        Debug.WriteLine(new string('=', 60));

        // 基本信息表格
        Debug.WriteLine("基本信息:");
        Debug.WriteLine($"{"Minecraft版本",-20} {"Mod加载器",-15} {"加载Mod数",-10}");
        Debug.WriteLine(new string('-', 60));
        Debug.WriteLine($"{result.MinecraftVersion,-20} {result.ModLoader,-15} {result.LoadedMods.Count,-10}");
        Debug.WriteLine(new string('-', 60));

        Debug.WriteLine($"检测到问题: {result.Issues.Count}个");

        if (result.Issues.Count > 0)
        {
            // 问题严重度统计
            var criticalCount = result.Issues.Count(i => i.Severity == IssueSeverity.Critical);
            var errorCount = result.Issues.Count(i => i.Severity == IssueSeverity.Error);
            var warningCount = result.Issues.Count(i => i.Severity == IssueSeverity.Warning);

            if (criticalCount > 0) Debug.WriteLine($"严重问题: {criticalCount}个");
            if (errorCount > 0) Debug.WriteLine($"错误: {errorCount}个");
            if (warningCount > 0) Debug.WriteLine($"警告: {warningCount}个");

            // 问题详情表格
            Debug.WriteLine("\n问题详情:");
            Debug.WriteLine($"{"ID",-4} {"严重度",-12} {"名称",-30} {"模式ID",-15} {"首要解决方案"}");
            Debug.WriteLine(new string('-', 80));

            int index = 1;
            foreach (var issue in result.Issues)
            {
                var capturedInfo = issue.CapturedGroups.Count > 0
                    ? $"[{string.Join(", ", issue.CapturedGroups.Select(kv => $"{kv.Key}={kv.Value}"))}]"
                    : "";

                var issuePrimarySolution = issue.Solutions.OrderBy(s => s.Priority).FirstOrDefault()?.Description ?? "无建议";

                Debug.WriteLine($"{index,-3} {issue.Severity,-11} {issue.Name,-29} {issue.PatternId,-14} {issuePrimarySolution}");
                index++;
            }
        }

        // 首要建议（高亮）
        var primarySolution = MinecraftLogAnalyzer.GetPrimarySolution(result);
        if (primarySolution != null)
        {
            Debug.WriteLine(new string('=', 60));
            Debug.WriteLine($"🚀 首要建议: {primarySolution.Description}");
        }

        // 摘要（紧凑输出）
        Debug.WriteLine($"\n📋 分析摘要: {MinecraftLogAnalyzer.GenerateSummary(result)}");
        Debug.WriteLine(new string('=', 60));
    }

}