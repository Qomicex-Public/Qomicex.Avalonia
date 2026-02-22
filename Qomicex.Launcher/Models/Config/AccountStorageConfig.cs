using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;

namespace Qomicex.Launcher.Models.Config
{
    public class AccountStorageConfig
    {
        public List<AccountData> Accounts { get; set; } = new();
        public string? MicrosoftClientId { get; set; }
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
    }

    public class AccountData
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Uuid { get; set; } = string.Empty;
        public int AccountType { get; set; }
        public int Status { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime? TokenExpiresAt { get; set; }
        public string? AuthServerUrl { get; set; }
        public string? AuthServerName { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsSelected { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastUsedAt { get; set; }
        public string? Notes { get; set; }
        public string? LoginMethod { get; set; }

        public static AccountData FromModel(AccountModel model)
        {
            return new AccountData
            {
                Id = model.Id,
                Username = model.Username,
                Uuid = model.Uuid,
                AccountType = (int)model.AccountType,
                Status = (int)model.Status,
                AccessToken = model.AccessToken,
                RefreshToken = model.RefreshToken,
                Token = model.Token,
                TokenExpiresAt = model.TokenExpiresAt,
                AuthServerUrl = model.AuthServerUrl,
                AuthServerName = model.AuthServerName,
                AvatarUrl = model.AvatarUrl,
                IsSelected = model.IsSelected,
                CreatedAt = model.CreatedAt,
                LastUsedAt = model.LastUsedAt,
                Notes = model.Notes,
                LoginMethod = model.LoginMethod
            };
        }

        public AccountModel ToModel()
        {
            return new AccountModel
            {
                Id = Id,
                Username = Username,
                Uuid = Uuid,
                AccountType = (AccountType)AccountType,
                Status = (AccountStatus)Status,
                AccessToken = AccessToken,
                RefreshToken = RefreshToken,
                Token = Token,
                TokenExpiresAt = TokenExpiresAt,
                AuthServerUrl = AuthServerUrl,
                AuthServerName = AuthServerName,
                AvatarUrl = AvatarUrl,
                IsSelected = IsSelected,
                CreatedAt = CreatedAt,
                LastUsedAt = LastUsedAt,
                Notes = Notes,
                LoginMethod = LoginMethod ?? "Legacy"
            };
        }
    }
}
