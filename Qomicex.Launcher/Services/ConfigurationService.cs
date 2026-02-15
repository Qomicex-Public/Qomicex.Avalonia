using Google.Protobuf;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Protos;
using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 配置服务实现
    /// 使用 Protobuf 格式存储配置，支持压缩和加密
    /// </summary>
    public class ConfigurationService : IConfigurationService
    {
        // 魔数: "QMCX" = 0x58434D51
        private const uint MagicNumber = 0x58434D51;
        private const int CurrentFormatVersion = 1;
        private const int FlagEncrypted = 0x01;
        private const int FlagCompressed = 0x02;

        private readonly string _configDirectory;

        public ConfigurationService()
        {
            _configDirectory = Path.Combine(".", "QML", "Config");
            Directory.CreateDirectory(_configDirectory);
        }

        /// <inheritdoc />
        public void Save<T>(T config, string key, bool encrypt = false, bool compress = false, string? password = null) where T : class
        {
            string filePath = GetConfigPath(key);
            SaveInternal(config, filePath, encrypt, compress, password);
        }

        /// <inheritdoc />
        public Task SaveAsync<T>(T config, string key, bool encrypt = false, bool compress = false, string? password = null) where T : class
        {
            return Task.Run(() => Save(config, key, encrypt, compress, password));
        }

        /// <inheritdoc />
        public T? Load<T>(string key, string? password = null) where T : class
        {
            string filePath = GetConfigPath(key);
            return LoadInternal<T>(filePath, password);
        }

        /// <inheritdoc />
        public Task<T?> LoadAsync<T>(string key, string? password = null) where T : class
        {
            return Task.Run(() => Load<T>(key, password));
        }

        /// <inheritdoc />
        public void Delete(string key)
        {
            string filePath = GetConfigPath(key);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        /// <inheritdoc />
        public Task DeleteAsync(string key)
        {
            return Task.Run(() => Delete(key));
        }

        /// <inheritdoc />
        public bool Exists(string key)
        {
            return File.Exists(GetConfigPath(key));
        }

        /// <inheritdoc />
        public string GetConfigPath(string key)
        {
            // 确保键名合法（去除非法字符）
            string safeKey = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_configDirectory, $"{safeKey}.qmcx");
        }

        private void SaveInternal<T>(T config, string filePath, bool encrypt, bool compress, string? password) where T : class
        {
            // 1. 序列化为 JSON
            byte[] jsonData = JsonSerializer.SerializeToUtf8Bytes(config, new JsonSerializerOptions
            {
                WriteIndented = false // Protobuf 不需要可读性，节省空间
            });

            // 2. 压缩（可选）
            if (compress)
            {
                jsonData = Compress(jsonData);
            }

            // 3. 加密（可选）
            byte[] payloadData;
            if (encrypt)
            {
                payloadData = Encrypt(jsonData, password);
            }
            else
            {
                payloadData = jsonData;
            }

            // 4. 创建配置头
            var header = new ConfigHeader
            {
                Version = CurrentFormatVersion,
                CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                ModifiedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                ConfigType = typeof(T).FullName ?? "Unknown"
            };

            // 5. 创建配置容器
            var container = new ConfigContainer
            {
                Data = ByteString.CopyFrom(payloadData)
            };

            // 6. 创建配置文件
            int flags = 0;
            if (encrypt) flags |= FlagEncrypted;
            if (compress) flags |= FlagCompressed;

            var configFile = new ConfigFile
            {
                Magic = MagicNumber,
                FormatVersion = CurrentFormatVersion,
                Flags = flags,
                Header = ByteString.CopyFrom(header.ToByteArray()),
                Payload = ByteString.CopyFrom(container.ToByteArray())
            };

            // 7. 写入文件
            byte[] fileData = configFile.ToByteArray();
            File.WriteAllBytes(filePath, fileData);
        }

        private T? LoadInternal<T>(string filePath, string? password) where T : class
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);

                // 1. 解析 ConfigFile
                var configFile = ConfigFile.Parser.ParseFrom(fileData);

                // 2. 验证魔数
                if (configFile.Magic != MagicNumber)
                {
                    throw new InvalidDataException("Invalid file format: Magic number mismatch.");
                }

                // 3. 检查版本
                if (configFile.FormatVersion != CurrentFormatVersion)
                {
                    throw new NotSupportedException($"Unsupported file format version: {configFile.FormatVersion}");
                }

                // 4. 解析标志
                bool isEncrypted = (configFile.Flags & FlagEncrypted) != 0;
                bool isCompressed = (configFile.Flags & FlagCompressed) != 0;

                // 5. 解析 ConfigContainer
                var container = ConfigContainer.Parser.ParseFrom(configFile.Payload);
                byte[] payloadData = container.Data.ToByteArray();

                // 6. 解密
                if (isEncrypted)
                {
                    payloadData = Decrypt(payloadData, password);
                }

                // 7. 解压
                if (isCompressed)
                {
                    payloadData = Decompress(payloadData);
                }

                // 8. 反序列化 JSON
                return JsonSerializer.Deserialize<T>(payloadData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load config from {filePath}: {ex.Message}");
                return null;
            }
        }

        private static byte[] Compress(byte[] data)
        {
            using var inputStream = new MemoryStream(data);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(outputStream, CompressionLevel.Optimal))
            {
                inputStream.CopyTo(gzipStream);
            }
            return outputStream.ToArray();
        }

        private static byte[] Decompress(byte[] compressedData)
        {
            using var inputStream = new MemoryStream(compressedData);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(inputStream, CompressionMode.Decompress))
            {
                gzipStream.CopyTo(outputStream);
            }
            return outputStream.ToArray();
        }

        private static byte[] Encrypt(byte[] data, string? password)
        {
            // 使用机器码作为默认密码
            string key = password ?? GetMachineCode();

            // 生成随机盐值
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] iv = RandomNumberGenerator.GetBytes(16);

            // 派生密钥
            byte[] keyBytes = DeriveKey(key, salt, 32);

            // AES 加密
            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            byte[] cipherText = encryptor.TransformFinalBlock(data, 0, data.Length);

            // 计算 HMAC
            byte[] hmacKey = DeriveKey(key, salt, 64);
            byte[] hmac;
            using (var hmacSha512 = new HMACSHA512(hmacKey))
            {
                hmac = hmacSha512.ComputeHash(cipherText);
            }

            // 组合: salt(16) + iv(16) + hmac(64) + ciphertext
            byte[] result = new byte[16 + 16 + 64 + cipherText.Length];
            Buffer.BlockCopy(salt, 0, result, 0, 16);
            Buffer.BlockCopy(iv, 0, result, 16, 16);
            Buffer.BlockCopy(hmac, 0, result, 32, 64);
            Buffer.BlockCopy(cipherText, 0, result, 96, cipherText.Length);

            return result;
        }

        private static byte[] Decrypt(byte[] encryptedData, string? password)
        {
            if (encryptedData.Length < 96)
            {
                throw new InvalidDataException("Invalid encrypted data: too short.");
            }

            // 提取组件
            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            byte[] hmac = new byte[64];
            byte[] cipherText = new byte[encryptedData.Length - 96];

            Buffer.BlockCopy(encryptedData, 0, salt, 0, 16);
            Buffer.BlockCopy(encryptedData, 16, iv, 0, 16);
            Buffer.BlockCopy(encryptedData, 32, hmac, 0, 64);
            Buffer.BlockCopy(encryptedData, 96, cipherText, 0, cipherText.Length);

            // 使用机器码作为默认密码
            string key = password ?? GetMachineCode();

            // 验证 HMAC
            byte[] hmacKey = DeriveKey(key, salt, 64);
            byte[] computedHmac;
            using (var hmacSha512 = new HMACSHA512(hmacKey))
            {
                computedHmac = hmacSha512.ComputeHash(cipherText);
            }

            if (!CryptographicOperations.FixedTimeEquals(hmac, computedHmac))
            {
                throw new CryptographicException("HMAC verification failed: Data may be tampered or wrong password.");
            }

            // 派生密钥
            byte[] keyBytes = DeriveKey(key, salt, 32);

            // AES 解密
            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
        }

        private static byte[] DeriveKey(string password, byte[] salt, int keySize)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(password),
                salt: salt,
                iterations: 100000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: keySize);
        }

        private static string GetMachineCode()
        {
            // 基于机器特征生成唯一码
            try
            {
                // 使用多种系统信息组合
                var machineName = Environment.MachineName;
                var userName = Environment.UserName;
                var osVersion = Environment.OSVersion.Version.ToString();
                var processorCount = Environment.ProcessorCount.ToString();
                
                // 尝试获取应用数据目录的创建时间作为额外熵
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dirInfo = new DirectoryInfo(appDataPath);
                var creationTime = dirInfo.CreationTimeUtc.Ticks.ToString();
                
                var combined = $"{machineName}-{userName}-{osVersion}-{processorCount}-{creationTime}";
                
                using var sha256 = SHA256.Create();
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                return Convert.ToHexString(hash);
            }
            catch
            {
                return $"{Environment.MachineName}-{Environment.UserName}";
            }
        }
    }
}
