using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Core.Modules.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 账号类型枚举
    /// </summary>
    public enum AccountType
    {
        /// <summary>
        /// 离线账号
        /// </summary>
        Offline,

        /// <summary>
        /// 微软账号
        /// </summary>
        Microsoft,

        /// <summary>
        /// 外置验证账号 (如Authlib-Injector)
        /// </summary>
        External
    }

    /// <summary>
    /// 账号状态枚举
    /// </summary>
    public enum AccountStatus
    {
        /// <summary>
        /// 未验证/离线
        /// </summary>
        Unverified,

        /// <summary>
        /// 已验证/在线
        /// </summary>
        Verified,

        /// <summary>
        /// 令牌已过期
        /// </summary>
        Expired,

        /// <summary>
        /// 验证失败
        /// </summary>
        Failed
    }

    /// <summary>
    /// 账号数据模型
    /// </summary>
    public partial class AccountModel : ObservableObject
    {
        /// <summary>
        /// 账号唯一标识符
        /// </summary>
        [ObservableProperty]
        private Guid _id;

        /// <summary>
        /// 玩家用户名
        /// </summary>
        [ObservableProperty]
        private string _username = string.Empty;

        /// <summary>
        /// 玩家UUID
        /// </summary>
        [ObservableProperty]
        private string _uuid = string.Empty;

        /// <summary>
        /// 账号类型
        /// </summary>
        [ObservableProperty]
        private AccountType _accountType;

        /// <summary>
        /// 账号状态
        /// </summary>
        [ObservableProperty]
        private AccountStatus _status;

        /// <summary>
        /// 访问令牌 (用于微软/外置账号)
        /// </summary>
        [ObservableProperty]
        private string _accessToken = string.Empty;

        /// <summary>
        /// 刷新令牌
        /// </summary>
        [ObservableProperty]
        private string _refreshToken = string.Empty;

        /// <summary>
        /// 令牌过期时间
        /// </summary>
        [ObservableProperty]
        private DateTime? _tokenExpiresAt;

        /// <summary>
        /// 外置验证服务器URL (仅外置账号使用)
        /// </summary>
        [ObservableProperty]
        private string? _authServerUrl;

        /// <summary>
        /// 外置验证服务器名称
        /// </summary>
        [ObservableProperty]
        private string? _authServerName;

        /// <summary>
        /// 玩家头像URL
        /// </summary>
        [ObservableProperty]
        private string? _avatarUrl;

        /// <summary>
        /// 是否为当前选中的账号
        /// </summary>
        [ObservableProperty]
        private bool _isSelected;

        /// <summary>
        /// 账号添加时间
        /// </summary>
        [ObservableProperty]
        private DateTime _createdAt;

        /// <summary>
        /// 最后使用时间
        /// </summary>
        [ObservableProperty]
        private DateTime? _lastUsedAt;

        /// <summary>
        /// 备注信息
        /// </summary>
        [ObservableProperty]
        private string? _notes;

        /// <summary>
        /// 创建新的离线账号
        /// </summary>
        public static AccountModel CreateOfflineAccount(string username)
        {
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = username,
                Uuid = AccountHelper.NameToUuid(username),
                AccountType = AccountType.Offline,
                Status = AccountStatus.Unverified,
                CreatedAt = DateTime.Now
            };
        }

        /// <summary>
        /// 获取账号显示名称
        /// </summary>
        public string DisplayName => Username;

        /// <summary>
        /// 获取账号类型显示文本
        /// </summary>
        public string AccountTypeText => AccountType switch
        {
            AccountType.Offline => "离线账号",
            AccountType.Microsoft => "微软账号",
            AccountType.External => $"外置账号 ({AuthServerName ?? "未知服务器"})",
            _ => "未知类型"
        };

        /// <summary>
        /// 获取账号状态显示文本
        /// </summary>
        public string StatusText => Status switch
        {
            AccountStatus.Unverified => "离线",
            AccountStatus.Verified => "已验证",
            AccountStatus.Expired => "令牌过期",
            AccountStatus.Failed => "验证失败",
            _ => "未知"
        };

        /// <summary>
        /// 获取账号状态颜色
        /// </summary>
        public string StatusColor => Status switch
        {
            AccountStatus.Verified => "#4CAF50",
            AccountStatus.Unverified => "#9E9E9E",
            AccountStatus.Expired => "#FF9800",
            AccountStatus.Failed => "#F44336",
            _ => "#9E9E9E"
        };
    }
}

