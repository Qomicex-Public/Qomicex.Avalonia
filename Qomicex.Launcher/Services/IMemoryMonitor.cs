namespace Qomicex.Launcher.Services
{
    public interface IMemoryMonitor
    {
        double GetTotalPhysicalMemory();
        double GetUsedMemory();
    }
}