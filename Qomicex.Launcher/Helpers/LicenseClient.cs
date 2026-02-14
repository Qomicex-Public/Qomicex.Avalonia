using System;
using System.Security.Cryptography;
using System.Text;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// 许可证验证客户端
    /// 用于验证基于机器码的许可证密钥
    /// </summary>
    public class LicenseClient
    {
        private readonly RSA _publicKey;

        /// <summary>
        /// 创建许可证客户端实例
        /// </summary>
        /// <param name="publicKeyBase64">Base64编码的RSA公钥</param>
        public LicenseClient(string publicKeyBase64)
        {
            _publicKey = RSA.Create();
            _publicKey.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyBase64), out _);
        }

        /// <summary>
        /// 验证许可证是否有效
        /// </summary>
        /// <param name="machineCode">机器码</param>
        /// <param name="licenseKey">许可证密钥（Base64编码的签名）</param>
        /// <returns>如果验证通过则返回 true</returns>
        public bool VerifyLicense(string machineCode, string licenseKey)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(machineCode);
                byte[] signature = Convert.FromBase64String(licenseKey);

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hash = sha256.ComputeHash(data);
                    return _publicKey.VerifyHash(hash, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 使用当前机器码验证许可证
        /// </summary>
        /// <param name="licenseKey">许可证密钥</param>
        /// <returns>如果验证通过则返回 true</returns>
        public bool VerifyLicenseForCurrentMachine(string licenseKey)
        {
            string machineCode = CryptHelper.GetMachineCode();
            return VerifyLicense(machineCode, licenseKey);
        }
    }
}
