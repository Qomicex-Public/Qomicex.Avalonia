using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Core.Modules.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Qomicex.Launcher.Models
{
    public enum AccountType
    {
        Offline,
        Microsoft,
        External
    }

    public enum AccountStatus
    {
        Unverified,
        Verified,
        Expired,
        Failed
    }

    public partial class AccountModel : ObservableObject
    {
        [ObservableProperty]
        private Guid _id;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _uuid = string.Empty;

        [ObservableProperty]
        private AccountType _accountType;

        [ObservableProperty]
        private AccountStatus _status;

        [ObservableProperty]
        private string _accessToken = string.Empty;

        [ObservableProperty]
        private string _refreshToken = string.Empty;

        [ObservableProperty]
        private string _token = string.Empty;

        [ObservableProperty]
        private DateTime? _tokenExpiresAt;

        [ObservableProperty]
        private string _loginMethod = "Legacy";

        [ObservableProperty]
        private string? _authServerUrl;

        [ObservableProperty]
        private string? _authServerName;

        [ObservableProperty]
        private string? _avatarUrl;

        [ObservableProperty]
        private Bitmap? _avatar;

        [ObservableProperty]
        private string? _skinUrl;

        [ObservableProperty]
        private bool _isSelected;

        [ObservableProperty]
        private DateTime _createdAt;

        [ObservableProperty]
        private DateTime? _lastUsedAt;

        [ObservableProperty]
        private string? _notes;

        public ObservableCollection<CharacterProfile> Characters { get; } = [];

        public static AccountModel CreateOfflineAccount(string username)
        {
            var uuid = AccountHelper.NameToUuid(username);
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = username,
                Uuid = uuid,
                AccountType = AccountType.Offline,
                Status = AccountStatus.Unverified,
                LoginMethod = "Legacy",
                CreatedAt = DateTime.Now,
                Characters = { new CharacterProfile { Name = username, Uuid = uuid } }
            };
        }

        public string DisplayName => Username;

        public string AccountTypeText => AccountType switch
        {
            AccountType.Offline => "离线账号",
            AccountType.Microsoft => "微软账号",
            AccountType.External => $"外置账号 ({AuthServerName ?? "未知服务器"})",
            _ => "未知类型"
        };

        public string StatusText => Status switch
        {
            AccountStatus.Unverified => "离线",
            AccountStatus.Verified => "已验证",
            AccountStatus.Expired => "令牌过期",
            AccountStatus.Failed => "验证失败",
            _ => "未知"
        };

        public string StatusColor => Status switch
        {
            AccountStatus.Verified => "#4CAF50",
            AccountStatus.Unverified => "#9E9E9E",
            AccountStatus.Expired => "#FF9800",
            AccountStatus.Failed => "#F44336",
            _ => "#9E9E9E"
        };

        public bool HasMultipleCharacters => Characters.Count > 1;
    }

    public partial class CharacterProfile : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _uuid = string.Empty;

        [ObservableProperty]
        private Bitmap? _avatar;

        [ObservableProperty]
        private string? _skinUrl;
    }
}
