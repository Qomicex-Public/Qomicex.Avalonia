using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace Qomicex.Core.Modules.Helpers.Resources.Expansion.Local
{
    public class Saves: LocalResourceBase
    {
        private readonly string _gameDirectory;
        private readonly string _version;
        private readonly bool _versionSegmented;
        private readonly string _apiKey;

        public Saves(string gameDirectory, string version, bool versionSegmented, string apiKey)
        {
            _gameDirectory = gameDirectory;
            _version = version;
            _versionSegmented = versionSegmented;
            _apiKey = apiKey;
        }

        private List<string> GetSaveFolders()
        {
            string savesDirectory = _versionSegmented
                ? Path.Combine(_gameDirectory, "versions", _version, "saves")
                : Path.Combine(_gameDirectory, "saves");

            if (!Directory.Exists(savesDirectory))
                return new List<string>();

            return Directory.GetDirectories(savesDirectory).ToList();
        }

        private static string ReadLevelName(string saveDirectory)
        {
            string levelDatPath = Path.Combine(saveDirectory, "level.dat");
            if (!File.Exists(levelDatPath))
                return null;

            try
            {
                using var fileStream = File.OpenRead(levelDatPath);
                using var dataStream = CreateReadStream(fileStream);
                using var reader = new BinaryReader(dataStream, Encoding.UTF8, leaveOpen: false);

                var root = ReadRootCompound(reader);
                if (root.TryGetValue("Data", out var dataTag) && dataTag is NbtCompound data)
                {
                    if (data.TryGetValue("LevelName", out var nameTag) && nameTag is string name)
                        return name;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private static long ReadLastPlayed(string saveDirectory)
        {
            string levelDatPath = Path.Combine(saveDirectory, "level.dat");
            if (!File.Exists(levelDatPath))
                return 0;

            try
            {
                using var fileStream = File.OpenRead(levelDatPath);
                using var dataStream = CreateReadStream(fileStream);
                using var reader = new BinaryReader(dataStream, Encoding.UTF8, leaveOpen: false);

                var root = ReadRootCompound(reader);
                if (root.TryGetValue("Data", out var dataTag) && dataTag is NbtCompound data)
                {
                    if (data.TryGetValue("LastPlayed", out var lastPlayedTag) && lastPlayedTag is long lastPlayed)
                        return lastPlayed;
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private static string ReadIconFromSave(string saveDirectory)
        {
            string iconPath = Path.Combine(saveDirectory, "icon.png");
            if (!File.Exists(iconPath))
                return string.Empty;

            try
            {
                byte[] bytes = File.ReadAllBytes(iconPath);
                return Convert.ToBase64String(bytes);
            }
            catch
            {
                return string.Empty;
            }
        }

        public List<SaveInfo> GetSaveList()
        {
            var folders = GetSaveFolders();
            var saveInfos = new List<SaveInfo>();

            foreach (var folder in folders)
            {
                string levelName = ReadLevelName(folder) ?? Path.GetFileName(folder);
                long lastPlayed = ReadLastPlayed(folder);
                string icon = ReadIconFromSave(folder);

                saveInfos.Add(new SaveInfo
                {
                    FilePath = folder,
                    Name = levelName,
                    LastPlayed = lastPlayed,
                    Icon = icon
                });
            }

            return saveInfos;
        }

        private static void WriteLevelName(string saveDirectory, string newName)
        {
            string levelDatPath = Path.Combine(saveDirectory, "level.dat");
            byte[] originalBytes = File.ReadAllBytes(levelDatPath);

            try
            {
                NbtCompound root;
                using (var fileStream = new MemoryStream(originalBytes))
                using (var dataStream = CreateReadStream(fileStream))
                using (var reader = new BinaryReader(dataStream, Encoding.UTF8, leaveOpen: false))
                {
                    root = ReadRootCompound(reader);
                }

                if (root.TryGetValue("Data", out var dataTag) && dataTag is NbtCompound data)
                {
                    data["LevelName"] = newName;
                }
                else
                {
                    root["Data"] = new NbtCompound { ["LevelName"] = newName };
                }

                using var outStream = File.Create(levelDatPath);
                using var gzipStream = new GZipStream(outStream, CompressionMode.Compress);
                using var writer = new BinaryWriter(gzipStream, Encoding.UTF8, leaveOpen: false);

                WriteRootCompound(writer, root);
            }
            catch
            {
                File.WriteAllBytes(levelDatPath, originalBytes);
                throw;
            }
        }

        public void RenameSave(string saveDirectory, string newName)
        {
            if (!Directory.Exists(saveDirectory))
                throw new DirectoryNotFoundException($"Save directory not found: {saveDirectory}");

            WriteLevelName(saveDirectory, newName);

            string parentDir = Path.GetDirectoryName(saveDirectory);
            string newPath = Path.Combine(parentDir, newName);

            if (Directory.Exists(newPath))
                throw new IOException($"Target directory already exists: {newPath}");

            Directory.Move(saveDirectory, newPath);
        }

        public void BackupSave(string saveDirectory)
        {
            if (!Directory.Exists(saveDirectory))
                throw new DirectoryNotFoundException($"Save directory not found: {saveDirectory}");

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string saveName = Path.GetFileName(saveDirectory);
            string parentDir = Path.GetDirectoryName(saveDirectory);
            string backupPath = Path.Combine(parentDir, $"{saveName}_backup_{timestamp}");

            if (Directory.Exists(backupPath))
                throw new IOException($"Backup directory already exists: {backupPath}");

            CopyDirectoryRecursive(saveDirectory, backupPath);
        }

        private static void CopyDirectoryRecursive(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile);
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectoryRecursive(dir, destSubDir);
            }
        }

        public class SaveInfo
        {
            public string Name { get; set; }
            public string FilePath { get; set; }
            public long LastPlayed { get; set; }
            public string Icon { get; set; }
        }

        #region NBT Parser

        private static Stream CreateReadStream(Stream stream)
        {
            Span<byte> header = stackalloc byte[2];
            var read = stream.Read(header);
            stream.Position = 0;

            var isGzip = read == 2 && header[0] == 0x1F && header[1] == 0x8B;
            if (isGzip)
                return new GZipStream(stream, CompressionMode.Decompress);

            return stream;
        }

        private static NbtCompound ReadRootCompound(BinaryReader reader)
        {
            var tagType = reader.ReadByte();
            if (tagType != NbtTagType.Compound)
                throw new InvalidDataException($"Expected root compound tag, but found type {tagType}.");

            ReadString(reader);
            return ReadCompoundPayload(reader);
        }

        private static void WriteRootCompound(BinaryWriter writer, NbtCompound root)
        {
            writer.Write(NbtTagType.Compound);
            WriteString(writer, string.Empty);
            WriteCompoundPayload(writer, root);
        }

        private static NbtCompound ReadCompoundPayload(BinaryReader reader)
        {
            var compound = new NbtCompound();

            while (true)
            {
                var tagType = reader.ReadByte();
                if (tagType == NbtTagType.End)
                    return compound;

                var name = ReadString(reader);
                compound[name] = ReadTagPayload(reader, tagType);
            }
        }

        private static object ReadTagPayload(BinaryReader reader, byte tagType)
        {
            return tagType switch
            {
                NbtTagType.Byte => (long)reader.ReadByte(),
                NbtTagType.Short => (long)ReadInt16BigEndian(reader),
                NbtTagType.Int => (long)ReadInt32BigEndian(reader),
                NbtTagType.Long => ReadInt64BigEndian(reader),
                NbtTagType.Float => ReadFloatBigEndian(reader),
                NbtTagType.Double => ReadDoubleBigEndian(reader),
                NbtTagType.String => ReadString(reader),
                NbtTagType.List => ReadListPayload(reader),
                NbtTagType.Compound => ReadCompoundPayload(reader),
                NbtTagType.IntArray => ReadIntArrayPayload(reader),
                NbtTagType.LongArray => ReadLongArrayPayload(reader),
                _ => throw new InvalidDataException($"Unsupported NBT tag type {tagType}.")
            };
        }

        private static object ReadListPayload(BinaryReader reader)
        {
            var elementType = reader.ReadByte();
            var length = ReadInt32BigEndian(reader);
            if (length < 0)
                throw new InvalidDataException("NBT list length cannot be negative.");

            var items = new object[length];
            for (var i = 0; i < length; i++)
                items[i] = ReadTagPayload(reader, elementType);

            return items;
        }

        private static int[] ReadIntArrayPayload(BinaryReader reader)
        {
            var length = ReadInt32BigEndian(reader);
            if (length < 0)
                throw new InvalidDataException("NBT int array length cannot be negative.");

            var array = new int[length];
            for (var i = 0; i < length; i++)
                array[i] = ReadInt32BigEndian(reader);

            return array;
        }

        private static long[] ReadLongArrayPayload(BinaryReader reader)
        {
            var length = ReadInt32BigEndian(reader);
            if (length < 0)
                throw new InvalidDataException("NBT long array length cannot be negative.");

            var array = new long[length];
            for (var i = 0; i < length; i++)
                array[i] = ReadInt64BigEndian(reader);

            return array;
        }

        private static void WriteCompoundPayload(BinaryWriter writer, NbtCompound compound)
        {
            foreach (var entry in compound)
                WriteNamedTag(writer, entry.Key, entry.Value);

            writer.Write(NbtTagType.End);
        }

        private static void WriteNamedTag(BinaryWriter writer, string name, object value)
        {
            switch (value)
            {
                case string text:
                    writer.Write(NbtTagType.String);
                    WriteString(writer, name);
                    WriteString(writer, text);
                    break;
                case long longVal:
                    writer.Write(NbtTagType.Long);
                    WriteString(writer, name);
                    WriteInt64BigEndian(writer, longVal);
                    break;
                case int intVal:
                    writer.Write(NbtTagType.Int);
                    WriteString(writer, name);
                    WriteInt32BigEndian(writer, intVal);
                    break;
                case double doubleVal:
                    writer.Write(NbtTagType.Double);
                    WriteString(writer, name);
                    WriteDoubleBigEndian(writer, doubleVal);
                    break;
                case NbtCompound compound:
                    writer.Write(NbtTagType.Compound);
                    WriteString(writer, name);
                    WriteCompoundPayload(writer, compound);
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported NBT value type '{value.GetType().FullName}'.");
            }
        }

        private static string ReadString(BinaryReader reader)
        {
            var length = ReadUInt16BigEndian(reader);
            var bytes = reader.ReadBytes(length);
            if (bytes.Length != length)
                throw new EndOfStreamException("Unexpected end of stream while reading NBT string.");

            return Encoding.UTF8.GetString(bytes);
        }

        private static void WriteString(BinaryWriter writer, string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            if (bytes.Length > ushort.MaxValue)
                throw new InvalidOperationException("NBT string length exceeds UInt16.MaxValue.");

            WriteUInt16BigEndian(writer, (ushort)bytes.Length);
            writer.Write(bytes);
        }

        private static int ReadInt32BigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(int)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToInt32(bytes);
        }

        private static void WriteInt32BigEndian(BinaryWriter writer, int value)
        {
            Span<byte> bytes = stackalloc byte[sizeof(int)];
            BitConverter.TryWriteBytes(bytes, value);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            writer.Write(bytes);
        }

        private static short ReadInt16BigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(short)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToInt16(bytes);
        }

        private static long ReadInt64BigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(long)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToInt64(bytes);
        }

        private static void WriteInt64BigEndian(BinaryWriter writer, long value)
        {
            Span<byte> bytes = stackalloc byte[sizeof(long)];
            BitConverter.TryWriteBytes(bytes, value);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            writer.Write(bytes);
        }

        private static float ReadFloatBigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(float)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToSingle(bytes);
        }

        private static double ReadDoubleBigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(double)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToDouble(bytes);
        }

        private static void WriteDoubleBigEndian(BinaryWriter writer, double value)
        {
            Span<byte> bytes = stackalloc byte[sizeof(double)];
            BitConverter.TryWriteBytes(bytes, value);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            writer.Write(bytes);
        }

        private static ushort ReadUInt16BigEndian(BinaryReader reader)
        {
            Span<byte> bytes = stackalloc byte[sizeof(ushort)];
            reader.ReadExactly(bytes);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            return BitConverter.ToUInt16(bytes);
        }

        private static void WriteUInt16BigEndian(BinaryWriter writer, ushort value)
        {
            Span<byte> bytes = stackalloc byte[sizeof(ushort)];
            BitConverter.TryWriteBytes(bytes, value);
            if (BitConverter.IsLittleEndian) bytes.Reverse();
            writer.Write(bytes);
        }

        private sealed class NbtCompound : Dictionary<string, object>
        {
        }

        private static class NbtTagType
        {
            public const byte End = 0;
            public const byte Byte = 1;
            public const byte Short = 2;
            public const byte Int = 3;
            public const byte Long = 4;
            public const byte Float = 5;
            public const byte Double = 6;
            public const byte ByteArray = 7;
            public const byte String = 8;
            public const byte List = 9;
            public const byte Compound = 10;
            public const byte IntArray = 11;
            public const byte LongArray = 12;
        }

        #endregion
    }
}
