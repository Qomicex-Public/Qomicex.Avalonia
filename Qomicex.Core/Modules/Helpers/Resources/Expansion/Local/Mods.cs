using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Tomlyn;
using Tomlyn.Model;

namespace Qomicex.Core.Modules.Helpers.Resources.Expansion.Local
{
    public class Mods
    {
        private readonly string _gameDirectory;
        private readonly string _version;
        private readonly bool _versionSegmented;
        private readonly string _apiKey;

        public Mods(string gameDirectory, string version, bool versionSegmented, string apiKey)
        {
            _gameDirectory = gameDirectory;
            _version = version;
            _versionSegmented = versionSegmented;
            _apiKey = apiKey;
        }

        private List<string> GetModFiles()
        {
            string modDirectory = _versionSegmented
                ? Path.Combine(_gameDirectory, "versions", _version, "mods")
                : Path.Combine(_gameDirectory, "mods");

            if (!Directory.Exists(modDirectory))
                return new List<string>();

            var files = new List<string>();
            files.AddRange(Directory.GetFiles(modDirectory, "*.jar"));
            files.AddRange(Directory.GetFiles(modDirectory, "*.disabled"));
            return files;

        }

        // Murmur2 算法实现
        public static long MurmurHash2(byte[] data, uint seed = 1)
        {
            const uint m = 0x5bd1e995;
            const int r = 24;
            uint len = (uint)data.Length;
            uint h = seed ^ len;
            int i = 0;

            while (len >= 4)
            {
                uint k = BitConverter.ToUInt32(data, i);
                k *= m;
                k ^= k >> r;
                k *= m;

                h *= m;
                h ^= k;

                i += 4;
                len -= 4;
            }

            switch (len)
            {
                case 3: h ^= (uint)(data[i + 2] << 16); goto case 2;
                case 2: h ^= (uint)(data[i + 1] << 8); goto case 1;
                case 1: h ^= data[i]; h *= m; break;
            }

            h ^= h >> 13;
            h *= m;
            h ^= h >> 15;

            return h;
        }

