using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

#if WINDOWS
using System.Management; // Windows 下需要引用 System.Management
#endif

namespace Qomicex.Launcher.Helpers
{
    public class CryptHelper
    {
        private static string? _cachedMachineCode;

        public static string GetMachineCode()
        {
            if (!string.IsNullOrEmpty(_cachedMachineCode))
                return _cachedMachineCode;

            string cpuInfo = GetCpuInfo();
            string boardInfo = GetMotherboardSerial();
            string macAddress = GetMacAddress();

            string combinedInfo = $"{cpuInfo}-{boardInfo}-{macAddress}";

            // 使用 SHA256 生成稳定机器码
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combinedInfo));
                _cachedMachineCode = BitConverter.ToString(hashBytes).Replace("-", "");
                return _cachedMachineCode;
            }
        }

        private static string GetCpuInfo()
        {
#if WINDOWS
            try
            {
                using (var searcher = new ManagementObjectSearcher("select ProcessorId from Win32_Processor"))
                {
                    foreach (var item in searcher.Get())
                    {
                        return item["ProcessorId"]?.ToString() ?? "UnknownCPU";
                    }
                }
            }
            catch { return "UnknownCPU"; }
            return "UnknownCPU";
#else
            try
            {
                // Linux/macOS: 尝试多种方式获取CPU信息
                // 方式1: 读取 /proc/cpuinfo 的 Serial 或 Processor ID
                if (System.IO.File.Exists("/proc/cpuinfo"))
                {
                    string cpuInfo = System.IO.File.ReadAllText("/proc/cpuinfo");

                    // 尝试多种CPU标识格式
                    var serialLine = cpuInfo.Split('\n').FirstOrDefault(l => l.StartsWith("Serial", StringComparison.OrdinalIgnoreCase));
                    if (serialLine != null)
                    {
                        var parts = serialLine.Split(':');
                        if (parts.Length > 1)
                            return parts[1].Trim();
                    }

                    // 尝试CPU Machine ID
                    var procLine = cpuInfo.Split('\n').FirstOrDefault(l => l.StartsWith("Processor", StringComparison.OrdinalIgnoreCase));
                    if (procLine != null)
                    {
                        var parts = procLine.Split(':');
                        if (parts.Length > 1)
                            return parts[1].Trim();
                    }
                }

                // 方式2: 使用 /etc/machine-id (systemd系统)
                if (System.IO.File.Exists("/etc/machine-id"))
                {
                    return System.IO.File.ReadAllText("/etc/machine-id").Trim();
                }

                // 方式3: 使用 /var/lib/dbus/machine-id
                if (System.IO.File.Exists("/var/lib/dbus/machine-id"))
                {
                    return System.IO.File.ReadAllText("/var/lib/dbus/machine-id").Trim();
                }

                return "UnknownCPU";
            }
            catch (Exception ex)
            {
                // 记录错误但不中断程序
                System.Diagnostics.Debug.WriteLine($"GetCpuInfo error: {ex.Message}");
                return "UnknownCPU";
            }
#endif
        }

        private static string GetMotherboardSerial()
        {
#if WINDOWS
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                {
                    foreach (var item in searcher.Get())
                    {
                        return item["SerialNumber"]?.ToString() ?? "UnknownBoard";
                    }
                }
            }
            catch { return "UnknownBoard"; }
            return "UnknownBoard";
#else
            try
            {
                // Linux: 尝试多种方式获取主板信息
                // 方式1: /sys/class/dmi/id/board_serial
                if (System.IO.File.Exists("/sys/class/dmi/id/board_serial"))
                {
                    string serial = System.IO.File.ReadAllText("/sys/class/dmi/id/board_serial").Trim();
                    if (!string.IsNullOrEmpty(serial) && serial != "Not Available" && serial != "None")
                        return serial;
                }

                // 方式2: /sys/class/dmi/id/product_uuid
                if (System.IO.File.Exists("/sys/class/dmi/id/product_uuid"))
                {
                    string uuid = System.IO.File.ReadAllText("/sys/class/dmi/id/product_uuid").Trim();
                    if (!string.IsNullOrEmpty(uuid))
                        return uuid;
                }

                // 方式3: 使用 /etc/machine-id 作为备用
                if (System.IO.File.Exists("/etc/machine-id"))
                {
                    return System.IO.File.ReadAllText("/etc/machine-id").Trim();
                }

                // 方式4: /var/lib/dbus/machine-id
                if (System.IO.File.Exists("/var/lib/dbus/machine-id"))
                {
                    return System.IO.File.ReadAllText("/var/lib/dbus/machine-id").Trim();
                }

                return "UnknownBoard";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetMotherboardSerial error: {ex.Message}");
                return "UnknownBoard";
            }
