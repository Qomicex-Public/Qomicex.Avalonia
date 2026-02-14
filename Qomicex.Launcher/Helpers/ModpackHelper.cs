using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Qomicex.Launcher.Helpers
{
    public class ModpackHelper
    {
        private string _modpackPath;
        public ModpackHelper(string modpackPath)
        {
            _modpackPath = modpackPath;
        }

        
        public ModpackType GetModpackType(string path)
        {
            if (path == null)
                throw new ArgumentNullException("path");

            try
            {
                string data = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(path, "manifest.json"));
                if (!string.IsNullOrEmpty(data))
                {
                    return ModpackType.CurseForge;
                }
                else
                    return ModpackType.Unknown;
            }
            catch (FileNotFoundException)
            {
                try
                {
                    string data = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(path, "modrinth.index.json"));
                    if (!string.IsNullOrEmpty(data))
                    {
                        return ModpackType.Modrinth;
                    }
                    else
                        return ModpackType.Unknown;
                }
                catch (FileNotFoundException)
                {
                    return ModpackType.Unknown;
                }
            }
        }

        public JObject GetModpackManifest(string path, ModpackType type)
        {
            if (type == ModpackType.CurseForge)
            {
                string data = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(path, "manifest.json"));
                return JObject.Parse(data);
            }
            else if (type == ModpackType.Modrinth)
            {
                string data = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(path, "modrinth.index.json"));
                return JObject.Parse(data);
            }
            else
            {
                throw new ArgumentException("Unsupported modpack type");
            }
        }

        public ModpackInfo GetModpackInfo()
        {
            string path = _modpackPath;
            ModpackType type = GetModpackType(path);
            JObject manifest = GetModpackManifest(path, type);
            ModpackInfo modpackInfo = new ModpackInfo
            {
                Name = manifest["name"]?.Value<string>() ?? string.Empty,
                Modloaders = new List<ModLoaderInfo>(),
                Mods = new List<ModInfo>()
            };
            if (type == ModpackType.CurseForge)
            {
                modpackInfo.Version = manifest["version"]?.Value<string>() ?? string.Empty;
                modpackInfo.MinecraftVersion = manifest["minecraft"]?["version"]?.Value<string>() ?? string.Empty;

                foreach (var modloader in manifest["minecraft"]?["modLoaders"] ?? new JArray())
                {
                    string modloaderInfo = modloader["id"]?.Value<string>() ?? string.Empty;
                    var parts = modloaderInfo.Split('-');
                    if (parts.Length < 2)
                    {
                        continue; // Skip invalid modloader entries
                    }
                    var loaderType = parts[0] switch
                    {
                        "fabric" => ModLoaderType.Fabric,
                        "forge" => ModLoaderType.Forge,
                        "quilt" => ModLoaderType.Quilt,
                        "neoForge" => ModLoaderType.NeoForge,
                        "liteloader" => ModLoaderType.LiteLoader,
                        "optifine" => ModLoaderType.OptiFine,
                        _ => ModLoaderType.Unknown
                    };
                    modpackInfo.Modloaders.Add(new ModLoaderInfo
                    {
                        Type = loaderType,
                        Version = parts[1],
                        Primary = modloader["primary"]?.Value<bool>() == true
                    });
                }
                foreach (var mod in manifest["files"] ?? new JArray())
                {
                    modpackInfo.Mods.Add(new ModInfo
                    {
                        Id = mod["projectID"]?.Value<string>() ?? string.Empty,
                        FileID = mod["fileID"]?.Value<string>() ?? string.Empty,
                        Required = mod["required"]?.Value<bool>() == true
                    });
                }
            }
            else if (type == ModpackType.Modrinth)
            {
                modpackInfo.Version = manifest["versionId"]?.Value<string>() ?? string.Empty;
                
                var deps = manifest["dependencies"] as JObject;
                if (deps == null)
                {
                    modpackInfo.Modloaders.Add (new ModLoaderInfo { Type = ModLoaderType.Unknown, Version = string.Empty, Primary = false });
                }

                foreach (var prop in deps!.Properties())
                {
                    string loaderName = prop.Name;
                    string version = prop.Value?.ToString() ?? string.Empty;

                    if (loaderName == "minecraft")
                    {
                        modpackInfo.MinecraftVersion = version;
                        continue;
                    }

                    ModLoaderType loaderType = loaderName switch
                    {
                        "fabric-loader" => ModLoaderType.Fabric,
                        "forge" => ModLoaderType.Forge,
                        "quilt-loader" => ModLoaderType.Quilt,
                        "neoforge" => ModLoaderType.NeoForge,
                        "liteloader" => ModLoaderType.LiteLoader,
                        "optifine" => ModLoaderType.OptiFine,
                        _ => ModLoaderType.Unknown
                    };

                    modpackInfo.Modloaders.Add (new ModLoaderInfo { Type = loaderType, Version = version, Primary = true });
                }

                foreach (var file in manifest["files"] ?? new JArray())
                {
                    modpackInfo.Mods.Add(new ModInfo
                    {
                        Path = file["path"]?.Value<string>() ?? string.Empty,
                        Url = file["downloads"]?[0]?.Value<string>() ?? string.Empty,
                        Required = file["env"]?["client"]?.Value<string>() == "required"
                    });
                }
            }
            return modpackInfo;
        }

        public struct ModpackInfo
        {
            public string Name { get; set; }
            public string Version { get; set; }
            public string MinecraftVersion { get; set; }
            public List<ModLoaderInfo> Modloaders { get; set; }
            public List<ModInfo> Mods { get; set; }
        }
        public enum ModLoaderType
        {
            Forge,
            Fabric,
            Quilt,
            NeoForge,
            LiteLoader,
            OptiFine,
            Unknown
        }
        public struct ModLoaderInfo
        {
            public ModLoaderType Type { get; set; }
            public string Version { get; set; }
            public bool Primary { get; set; }
        }
        public struct ModInfo
        {
            public string Id { get; set; }
            public string FileID { get; set; }
            public bool Required { get; set; }
            public string Url { get; set; }
            public string Path { get; set; }
        }

        public enum ModpackType
        {
            CurseForge,
            Modrinth,
            Unknown
        }
    }
}
