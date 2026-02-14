using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Google.Protobuf;
using Qomicex.Launcher.Protos;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// Protobuf配置辅助类
    /// 提供底层Protobuf序列化/反序列化功能
    /// </summary>
    public static class ProtobufConfigHelper
    {
        // 魔数标识 "QMCX"
        private const uint MagicNumber = 0x58434D51; // 'Q' 'M' 'C' 'X' in little-endian

        // 文件格式版本
        private const int CurrentFormatVersion = 1;

        // 标志位定义
        private const int FlagEncrypted = 0x01;
        private const int FlagCompressed = 0x02;

        /// <summary>
        /// 序列化对象为JSON并转换为字节数组
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="obj">要序列化的对象</param>
        /// <returns>JSON字节数组</returns>
        public static byte[] SerializeToJsonBytes<T>(T obj) where T : class
        {
            string json = JsonSerializer.Serialize(obj, new JsonSerializerOptions
            {
                WriteIndented = false
            });
            return Encoding.UTF8.GetBytes(json);
        }

        /// <summary>
        /// 从JSON字节数组反序列化对象
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="jsonBytes">JSON字节数组</param>
        /// <returns>反序列化的对象</returns>
        public static T? DeserializeFromJsonBytes<T>(byte[] jsonBytes) where T : class
        {
            string json = Encoding.UTF8.GetString(jsonBytes);
            return JsonSerializer.Deserialize<T>(json);
        }

        /// <summary>
        /// 压缩字节数组
        /// </summary>
        /// <param name="data">原始数据</param>
        /// <returns>压缩后的数据</returns>
        public static byte[] Compress(byte[] data)
        {
            using var inputStream = new MemoryStream(data);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(outputStream, CompressionLevel.Optimal))
            {
                inputStream.CopyTo(gzipStream);
            }
            return outputStream.ToArray();
        }

        /// <summary>
        /// 解压缩字节数组
        /// </summary>
        /// <param name="compressedData">压缩数据</param>
        /// <returns>解压后的数据</returns>
        public static byte[] Decompress(byte[] compressedData)
        {
            using var inputStream = new MemoryStream(compressedData);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(inputStream, CompressionMode.Decompress))
            {
                gzipStream.CopyTo(outputStream);
            }
            return outputStream.ToArray();
        }

        /// <summary>
        /// 加密配置数据
        /// </summary>
        /// <param name="data">原始数据</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>加密后的数据（包含salt、iv、hmac和密文）</returns>
        public static byte[] EncryptData(byte[] data, string? password = null)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] iv;

            string machineCode = password ?? CryptHelper.GetMachineCode();

            // 使用CryptHelper的Encrypt方法
            string plainText = Convert.ToBase64String(data);
            byte[] cipherText = CryptHelper.Encrypt(plainText, salt, out iv);
            byte[] hmac;

            // 计算HMAC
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

            return result;
        }

        /// <summary>
        /// 解密配置数据
        /// </summary>
        /// <param name="encryptedData">加密数据（包含salt、iv、hmac和密文）</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>解密后的原始数据</returns>
        public static byte[] DecryptData(byte[] encryptedData, string? password = null)
        {
            if (encryptedData.Length < 96)
                throw new ArgumentException("无效的加密数据。");

            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            byte[] hmac = new byte[64];
            byte[] cipherText = new byte[encryptedData.Length - 96];

            Buffer.BlockCopy(encryptedData, 0, salt, 0, 16);
            Buffer.BlockCopy(encryptedData, 16, iv, 0, 16);
            Buffer.BlockCopy(encryptedData, 32, hmac, 0, 64);
            Buffer.BlockCopy(encryptedData, 96, cipherText, 0, cipherText.Length);

            string machineCode = password ?? CryptHelper.GetMachineCode();

            // 验证HMAC
            byte[] key = DeriveKey(machineCode, salt, 64);
            using (var hmacSha512 = new HMACSHA512(key))
            {
                byte[] computedHmac = hmacSha512.ComputeHash(cipherText);
                if (!computedHmac.SequenceEqual(hmac))
                {
                    throw new CryptographicException("数据完整性验证失败，数据可能已被篡改或密码错误。");
                }
            }

            // 解密
            string plainTextBase64 = CryptHelper.Decrypt(cipherText, salt, iv);
            return Convert.FromBase64String(plainTextBase64);
        }

        /// <summary>
        /// 派生密钥
        /// </summary>
        private static byte[] DeriveKey(string machineCode, byte[] salt, int keySize = 32)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(machineCode),
                salt: salt,
                iterations: 100000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: keySize);
        }

        /// <summary>
        /// 保存配置到Protobuf格式文件
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="config">配置对象</param>
        /// <param name="filePath">文件路径</param>
        /// <param name="encrypt">是否加密</param>
        /// <param name="compress">是否压缩</param>
        /// <param name="password">加密密码</param>
        public static void SaveConfigFile<T>(T config, string filePath, bool encrypt = false, bool compress = false, string? password = null) where T : class
        {
            // 序列化对象为JSON字节
            byte[] jsonData = SerializeToJsonBytes(config);

            // 压缩（如果需要）
            if (compress)
            {
                jsonData = Compress(jsonData);
            }

            // 加密（如果需要）
            byte[] payloadData;
            bool isEncrypted = encrypt;
            if (encrypt)
            {
                payloadData = EncryptData(jsonData, password);
            }
            else
            {
                payloadData = jsonData;
            }

            // 创建配置头
            var header = new ConfigHeader
            {
                Version = CurrentFormatVersion,
                CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                ModifiedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                ConfigType = typeof(T).FullName ?? "Unknown"
            };

            // 创建ConfigContainer
            var container = new ConfigContainer
            {
                Data = ByteString.CopyFrom(payloadData)
            };

            // 创建ConfigFile
            int flags = 0;
            if (isEncrypted) flags |= FlagEncrypted;
            if (compress) flags |= FlagCompressed;

            var configFile = new ConfigFile
            {
                Magic = MagicNumber,
                FormatVersion = CurrentFormatVersion,
                Flags = flags,
                Header = ByteString.CopyFrom(header.ToByteArray()),
                Payload = ByteString.CopyFrom(container.ToByteArray())
            };

            // 确保目录存在
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 写入文件
            File.WriteAllBytes(filePath, configFile.ToByteArray());
        }

        /// <summary>
        /// 从Protobuf格式文件加载配置
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="password">解密密码</param>
        /// <returns>配置对象</returns>
        public static T? LoadConfigFile<T>(string filePath, string? password = null) where T : class
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            byte[] fileData = File.ReadAllBytes(filePath);

            // 尝试解析为ConfigFile格式
            try
            {
                var configFile = ConfigFile.Parser.ParseFrom(fileData);

                // 验证魔数
                if (configFile.Magic != MagicNumber)
                {
                    throw new InvalidDataException("无效的文件格式：魔数不匹配。");
                }

                // 解析标志
                bool isEncrypted = (configFile.Flags & FlagEncrypted) != 0;
                bool isCompressed = (configFile.Flags & FlagCompressed) != 0;

                // 解析ConfigContainer
                var container = ConfigContainer.Parser.ParseFrom(configFile.Payload);
                byte[] payloadData = container.Data.ToByteArray();

                // 解密（如果需要）
                if (isEncrypted)
                {
                    payloadData = DecryptData(payloadData, password);
                }

                // 解压（如果需要）
                if (isCompressed)
                {
                    payloadData = Decompress(payloadData);
                }

                // 反序列化JSON
                return DeserializeFromJsonBytes<T>(payloadData);
            }
            catch (InvalidProtocolBufferException)
            {
                // 不是有效的Protobuf格式
                throw new InvalidDataException("无效的文件格式：无法解析为配置格式。");
            }
        }

        /// <summary>
        /// 检查Protobuf配置文件是否加密
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>如果文件已加密则返回true</returns>
        public static bool IsConfigFileEncrypted(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);
                var configFile = ConfigFile.Parser.ParseFrom(fileData);
                return (configFile.Flags & FlagEncrypted) != 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取Protobuf配置头信息
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>配置头信息，如果失败则返回null</returns>
        public static ConfigHeader? GetConfigFileHeader(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);
                var configFile = ConfigFile.Parser.ParseFrom(fileData);
                return ConfigHeader.Parser.ParseFrom(configFile.Header);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 验证配置文件是否有效
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>如果文件有效则返回true</returns>
        public static bool ValidateConfigFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);
                var configFile = ConfigFile.Parser.ParseFrom(fileData);

                // 验证魔数
                if (configFile.Magic != MagicNumber)
                {
                    return false;
                }

                // 验证格式版本
                if (configFile.FormatVersion != CurrentFormatVersion)
                {
                    return false;
                }

                // 验证header和payload不为空
                if (configFile.Header.IsEmpty || configFile.Payload.IsEmpty)
                {
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
