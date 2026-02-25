using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Launcher.Models
{
    public class VersionItem
    {
        public string Id { get; init; } = "";
        public string Type { get; init; } = ""; // 内部原始值 (release/snapshot)
        public string DisplayType { get; init; } = ""; // UI 显示值 (正式版/快照)
        public string Date { get; init; } = "";
        public bool IsAprilFools { get; init; } = false;
    }
}
