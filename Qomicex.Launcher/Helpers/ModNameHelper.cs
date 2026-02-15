using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Linq;
using System.Text;

namespace Qomicex.Launcher.Helpers
{
    public class ModNameHelper
    {
        private static Hashtable modCnNameMap = new Hashtable();
        private static Hashtable modEnNameMap = new Hashtable();
        private static Hashtable modCurseForgeIdMap = new Hashtable();
        private static Hashtable modModrinthIdMap = new Hashtable();

        public static void LoadMap(byte[] modMap)
        {
            modCnNameMap.Clear();
            modEnNameMap.Clear();
            modCurseForgeIdMap.Clear();
            modModrinthIdMap.Clear();

            string mapString = Encoding.UTF8.GetString(modMap);
            JObject json = JObject.Parse(mapString);
            if (json["mods"] == null)
            {
                throw new Exception("Mod map JSON does not contain 'mods' key.");
            }

            var modInfos = json["mods"]!.ToList();
            foreach (var modInfo in modInfos)
            {
                if (modInfo["id"] == null || modInfo["cn_name"] == null || modInfo["en_name"] == null ||
                    modInfo["curseforge_id"] == null || modInfo["modrinth_id"] == null)
                {
                    throw new Exception("Mod info is missing required fields.");
                }
                int id = modInfo["id"]!.Value<int>();
                string cnName = modInfo["cn_name"]?.Value<string>() ?? string.Empty;
                string enName = modInfo["en_name"]?.Value<string>() ?? (string.IsNullOrEmpty(cnName) ? throw new Exception("Name is missing") : cnName);
                string curseForgeId = modInfo["curseforge_id"]?.Value<string>() ?? string.Empty;
                string modrinthId = modInfo["modrinth_id"]?.Value<string>() ?? string.Empty;
                if (string.IsNullOrEmpty(cnName) && !string.IsNullOrEmpty(enName))
                    cnName = enName;

                modCnNameMap.Add(id, cnName);
                modEnNameMap.Add(id, enName);
                modCurseForgeIdMap.Add(id, curseForgeId);
                modModrinthIdMap.Add(id, modrinthId);
            }
        }

        public static ModInfo GetModInfo(int id)
        {
            string cnName = modCnNameMap.ContainsKey(id)
                ? modCnNameMap[id]?.ToString() ?? string.Empty
                : string.Empty;

            string enName = modEnNameMap.ContainsKey(id)
                ? modEnNameMap[id]?.ToString() ?? string.Empty
                : string.Empty;

            string curseForgeId = modCurseForgeIdMap.ContainsKey(id)
                ? modCurseForgeIdMap[id]?.ToString() ?? string.Empty
                : string.Empty;

            string modrinthId = modModrinthIdMap.ContainsKey(id)
                ? modModrinthIdMap[id]?.ToString() ?? string.Empty
                : string.Empty;

            var modInfo = new ModInfo
            {
                Id = id,
                CnName = cnName,
                EnName = enName,
                CurseForgeId = curseForgeId,
                ModrinthId = modrinthId
            };

            return modInfo;
        }

        public static int GetIdFromInfo(string value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            // 查中文名
            var cnMatch = modCnNameMap.Cast<DictionaryEntry>()
                .FirstOrDefault(entry => string.Equals(entry.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
            if (cnMatch.Key is int cnId) return cnId;

            // 查英文名
            var enMatch = modEnNameMap.Cast<DictionaryEntry>()
                .FirstOrDefault(entry => string.Equals(entry.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
            if (enMatch.Key is int enId) return enId;

            // 查 CurseForge ID
            var cfMatch = modCurseForgeIdMap.Cast<DictionaryEntry>()
                .FirstOrDefault(entry => string.Equals(entry.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
            if (cfMatch.Key is int cfId) return cfId;

            // 查 Modrinth ID
            var mrMatch = modModrinthIdMap.Cast<DictionaryEntry>()
                .FirstOrDefault(entry => string.Equals(entry.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
            if (mrMatch.Key is int mrId) return mrId;

            // 没找到返回 0
            return 0;
        }


        public struct ModInfo
        {
            public string CnName { get; set; }
            public string EnName { get; set; }
            public string CurseForgeId { get; set; }
            public string ModrinthId { get; set; }
            public int Id { get; set; }
        }
    }
}