        /// <summary>
        /// 尝试从 zip 中读取指定文件，未找到时返回 null 而不是抛异常
        /// </summary>
        private static byte[] TryReadFileFromZip(string path, string fileName)
        {
            try
            {
                using (var fileStream = File.OpenRead(path))
                using (var archive = new ZipArchive(fileStream, ZipArchiveMode.Read))
                {
                    var entry = archive.Entries.FirstOrDefault(e =>
                        e.FullName.Equals(fileName, StringComparison.OrdinalIgnoreCase));

                    if (entry == null)
                        return null;

                    using (var entryStream = entry.Open())
                    using (var memoryStream = new MemoryStream())
                    {
                        entryStream.CopyTo(memoryStream);
                        return memoryStream.ToArray();
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private static string[] ExtractFabricAuthors(JToken authorsToken)
        {
            if (authorsToken == null)
                return Array.Empty<string>();

            return authorsToken.Select(a =>
            {
                if (a is JObject obj && obj["name"] != null)
                    return obj["name"].ToString();
                return a.ToString();
            }).ToArray();
        }

        private static string ExtractIconAsBase64(string zipPath, string iconPath)
        {
            var bytes = TryReadFileFromZip(zipPath, iconPath);
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return Convert.ToBase64String(bytes);
        }

        public async Task<List<ModInfo>> GetModList()
        {
            var modFiles = GetModFiles();
            List<string> hashList = new List<string>();
            List<long> mHashList = new List<long>();
            List<ModInfo> modInfos = new List<ModInfo>();

            foreach (var mod in modFiles)
            {
                byte[] hashBytes;
                using (FileStream stream = File.OpenRead(mod))
                {
                    using (SHA1 sha1 = SHA1.Create())
                    {
                        hashBytes = sha1.ComputeHash(stream);
                    }
                }
                string hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                hashList.Add(hash);

                byte[] fileBytes = File.ReadAllBytes(mod);
                mHashList.Add(MurmurHash2(fileBytes));

                ModInfo modInfo = new ModInfo
                {
                    FilePath = mod,
                    Sha1Hash = hash,
                    CFHash = mHashList.Last()
                };

                byte[] fabricBytes = TryReadFileFromZip(mod, "fabric.mod.json");
                if (fabricBytes != null)
                {
                    string jsonContent = Encoding.UTF8.GetString(fabricBytes);
                    JObject json = JObject.Parse(jsonContent);
                    modInfo.Name = json["name"]?.ToString() ?? "Unknown";
                    modInfo.Version = json["version"]?.ToString() ?? "";
                    modInfo.Description = json["description"]?.ToString() ?? "No description available";
                    modInfo.Authors = ExtractFabricAuthors(json["authors"]);

                    var iconPath = json["icon"]?.ToString();
                    if (!string.IsNullOrEmpty(iconPath))
                    {
                        modInfo.Icon = ExtractIconAsBase64(mod, iconPath);
                    }
                }
                else
                {
                    byte[] tomlBytes = TryReadFileFromZip(mod, "META-INF/mods.toml");
                    if (tomlBytes != null)
                    {
                        string tomlContent = Encoding.UTF8.GetString(tomlBytes);
                        var model = Toml.ToModel(tomlContent);
                        var mods = (TomlTableArray)model["mods"];
                        var firstMod = (TomlTable)mods[0];
                        modInfo.Name = firstMod["displayName"]?.ToString() ?? "Unknown";
                        modInfo.Description = firstMod["description"]?.ToString() ?? "";
                        modInfo.Version = firstMod["version"]?.ToString() ?? "";
                        modInfo.Authors = firstMod["authors"]?.ToString()?
                            .Split(',')
                            .Select(a => a.Trim())
                            .ToArray() ?? Array.Empty<string>();

                        var logoFile = firstMod["logoFile"]?.ToString();
                        if (!string.IsNullOrEmpty(logoFile))
                        {
                            modInfo.Icon = ExtractIconAsBase64(mod, logoFile);
                        }
                    }
                }

                modInfos.Add(modInfo);
            }

            var cfDict = new Dictionary<long, CurseForgeBase.FingerprintsFilesMeta>();
            var mrDict = new Dictionary<string, ModrinthBase.ProjectVersionInfo>();

            if (hashList.Count > 0)
            {
                try
                {
                    CurseForgeBase cf = new CurseForgeBase(_apiKey, "", "");
                    cfDict = await cf.GetInfoFromHashesDictAsync(mHashList);
                }
                catch { }

                try
                {
                    ModrinthBase mr = new ModrinthBase();
                    mrDict = await mr.GetProjectVersionsFromHashesDictAsync(hashList);
                }
                catch { }
            }

            foreach (var modInfo in modInfos)
            {
                if (cfDict.TryGetValue(modInfo.CFHash, out var cfMeta))
                {
                    modInfo.CurseForgeId = Convert.ToInt32(cfMeta.ModId);
                    modInfo.CurseForgeMeta = cfMeta;
                }

                if (mrDict.TryGetValue(modInfo.Sha1Hash, out var mrMeta))
                {
                    modInfo.ModrinthId = mrMeta.ProjectId ?? "";
                    modInfo.ModrinthMeta = mrMeta;
                }
            }

            return modInfos;
        }

        public void DisableMod(string modFilePath)
        {
            if (File.Exists(modFilePath))
            {
                string newFilePath = modFilePath + ".disabled";
                File.Move(modFilePath, newFilePath);
            }
        }

        public void EnableMod(string modFilePath)
        {
            if (File.Exists(modFilePath) && modFilePath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
            {
                string newFilePath = modFilePath.Substring(0, modFilePath.Length - ".disabled".Length);
                File.Move(modFilePath, newFilePath);
            }
        }



        public class ModInfo
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public string Version { get; set; }
            public string[] Authors { get; set; }
            public string FilePath { get; set; }
            /// <summary>
            /// Mod图标的Base64编码字符串，如果没有图标则为空字符串
            /// </summary>
            public string Icon { get; set; }
            public int CurseForgeId { get; set; }
            public string ModrinthId { get; set; }
            public bool Active { get { return Path.GetExtension(FilePath).Equals(".jar", StringComparison.OrdinalIgnoreCase);} }
            public string Sha1Hash { get; set; }
            public long CFHash { get; set; }
            public CurseForgeBase.FingerprintsFilesMeta CurseForgeMeta { get; set; }
            public ModrinthBase.ProjectVersionInfo ModrinthMeta { get; set; }
        }
    }
}
