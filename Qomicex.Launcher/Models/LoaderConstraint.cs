using System.Collections.Generic;

namespace Qomicex.Launcher.Models
{
    public enum LoaderType { Forge, Fabric, NeoForge, Quilt, LiteLoader, Optifine }

    public static class LoaderConstraint
    {
        // 互斥组定义：同一组内只能选一个
        public static readonly List<HashSet<LoaderType>> ExclusiveGroups =
        [
            new() { LoaderType.Forge, LoaderType.Fabric, LoaderType.NeoForge, LoaderType.Quilt }
        ];

        // 特殊兼容性字典 (谁禁止谁)
        public static readonly Dictionary<LoaderType, LoaderType[]> SpecialExclusions = new()
        {
            { LoaderType.Fabric, new[] { LoaderType.Optifine } },
            { LoaderType.Optifine, new[] { LoaderType.Fabric } }
        };

        // 版本支持检查
        public static bool IsVersionSupported(LoaderType type, string mcVersion)
        {
            if (string.IsNullOrEmpty(mcVersion)) return true;
            // 简化逻辑示例
            if (type == LoaderType.NeoForge) return IsAtLeast(mcVersion, "1.20.1");
            if (type == LoaderType.LiteLoader) return IsAtMost(mcVersion, "1.12.2");
            return true;
        }

        private static bool IsAtLeast(string v, string min) => string.Compare(v, min) >= 0;
        private static bool IsAtMost(string v, string max) => string.Compare(v, max) <= 0;
    }
}
