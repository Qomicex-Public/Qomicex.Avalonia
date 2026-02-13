using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 账号管理服务
    /// 负责账号的存储、加载和管理
    /// </summary>
    public partial class AccountService : ObservableObject
    {
        private readonly string _accountsFilePath;
        private readonly ObservableCollection<AccountModel> _accounts;

        /// <summary>
        /// 所有账号集合
        /// </summary>
        public ObservableCollection<AccountModel> Accounts => _accounts;

        /// <summary>
        /// 当前选中的账号
        /// </summary>
        [ObservableProperty]
        private AccountModel? _selectedAccount;

        /// <summary>
        /// 账号数量
        /// </summary>
        public int AccountCount => _accounts.Count;

        /// <summary>
        /// 服务实例 (单例)
        /// </summary>
        public static AccountService Instance { get; private set; } = null!;

        public AccountService()
        {
            Instance = this;
            _accounts = new ObservableCollection<AccountModel>();

            // 设置账号文件存储路径
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var launcherPath = Path.Combine(appDataPath, "MinecraftLauncher");
            Directory.CreateDirectory(launcherPath);
            _accountsFilePath = Path.Combine(launcherPath, "accounts.json");

            // 加载已保存的账号
            LoadAccounts();
        }

        /// <summary>
        /// 添加新账号
        /// </summary>
        /// <param name="account">要添加的账号</param>
        /// <returns>是否添加成功</returns>
        public bool AddAccount(AccountModel account)
        {
            if (string.IsNullOrWhiteSpace(account.Username))
            {
                return false;
            }

            // 检查用户名是否已存在
            if (_accounts.Any(a => a.Username.Equals(account.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            // 如果是第一个账号，自动选中
            if (_accounts.Count == 0)
            {
                account.IsSelected = true;
                SelectedAccount = account;
            }

            _accounts.Add(account);
            SaveAccounts();
            OnPropertyChanged(nameof(AccountCount));

            return true;
        }

        /// <summary>
        /// 移除账号
        /// </summary>
        /// <param name="account">要移除的账号</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveAccount(AccountModel account)
        {
            if (account == null)
            {
                return false;
            }

            var wasSelected = account.IsSelected;
            var removed = _accounts.Remove(account);

            if (removed)
            {
                // 如果移除的是当前选中账号，选择第一个账号
                if (wasSelected && _accounts.Count > 0)
                {
                    SelectAccount(_accounts[0]);
                }
                else if (_accounts.Count == 0)
                {
                    SelectedAccount = null;
                }

                SaveAccounts();
                OnPropertyChanged(nameof(AccountCount));
            }

            return removed;
        }

        /// <summary>
        /// 选择账号
        /// </summary>
        /// <param name="account">要选择的账号</param>
        public void SelectAccount(AccountModel? account)
        {
            // 取消之前选中的账号
            foreach (var acc in _accounts)
            {
                acc.IsSelected = false;
            }

            // 选中新账号
            if (account != null)
            {
                account.IsSelected = true;
                account.LastUsedAt = DateTime.Now;
            }

            SelectedAccount = account;
            SaveAccounts();
        }

        /// <summary>
        /// 更新账号信息
        /// </summary>
        /// <param name="account">要更新的账号</param>
        public void UpdateAccount(AccountModel account)
        {
            account.LastUsedAt = DateTime.Now;
            SaveAccounts();
        }

        /// <summary>
        /// 根据ID获取账号
        /// </summary>
        /// <param name="id">账号ID</param>
        /// <returns>账号对象或null</returns>
        public AccountModel? GetAccountById(Guid id)
        {
            return _accounts.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// 根据用户名获取账号
        /// </summary>
        /// <param name="username">用户名</param>
        /// <returns>账号对象或null</returns>
        public AccountModel? GetAccountByUsername(string username)
        {
            return _accounts.FirstOrDefault(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 验证账号 (刷新令牌)
        /// </summary>
        /// <param name="account">要验证的账号</param>
        /// <returns>验证是否成功</returns>
        public async Task<bool> RefreshAccountAsync(AccountModel account)
        {
            try
            {
                switch (account.AccountType)
                {
                    case AccountType.Microsoft:
                        // TODO: 实现微软账号刷新逻辑
                        await Task.Delay(100); // 模拟网络请求
                        return true;

                    case AccountType.External:
                        // TODO: 实现外置验证刷新逻辑
                        await Task.Delay(100);
                        return true;

                    case AccountType.Offline:
                    default:
                        // 离线账号无需刷新
                        return true;
                }
            }
            catch
            {
                account.Status = AccountStatus.Failed;
                return false;
            }
        }

        /// <summary>
        /// 保存账号到文件
        /// </summary>
        private void SaveAccounts()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(_accounts, options);
                File.WriteAllText(_accountsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存账号失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从文件加载账号
        /// </summary>
        private void LoadAccounts()
        {
            try
            {
                if (!File.Exists(_accountsFilePath))
                {
                    return;
                }

                var json = File.ReadAllText(_accountsFilePath);
                var accounts = JsonSerializer.Deserialize<List<AccountModel>>(json);

                if (accounts != null)
                {
                    _accounts.Clear();
                    foreach (var account in accounts)
                    {
                        _accounts.Add(account);

                        // 恢复选中状态
                        if (account.IsSelected)
                        {
                            SelectedAccount = account;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载账号失败: {ex.Message}");
            }

            OnPropertyChanged(nameof(AccountCount));
        }

        /// <summary>
        /// 导出账号列表
        /// </summary>
        /// <param name="filePath">导出文件路径</param>
        public void ExportAccounts(string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(_accounts, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"导出账号失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 导入账号列表
        /// </summary>
        /// <param name="filePath">导入文件路径</param>
        /// <returns>导入的账号数量</returns>
        public int ImportAccounts(string filePath)
        {
            try
            {
                var json = File.ReadAllText(filePath);
                var accounts = JsonSerializer.Deserialize<List<AccountModel>>(json);

                if (accounts == null)
                {
                    return 0;
                }

                var importedCount = 0;
                foreach (var account in accounts)
                {
                    // 跳过已存在的账号
                    if (_accounts.Any(a => a.Username.Equals(account.Username, StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    account.Id = Guid.NewGuid(); // 生成新ID避免冲突
                    _accounts.Add(account);
                    importedCount++;
                }

                if (importedCount > 0)
                {
                    SaveAccounts();
                    OnPropertyChanged(nameof(AccountCount));
                }

                return importedCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"导入账号失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清空所有账号
        /// </summary>
        public void ClearAllAccounts()
        {
            _accounts.Clear();
            SelectedAccount = null;
            SaveAccounts();
            OnPropertyChanged(nameof(AccountCount));
        }
    }
}
