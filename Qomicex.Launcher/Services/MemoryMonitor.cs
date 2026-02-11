using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Qomicex.Launcher.Services
{
    public class MemoryMonitor : IMemoryMonitor
    {
        public double GetTotalPhysicalMemory()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return GetTotalMemoryWindows();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    return GetLinuxTotalMemory();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    return GetMacOsTotalMemory();
                }
            }
            catch
            {
                return 8192;
            }
            return 8192;
        }

        public double GetUsedMemory()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return GetUsedMemoryWindows();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    return GetLinuxUsedMemory();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    return GetMacOsUsedMemory();
                }
            }
            catch
            {
                return 6144;
            }
            return 6144;
        }

        private double GetTotalMemoryWindows()
        {
            var memInfo = new MemoryStatusEx();
            if (GlobalMemoryStatusEx(ref memInfo))
            {
                return (double)memInfo.ullTotalPhys / (1024.0 * 1024.0);
            }
            return 8192;
        }

        private double GetUsedMemoryWindows()
        {
            var memInfo = new MemoryStatusEx();
            if (GlobalMemoryStatusEx(ref memInfo))
            {
                return (double)(memInfo.ullTotalPhys - memInfo.ullAvailPhys) / (1024.0 * 1024.0);
            }
            return 6144;
        }

        private double GetLinuxTotalMemory()
        {
            try
            {
                var output = ExecuteCommand("free", "-b");
                var lines = output.Split('\n');
                foreach (var line in lines)
                {
                    if (line.StartsWith("Mem:"))
                    {
                        var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            return (double)long.Parse(parts[1]) / (1024.0 * 1024.0);
                        }
                    }
                }
            }
            catch { }
            return 8192;
        }

        private double GetLinuxUsedMemory()
        {
            try
            {
                var output = ExecuteCommand("free", "-b");
                var lines = output.Split('\n');
                foreach (var line in lines)
                {
                    if (line.StartsWith("Mem:"))
                    {
                        var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 3)
                        {
                            return (double)long.Parse(parts[2]) / (1024.0 * 1024.0);
                        }
                    }
                }
            }
            catch { }
            return 6144;
        }

        private double GetMacOsTotalMemory()
        {
            try
            {
                var output = ExecuteCommand("sysctl", "-n hw.memsize");
                return (double)long.Parse(output.Trim()) / (1024.0 * 1024.0);
            }
            catch { }
            return 8192;
        }

        private double GetMacOsUsedMemory()
        {
            try
            {
                var output = ExecuteCommand("ps", "-c -o rss= | awk '{sum += $1} END {print sum}'");
                return (double)long.Parse(output.Trim()) / 1024.0;
            }
            catch { }
            return 6144;
        }

        private string ExecuteCommand(string command, string arguments)
        {
            using var process = new Process();
            process.StartInfo.FileName = command;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.CreateNoWindow = true;
            process.Start();
            process.WaitForExit();
            return process.StandardOutput.ReadToEnd();
        }

        [DllImport("kernel32.dll")]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatusEx
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
    }
}