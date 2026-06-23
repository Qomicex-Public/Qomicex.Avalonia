using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Qomicex.Launcher.Protos;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// 配置帮助类
    /// 提供配置的保存/加载功能，以及敏感数据的加密方法
    /// </summary>
    public static class ConfigHelper
    {
        /// <summary>
        /// 配置目录路径（相对于应用程序目录）
        /// </summary>
        public static readonly string ConfigDirectory = Path.Combine(AppContext.BaseDirectory, "QML", "Config");

        /// <summary>
        /// 获取指定配置文件的路径
        /// </summary>
        /// <param name="fileName">配置文件名</param>
        /// <returns>完整的配置文件路径</returns>
        public static string GetConfigPath(string fileName)
        {
            EnsureConfigDirectoryExists();
            return Path.Combine(ConfigDirectory, fileName);
        }

        /// <summary>
        /// 确保配置目录存在
        /// </summary>
        public static void EnsureConfigDirectoryExists()
        {
            if (!Directory.Exists(ConfigDirectory))
            {
                Directory.CreateDirectory(ConfigDirectory);
            }
        }

        /// <summary>
        /// 保存配置对象到JSON文件（明文存储）
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="config">要保存的配置对象</param>
        /// <param name="fileName">配置文件名</param>
        public static void SaveConfig<T>(T config, string fileName) where T : class
        {
            EnsureConfigDirectoryExists();
            string filePath = Path.Combine(ConfigDirectory, fileName);

            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// 从JSON文件加载配置对象
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="fileName">配置文件名</param>
        /// <returns>配置对象，如果文件不存在或解析失败则返回 null</returns>
        public static T? LoadConfig<T>(string fileName) where T : class
        {
            string filePath = Path.Combine(ConfigDirectory, fileName);

            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<T>(json);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        /// <summary>
        /// 检查配置文件是否存在
        /// </summary>
        /// <param name="fileName">配置文件名</param>
        /// <returns>如果配置文件存在则返回 true</returns>
        public static bool ConfigExists(string fileName)
        {
            string filePath = Path.Combine(ConfigDirectory, fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// 删除配置文件
        /// </summary>
        /// <param name="fileName">配置文件名</param>
        public static void DeleteConfig(string fileName)
        {
            string filePath = Path.Combine(ConfigDirectory, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        #region 敏感数据加密方法

        /// <summary>
        /// 加密敏感字符串数据
        /// </summary>
        /// <param name="plainText">要加密的明文</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>Base64编码的加密数据</returns>
        public static string EncryptSensitiveData(string plainText, string? password = null)
        {
            return CryptHelper.EncryptToBase64(plainText, password);
        }

        /// <summary>
        /// 解密敏感字符串数据
        /// </summary>
        /// <param name="encryptedData">Base64编码的加密数据</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        /// <returns>解密后的明文</returns>
        /// <exception cref="CryptographicException">当数据被篡改或密码错误时抛出</exception>
        public static string DecryptSensitiveData(string encryptedData, string? password = null)
        {
            return CryptHelper.DecryptFromBase64(encryptedData, password);
        }

        /// <summary>
        /// 保存包含敏感数据的配置对象，对指定字段进行加密
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="config">要保存的配置对象</param>
        /// <param name="fileName">配置文件名</param>
        /// <param name="sensitiveFieldSelector">选择需要加密的字段</param>
        /// <param name="password">可选加密密码</param>
        public static void SaveConfigWithEncryptedFields<T>(
            T config,
            string fileName,
            Func<T, Dictionary<string, string>> sensitiveFieldSelector,
            string? password = null) where T : class
        {
            EnsureConfigDirectoryExists();
            string filePath = Path.Combine(ConfigDirectory, fileName);

            // 获取需要加密的字段
            var sensitiveFields = sensitiveFieldSelector(config);
            var encryptedFields = new Dictionary<string, string>();

            foreach (var field in sensitiveFields)
            {
                if (!string.IsNullOrEmpty(field.Value))
                {
                    encryptedFields[field.Key] = EncryptSensitiveData(field.Value, password);
                }
            }

            // 创建包装对象存储加密字段
            var wrapper = new EncryptedConfigWrapper<T>
            {
                Data = config,
                EncryptedFields = encryptedFields
            };

            string json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// 加载包含加密字段的配置对象
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="fileName">配置文件名</param>
        /// <param name="password">可选解密密码</param>
        /// <returns>配置对象，如果文件不存在或解析失败则返回 null</returns>
        public static T? LoadConfigWithEncryptedFields<T>(string fileName, string? password = null) where T : class
        {
            string filePath = Path.Combine(ConfigDirectory, fileName);

            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var wrapper = JsonSerializer.Deserialize<EncryptedConfigWrapper<T>>(json);

                if (wrapper?.Data == null)
                    return null;

                // 解密加密字段（如果需要）
                if (wrapper.EncryptedFields != null)
                {
                    // 这里可以根据需要处理解密后的字段
                    // 例如通过反射设置回对象
                }

                return wrapper.Data;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        /// <summary>
        /// 加密配置包装类
        /// </summary>
        private class EncryptedConfigWrapper<T>
        {
            public T? Data { get; set; }
            public Dictionary<string, string>? EncryptedFields { get; set; }
        }

        #endregion

        #region Protobuf 配置存储方法

        // Protobuf配置文件扩展名
        public const string ProtobufConfigExtension = ".qmcx";

        /// <summary>
        /// 获取Protobuf配置文件路径
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <returns>完整的配置文件路径</returns>
        public static string GetProtobufConfigPath(string fileName)
        {
            string name = fileName.EndsWith(ProtobufConfigExtension, StringComparison.OrdinalIgnoreCase)
                ? fileName
                : fileName + ProtobufConfigExtension;
            return GetConfigPath(name);
        }

        /// <summary>
        /// 保存配置到Protobuf格式（非加密）
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="config">要保存的配置对象</param>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        public static void SaveConfigProtobuf<T>(T config, string fileName) where T : class
        {
            string filePath = GetProtobufConfigPath(fileName);
            ProtobufConfigHelper.SaveConfigFile(config, filePath, encrypt: false, compress: false);
        }

        /// <summary>
        /// 保存配置到Protobuf格式（加密）
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="config">要保存的配置对象</param>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        public static void SaveConfigProtobufEncrypted<T>(T config, string fileName, string? password = null) where T : class
        {
            string filePath = GetProtobufConfigPath(fileName);
            ProtobufConfigHelper.SaveConfigFile(config, filePath, encrypt: true, compress: false, password: password);
        }

        /// <summary>
        /// 保存配置到Protobuf格式（压缩+可选加密）
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="config">要保存的配置对象</param>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <param name="encrypt">是否加密</param>
        /// <param name="password">可选密码，默认使用机器码</param>
        public static void SaveConfigProtobufCompressed<T>(T config, string fileName, bool encrypt = false, string? password = null) where T : class
        {
            string filePath = GetProtobufConfigPath(fileName);
            ProtobufConfigHelper.SaveConfigFile(config, filePath, encrypt: encrypt, compress: true, password: password);
        }

        /// <summary>
        /// 从Protobuf加载配置（自动检测是否加密）
        /// </summary>
        /// <typeparam name="T">配置对象类型</typeparam>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <param name="password">可选密码，仅在文件加密时需要</param>
        /// <returns>配置对象，如果文件不存在或解析失败则返回 null</returns>
        public static T? LoadConfigProtobuf<T>(string fileName, string? password = null) where T : class
        {
            string filePath = GetProtobufConfigPath(fileName);
            return ProtobufConfigHelper.LoadConfigFile<T>(filePath, password);
        }

        /// <summary>
        /// 检查Protobuf配置文件是否存在
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <returns>如果文件存在则返回 true</returns>
        public static bool ProtobufConfigExists(string fileName)
        {
            string filePath = GetProtobufConfigPath(fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// 删除Protobuf配置文件
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        public static void DeleteProtobufConfig(string fileName)
        {
            string filePath = GetProtobufConfigPath(fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        /// <summary>
        /// 检查Protobuf配置文件是否加密
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <returns>如果文件已加密则返回true</returns>
        public static bool IsProtobufConfigEncrypted(string fileName)
        {
            string filePath = GetProtobufConfigPath(fileName);
            return ProtobufConfigHelper.IsConfigFileEncrypted(filePath);
        }

        /// <summary>
        /// 获取Protobuf配置头信息（元数据）
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <returns>配置头信息，如果失败则返回null</returns>
        public static ConfigHeader? GetProtobufConfigHeader(string fileName)
        {
            string filePath = GetProtobufConfigPath(fileName);
            return ProtobufConfigHelper.GetConfigFileHeader(filePath);
        }

        /// <summary>
        /// 验证Protobuf配置文件是否有效
        /// </summary>
        /// <param name="fileName">配置文件名（不包含扩展名）</param>
        /// <returns>如果文件有效则返回true</returns>
        public static bool ValidateProtobufConfig(string fileName)
        {
            string filePath = GetProtobufConfigPath(fileName);
            return ProtobufConfigHelper.ValidateConfigFile(filePath);
        }

        #endregion
    }
}

