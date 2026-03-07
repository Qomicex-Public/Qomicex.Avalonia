using System;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 固定实例变更消息
    /// </summary>
    public class PinnedInstanceChangedMessage
    {
        public string? PinnedInstanceId { get; }

        public PinnedInstanceChangedMessage(string? pinnedInstanceId)
        {
            PinnedInstanceId = pinnedInstanceId;
        }
    }

    /// <summary>
    /// 启动实例消息
    /// </summary>
    public class LaunchInstanceMessage
    {
        public string InstanceId { get; }

        public LaunchInstanceMessage(string instanceId)
        {
            InstanceId = instanceId;
        }
    }

    /// <summary>
    /// 实例停止消息（用于刷新主页数据）
    /// </summary>
    public class InstanceStoppedMessage
    {
        public string InstanceId { get; }
        public double PlayTimeSeconds { get; }

        public InstanceStoppedMessage(string instanceId, double playTimeSeconds)
        {
            InstanceId = instanceId;
            PlayTimeSeconds = playTimeSeconds;
        }
    }

    /// <summary>
    /// 简单的事件总线服务
    /// </summary>
    public class EventBus
    {
        private static EventBus? _instance;
        public static EventBus Instance => _instance ??= new EventBus();

        public event Action<PinnedInstanceChangedMessage>? PinnedInstanceChanged;
        public event Action<LaunchInstanceMessage>? LaunchInstance;
        public event Action<InstanceStoppedMessage>? InstanceStopped;

        public void PublishPinnedInstanceChanged(string? pinnedInstanceId)
        {
            PinnedInstanceChanged?.Invoke(new PinnedInstanceChangedMessage(pinnedInstanceId));
        }

        public void PublishLaunchInstance(string instanceId)
        {
            LaunchInstance?.Invoke(new LaunchInstanceMessage(instanceId));
        }

        public void PublishInstanceStopped(string instanceId, double playTimeSeconds)
        {
            InstanceStopped?.Invoke(new InstanceStoppedMessage(instanceId, playTimeSeconds));
        }

        public void SubscribeToPinnedInstanceChanged(Action<PinnedInstanceChangedMessage> handler)
        {
            PinnedInstanceChanged += handler;
        }

        public void UnsubscribeFromPinnedInstanceChanged(Action<PinnedInstanceChangedMessage> handler)
        {
            PinnedInstanceChanged -= handler;
        }

        public void SubscribeToLaunchInstance(Action<LaunchInstanceMessage> handler)
        {
            LaunchInstance += handler;
        }

        public void UnsubscribeFromLaunchInstance(Action<LaunchInstanceMessage> handler)
        {
            LaunchInstance -= handler;
        }

        public void SubscribeToInstanceStopped(Action<InstanceStoppedMessage> handler)
        {
            InstanceStopped += handler;
        }

        public void UnsubscribeFromInstanceStopped(Action<InstanceStoppedMessage> handler)
        {
            InstanceStopped -= handler;
        }
    }
}
