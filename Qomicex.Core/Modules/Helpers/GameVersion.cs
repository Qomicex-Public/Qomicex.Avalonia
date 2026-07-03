using Newtonsoft.Json.Linq;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

[assembly: InternalsVisibleTo("GeneralHelper")]
namespace Qomicex.Core.Modules.Helpers;
internal static class GameVersion
{
    private const int CONSTANT_UTF8 = 1;
    private const int CONSTANT_INTEGER = 3;
    private const int CONSTANT_FLOAT = 4;
    private const int CONSTANT_LONG = 5;
    private const int CONSTANT_DOUBLE = 6;
    private const int CONSTANT_CLASS = 7;
    private const int CONSTANT_STRING = 8;
    private const int CONSTANT_FIELDREF = 9;
    private const int CONSTANT_METHODREF = 10;
    private const int CONSTANT_INTERFACEMETHODREF = 11;
    private const int CONSTANT_NAMEANDTYPE = 12;
    private const int CONSTANT_METHODHANDLE = 15;
    private const int CONSTANT_METHODTYPE = 16;
    private const int CONSTANT_DYNAMIC = 17;
    private const int CONSTANT_INVOKEDYNAMIC = 18;
    private const int CONSTANT_MODULE = 19;
    private const int CONSTANT_PACKAGE = 20;

    /// <summary>
    /// 从 JAR 文件读取 Minecraft 版本号
    /// 依次尝试：JAR 内 version.json → Minecraft.class 常量池 → MinecraftServer.class 常量池
    /// </summary>
    public static string? FromJar(string jarPath)
    {
        if (!File.Exists(jarPath))
            return null;

        try
        {
            using var jar = ZipFile.OpenRead(jarPath);

            // 1. 尝试 JAR 内的 version.json（Minecraft 1.14+）
            var versionEntry = jar.GetEntry("version.json");
            if (versionEntry != null)
            {
                var version = FromVersionJson(jar, versionEntry);
                if (version != null)
                    return version;
            }

            // 2. 尝试 Minecraft.class 常量池
            var minecraftClass = jar.GetEntry("net/minecraft/client/Minecraft.class");
            if (minecraftClass != null)
            {
                var version = FromMinecraftClass(jar, minecraftClass);
                if (version != null)
                {
                    // 过滤 RC/Beta/Alpha 的内部标记
                    if (version is "RC1" or "RC2")
                        return null; // 回退到下一个方法
                    if (version.StartsWith("Beta "))
                        return "b" + version["Beta ".Length..];
                    if (version.StartsWith("Alpha v"))
                        return "a" + version["Alpha v".Length..];
                    return version;
                }
            }

            // 3. 尝试 MinecraftServer.class 常量池
            var serverClass = jar.GetEntry("net/minecraft/server/MinecraftServer.class");
            if (serverClass != null)
            {
                var version = FromMinecraftServerClass(jar, serverClass);
                if (version != null)
                    return version;
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    /// <summary>
    /// 从 JAR 内的 version.json 读取 id 字段
    /// </summary>
    private static string? FromVersionJson(ZipArchive jar, ZipArchiveEntry entry)
    {
        try
        {
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();

            var obj = JObject.Parse(json);
            var id = obj["id"]?.ToString();
            if (string.IsNullOrEmpty(id))
                return null;

            var slashIndex = id.IndexOf(" / ");
            return slashIndex >= 0 ? id[..slashIndex] : id;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 从 Minecraft.class 常量池中查找 "Minecraft Minecraft X.Y.Z" 字符串
    /// </summary>
    private static string? FromMinecraftClass(ZipArchive jar, ZipArchiveEntry entry)
    {
        try
        {
            using var stream = entry.Open();
            var utf8Strings = ReadConstantPoolUtf8Strings(stream);

            foreach (var str in utf8Strings)
            {
                if (str.StartsWith("Minecraft Minecraft "))
                    return str["Minecraft Minecraft ".Length..];
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    /// <summary>
    /// 从 MinecraftServer.class 常量池中查找版本号
    /// 策略：找到 "Can't keep up!" 附近最近的版本号格式字符串
    /// </summary>
    private static string? FromMinecraftServerClass(ZipArchive jar, ZipArchiveEntry entry)
    {
        try
        {
            using var stream = entry.Open();
            var utf8Strings = ReadConstantPoolUtf8Strings(stream);

            var canKeepUpIdx = -1;
            for (var i = 0; i < utf8Strings.Count; i++)
            {
                if (utf8Strings[i].StartsWith("Can't keep up!"))
                {
                    canKeepUpIdx = i;
                    break;
                }
            }

            if (canKeepUpIdx < 0)
                return null;

            var versionPattern = new Regex(@"^.*\d.*$");
            for (var i = canKeepUpIdx - 1; i >= 0; i--)
            {
                if (versionPattern.IsMatch(utf8Strings[i]))
                    return utf8Strings[i];
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    /// <summary>
    /// 解析 Java .class 文件常量池，提取所有 CONSTANT_Utf8 字符串
    /// </summary>
    private static List<string> ReadConstantPoolUtf8Strings(Stream classStream)
    {
        var strings = new List<string>();

        using var reader = new BinaryReader(classStream);

        // Magic number (0xCAFEBABE)
        var magic = ReadU4(reader);
        if (magic != 0xCAFEBABE)
            throw new InvalidDataException("Not a valid Java class file");

        // minor_version, major_version
        var minor = reader.ReadUInt16BigEndian();
        var major = reader.ReadUInt16BigEndian();

        // constant_pool_count
        var poolCount = reader.ReadUInt16BigEndian();

        for (var i = 1; i < poolCount; i++)
        {
            var tag = reader.ReadByte();

            switch (tag)
            {
                case CONSTANT_UTF8:
                    var length = reader.ReadUInt16BigEndian();
                    var bytes = reader.ReadBytes(length);
                    strings.Add(System.Text.Encoding.UTF8.GetString(bytes));
                    break;

                case CONSTANT_INTEGER:
                case CONSTANT_FLOAT:
                    reader.ReadBytes(4);
                    break;

                case CONSTANT_LONG:
                case CONSTANT_DOUBLE:
                    reader.ReadBytes(8);
                    i++; // Long 和 Double 占用两个常量池索引
                    break;

                case CONSTANT_CLASS:
                case CONSTANT_STRING:
                case CONSTANT_METHODTYPE:
                case CONSTANT_MODULE:
                case CONSTANT_PACKAGE:
                    reader.ReadBytes(2);
                    break;

                case CONSTANT_FIELDREF:
                case CONSTANT_METHODREF:
                case CONSTANT_INTERFACEMETHODREF:
                case CONSTANT_NAMEANDTYPE:
                case CONSTANT_DYNAMIC:
                case CONSTANT_INVOKEDYNAMIC:
                    reader.ReadBytes(4);
                    break;

                case CONSTANT_METHODHANDLE:
                    reader.ReadBytes(3);
                    break;

                default:
                    throw new InvalidDataException($"Unknown constant pool tag: {tag}");
            }
        }

        return strings;
    }

    private static uint ReadU4(BinaryReader reader)
    {
        var bytes = reader.ReadBytes(4);
        return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
    }

    private static ushort ReadUInt16BigEndian(this BinaryReader reader)
    {
        var bytes = reader.ReadBytes(2);
        return (ushort)((bytes[0] << 8) | bytes[1]);
    }
}