#endif
        }

        private static string GetMacAddress()
        {
            try
            {
                var nic = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                return nic?.GetPhysicalAddress().ToString() ?? "UnknownMAC";
            }
            catch { return "UnknownMAC"; }
        }

        private static byte[] DeriveKey(string machineCode, byte[] salt, int keySize = 32)
        {
            // 使用 .NET 8+ 推荐的 PBKDF2 静态方法
            return Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(machineCode),
                salt: salt,
                iterations: 100000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: keySize);
        }

        public static byte[] Encrypt(string plainText, byte[] salt, out byte[] iv)
        {
            byte[] key = DeriveKey(GetMachineCode(), salt);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.GenerateIV();
                iv = aes.IV;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                    return ms.ToArray();
                }
            }
        }

        public static string Decrypt(byte[] cipherText, byte[] salt, byte[] iv)
        {
            byte[] key = DeriveKey(GetMachineCode(), salt);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(cipherText))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        #region HMAC认证机制

        /// <summary>
        /// 使用HMAC-SHA512进行认证的加密
        /// </summary>
        public static byte[] EncryptWithHmac(string plainText, byte[] salt, out byte[] iv, out byte[] hmac)
        {
            byte[] cipherText = Encrypt(plainText, salt, out iv);

            // 使用派生密钥计算HMAC
            byte[] key = DeriveKey(GetMachineCode(), salt, 64); // 64字节用于HMAC-SHA512
            using (var hmacSha512 = new HMACSHA512(key))
            {
                hmac = hmacSha512.ComputeHash(cipherText);
            }

            return cipherText;
        }

        /// <summary>
        /// 验证HMAC并解密
        /// </summary>
        public static string DecryptWithHmac(byte[] cipherText, byte[] salt, byte[] iv, byte[] hmac)
        {
            // 验证HMAC
            byte[] key = DeriveKey(GetMachineCode(), salt, 64);
            using (var hmacSha512 = new HMACSHA512(key))
            {
                byte[] computedHmac = hmacSha512.ComputeHash(cipherText);
                if (!computedHmac.SequenceEqual(hmac))
                {
                    throw new CryptographicException("数据完整性验证失败，数据可能已被篡改。");
                }
            }

            return Decrypt(cipherText, salt, iv);
        }

        #endregion

        #region 便捷的字符串加密接口

        /// <summary>
        /// 将字符串加密并返回Base64编码的结果（包含HMAC认证）
        /// </summary>
        /// <param name="plainText">要加密的明文</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>Base64编码的加密数据</returns>
        public static string EncryptToBase64(string plainText, string? password = null)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] iv;
            byte[] cipherText = Encrypt(plainText, salt, out iv);
            byte[] hmac;

            // 计算HMAC
            string machineCode = password ?? GetMachineCode();
            byte[] key = DeriveKey(machineCode, salt, 64);
            using (var hmacSha512 = new HMACSHA512(key))
            {
                hmac = hmacSha512.ComputeHash(cipherText);
            }

            // 组合: salt(16) + iv(16) + hmac(64) + ciphertext
            byte[] result = new byte[16 + 16 + 64 + cipherText.Length];
            Buffer.BlockCopy(salt, 0, result, 0, 16);
            Buffer.BlockCopy(iv, 0, result, 16, 16);
            Buffer.BlockCopy(hmac, 0, result, 32, 64);
            Buffer.BlockCopy(cipherText, 0, result, 96, cipherText.Length);

            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 解密Base64编码的加密数据
        /// </summary>
        /// <param name="cipherTextBase64">Base64编码的加密数据</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>解密后的明文</returns>
        public static string DecryptFromBase64(string cipherTextBase64, string? password = null)
        {
            byte[] data = Convert.FromBase64String(cipherTextBase64);

            if (data.Length < 96)
                throw new ArgumentException("无效的加密数据。");

            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            byte[] hmac = new byte[64];
            byte[] cipherText = new byte[data.Length - 96];

            Buffer.BlockCopy(data, 0, salt, 0, 16);
            Buffer.BlockCopy(data, 16, iv, 0, 16);
            Buffer.BlockCopy(data, 32, hmac, 0, 64);
            Buffer.BlockCopy(data, 96, cipherText, 0, cipherText.Length);

            // 验证HMAC
            string machineCode = password ?? GetMachineCode();
            byte[] key = DeriveKey(machineCode, salt, 64);
            using (var hmacSha512 = new HMACSHA512(key))
            {
                byte[] computedHmac = hmacSha512.ComputeHash(cipherText);
                if (!computedHmac.SequenceEqual(hmac))
                {
                    throw new CryptographicException("数据完整性验证失败，数据可能已被篡改。");
                }
            }

            return Decrypt(cipherText, salt, iv);
        }

        #endregion
    }
}
