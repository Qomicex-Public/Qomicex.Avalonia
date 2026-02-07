using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static Qomicex.Core.Modules.Helpers.Installers.InstallerBase;

namespace Qomicex.Core.Modules.Helpers.Installers
{
    public class ForgeInstaller: InstallerBase,IInstaller
    {
        private string BaseUrl;
        private List<SourcesList> SourceMappings;
        public int SourceId;
        public string ResolveUrl(string originalUrl) 
        { 
            var mapping = SourceMappings.FirstOrDefault(m => m.Original == originalUrl); 
            return mapping.Default ?? originalUrl; 
        }
        private string gameDir;
        private string gameVersion;
        private string _installerPath = string.Empty;
        private string _mainJarPath = string.Empty;

        public ForgeInstaller(int sourceId, string gameDir, string gameVersion) 
        {
            SourceId = sourceId;
            SourceMappings = new List<SourcesList>();
            if (sourceId == (int)DownloadSource.Bmclapi) 
            { 
                BaseUrl = "https://bmclapi2.bangbang93.com/maven"; 
                SourceMappings = new List<SourcesList> 
                { 
                    new SourcesList { Original = "https://maven.minecraftforge.net", Default = BaseUrl }, 
                    new SourcesList { Original = "https://files.minecraftforge.net/maven", Default = BaseUrl }, 
                    new SourcesList { Original = "https://libraries.minecraft.net", Default = BaseUrl } 
                }; 
            } 
            else 
            { 
                BaseUrl = "https://maven.minecraftforge.net"; 
            }
            this.gameDir = gameDir;
            this.gameVersion = gameVersion;
        }
        public async void InstallAsync(string versionId, string inheritsFromJson, string javaPath, string forgeInstallerPath, string? para3, string? para4)
        {
            _installerPath = forgeInstallerPath;
            _mainJarPath = Path.Combine(this.gameVersion, "versions", this.gameVersion, $"{this.gameVersion}.jar");
            if (IsLegacyForgeInstaller(forgeInstallerPath))
                InstallLegacyForge(versionId, inheritsFromJson, javaPath, forgeInstallerPath);
            else
                InstallForge(versionId, inheritsFromJson, javaPath, forgeInstallerPath);
            return;
        }

        private async void InstallForge(string versionId, string inheritsFromJson, string javaPath, string forgeInstallerPath)
        {
            //初始化回滚列表
            List<string> backFiles = new List<string>();
            List<string> backDirs = new List<string>();

            //读取Forge安装器内容
            var jsonData = string.Empty;
            var installProfileData = string.Empty;
            byte[] clientLzma;
            try
            {
                jsonData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "version.json"));
                installProfileData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "install_profile.json"));
                clientLzma = GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "data/client.lzma");

                if (string.IsNullOrEmpty(jsonData)) 
                    throw new FileLoadException("提取的version.json内容为空");
                if (string.IsNullOrEmpty(installProfileData))
                    throw new FileLoadException("提取的install_profile.json内容为空");
                if (clientLzma.Length == 0) 
                    throw new FileLoadException("提取的client.lzma文件大小为0");
            }
            catch (Exception e)
            {
                throw new Exception("读取Forge安装器内容失败，请检查安装器文件是否正确",e);
            }

            var installProfileJson = JObject.Parse(installProfileData!);

            //处理Json
            try
            {
                //检查安装器
                string profileName = installProfileJson["profile"]?.ToString() ?? string.Empty;
                if (profileName != "forge")
                {
                    throw new Exception("安装器版本不正确，请检查安装器文件是否正确");
                }

                var forgeVersion = installProfileJson["version"]?.ToString().Split("-")[2];

                //生成版本Json
                var versionData = JObject.Parse(jsonData!);
                versionData["id"] = versionId;
                versionData["inheritsFrom"] = this.gameVersion;
                jsonData = versionData.ToString();

                //合并版本Json
                if (!string.IsNullOrEmpty(inheritsFromJson))
                {
                    jsonData = MergeVersionJson(inheritsFromJson, jsonData, versionId);
                }
                else
                {
                    string jsonPath = Path.Combine(this.gameDir, "versions", this.gameVersion, $"{this.gameVersion}.json");
                    if (File.Exists(jsonPath))
                    {
                        string inheritsFromVerData = File.ReadAllText(jsonPath);
                        jsonData = MergeVersionJson(inheritsFromVerData, jsonData, versionId);
                    }
                    else
                    {
                        Debug.WriteLine("依赖版本JSON不存在，直接写出版本文件");
                    }
                }
                

                //写出版本Json
                var versionDir = Path.Combine(this.gameDir, "versions", versionId);
                if (!Directory.Exists(versionDir))
                {
                    Directory.CreateDirectory(versionDir);
                    backDirs.Add(versionDir);
                }
                string targetJsonPath = Path.Combine(versionDir, $"{versionId}.json");
                File.WriteAllText(targetJsonPath, jsonData);
                backFiles.Add(targetJsonPath);
            }
            catch (Exception e)
            {
                throw new Exception("生成版本Json失败", e);
            }

            //写出客户端LZMA
            var lzmaDir = Path.Combine(this.gameDir, "libraries", "net", "minecraftforge", "forge", $"{this.gameVersion}-{versionId}");
            if (!Directory.Exists(lzmaDir))
            {
                Directory.CreateDirectory(lzmaDir);
                backDirs.Add(lzmaDir);
            }

            string clientLzmaPath = Path.Combine(lzmaDir, "client.lama");
            backFiles.Add(clientLzmaPath);
            try
            {
                //写入client.lzma文件: {clientLzmaPath}
                File.WriteAllBytes(clientLzmaPath, clientLzma);
            }
            catch (Exception ex)
            {
                BackInstall(backFiles, backDirs);
                throw new Exception($"写出LZMA失败: {ex.Message}");
            }

            //更新install_profile.json中的BINPATCH路径
            string binPatchPath = $"\"{Path.Combine(this.gameDir, "libraries", "net", "minecraftforge", "forge", $"{this.gameVersion}-{versionId}", "client.lzma")}\"";
            Debug.WriteLine($"更新install_profile.json的BINPATCH路径为: {binPatchPath}");
            installProfileJson["data"]!["BINPATCH"]!["client"] = binPatchPath;

            //解压Forge Jar
            //提取并写入Forge主Jar文件
            var jarMavenPath = MavenToPath(installProfileJson["path"]?.ToString()!);
            var forgeJar = GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, $@"maven/{jarMavenPath}");
            var jarFullPath = Path.Combine(this.gameDir, "libraries", jarMavenPath);
            var jarDir = Path.GetDirectoryName(jarFullPath);

            if (!Directory.Exists(jarDir))
            {
                Directory.CreateDirectory(jarDir!);
                backDirs.Add(jarDir!);
            }

            backFiles.Add(jarFullPath);
            File.WriteAllBytes(jarFullPath, forgeJar);

            //下载缺失lib
            var libs = GetMissForgeLibraries(forgeInstallerPath, versionId);
            Debug.WriteLine($"发现 {libs.Count} 个缺失的库文件");
            foreach (var lib in libs)
            {
                Debug.WriteLine($"下载库文件: {lib.Name} -> {lib.Path}");
                try
                {
                    await DownloadFileAsync(lib.Url, lib.Path);
                    Debug.WriteLine($"库文件 {lib.Name} 下载成功");
                }
                catch (Exception e)
                {
                    Debug.WriteLine($"下载库文件失败，触发回滚: {e.Message}");
                    BackInstall(backFiles, backDirs);
                    throw new Exception($"下载缺失的库文件失败: {lib.Path}\n{e.Message}");
                }
            }

            //Processor后处理
            var processors = installProfileJson["processors"] as JArray;
            if (processors != null && processors.Count > 0)
            {
                Debug.WriteLine($"开始执行Processor后处理，共 {processors.Count} 个处理器");
                foreach (var processor in processors)
                {
                    var processorObj = (JObject)processor;
                    string processorJar = processorObj["jar"]?.ToString() ?? "未知";
                    Debug.WriteLine($"处理Processor: {processorJar}");

                    //跳过服务端处理器
                    if (processorObj.ContainsKey("sides") && processorObj["sides"]?.ToString() == "server")
                    {
                        Debug.WriteLine("该Processor为服务端专用，跳过执行");
                        continue;
                    }

                    try
                    {
                        await RunProcessor(installProfileJson, processorObj, versionId, this.gameDir, javaPath);
                        Debug.WriteLine($"Processor {processorJar} 执行成功");
                    }
                    catch (Exception ex)
                    {
                        BackInstall(backFiles, backDirs);
                        throw new Exception($"处理器执行失败: {processorJar}\n{ex.Message}");
                    }
                }
            }
            else
            {
                Debug.WriteLine("未找到processors节点，跳过Processor后处理");
            }

            Debug.WriteLine($"高版本Forge安装成功 - 版本ID: {versionId}");
        }
        private async void InstallLegacyForge(string versionId, string inheritsFromJson, string javaPath, string forgeInstallerPath)
        {
            //初始化回滚列表
            List<string> backFiles = new List<string>();
            List<string> backDirs = new List<string>();

            //读取Forge安装器内容
            var jsonData = string.Empty;
            var installProfileData = string.Empty;
            byte[] clientLzma;
            try
            {
                jsonData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "version.json"));
                installProfileData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "install_profile.json"));
                clientLzma = GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "data/client.lzma");

                if (string.IsNullOrEmpty(jsonData))
                    throw new FileLoadException("提取的version.json内容为空");
                if (string.IsNullOrEmpty(installProfileData))
                    throw new FileLoadException("提取的install_profile.json内容为空");
                if (clientLzma.Length == 0)
                    throw new FileLoadException("提取的client.lzma文件大小为0");
            }
            catch (Exception e)
            {
                throw new Exception("读取Forge安装器内容失败，请检查安装器文件是否正确", e);
            }

            var installProfileJson = JObject.Parse(installProfileData!);

            //处理Json
            try
            {
                //检查安装器
                string profileName = installProfileJson["profile"]?.ToString() ?? string.Empty;
                if (profileName != "forge")
                {
                    throw new Exception("安装器版本不正确，请检查安装器文件是否正确");
                }

                var forgeVersion = installProfileJson["version"]?.ToString().Split("-")[2];

                //生成版本Json
                var versionData = JObject.Parse(jsonData!);
                versionData["id"] = versionId;
                versionData["inheritsFrom"] = this.gameVersion;
                jsonData = versionData.ToString();

                //合并版本Json
                if (!string.IsNullOrEmpty(inheritsFromJson))
                {
                    jsonData = MergeVersionJson(inheritsFromJson, jsonData, versionId);
                }
                else
                {
                    string jsonPath = Path.Combine(this.gameDir, "versions", this.gameVersion, $"{this.gameVersion}.json");
                    if (File.Exists(jsonPath))
                    {
                        string inheritsFromVerData = File.ReadAllText(jsonPath);
                        jsonData = MergeVersionJson(inheritsFromVerData, jsonData, versionId);
                    }
                    else
                    {
                        Debug.WriteLine("依赖版本JSON不存在，直接写出版本文件");
                    }
                }


                //写出版本Json
                var versionDir = Path.Combine(this.gameDir, "versions", versionId);
                if (!Directory.Exists(versionDir))
                {
                    Directory.CreateDirectory(versionDir);
                    backDirs.Add(versionDir);
                }
                string targetJsonPath = Path.Combine(versionDir, $"{versionId}.json");
                File.WriteAllText(targetJsonPath, jsonData);
                backFiles.Add(targetJsonPath);
            }
            catch (Exception e)
            {
                throw new Exception("生成版本Json失败", e);
            }

            //解压Forge Jar
            //提取并写入Forge主Jar文件
            var jarMavenPath = MavenToPath(installProfileJson["path"]?.ToString()!);
            var forgeJar = GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, $@"maven/{jarMavenPath}");
            var jarFullPath = Path.Combine(this.gameDir, "libraries", jarMavenPath);
            var jarDir = Path.GetDirectoryName(jarFullPath);

            if (!Directory.Exists(jarDir))
            {
                Directory.CreateDirectory(jarDir!);
                backDirs.Add(jarDir!);
            }

            backFiles.Add(jarFullPath);
            File.WriteAllBytes(jarFullPath, forgeJar);

            //下载缺失lib
            var libs = GetMissForgeLibraries(forgeInstallerPath, versionId);
            Debug.WriteLine($"发现 {libs.Count} 个缺失的库文件");
            foreach (var lib in libs)
            {
                Debug.WriteLine($"下载库文件: {lib.Name} -> {lib.Path}");
                try
                {
                    await DownloadFileAsync(lib.Url, lib.Path);
                    Debug.WriteLine($"库文件 {lib.Name} 下载成功");
                }
                catch (Exception e)
                {
                    Debug.WriteLine($"下载库文件失败，触发回滚: {e.Message}");
                    BackInstall(backFiles, backDirs);
                    throw new Exception($"下载缺失的库文件失败: {lib.Path}\n{e.Message}");
                }
            }
            Debug.WriteLine($"旧版本Forge安装成功 - 版本ID: {versionId}");
        }
        public bool IsLegacyForgeInstaller(string forgeInstallerPath)
        {
            var installProfileData = string.Empty;
            try
            {
                installProfileData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "install_profile.json"));
                if (string.IsNullOrEmpty(installProfileData))
                {
                    throw new Exception("install_profile.json内容为空");
                }
            }
            catch (Exception e)
            {
                throw new Exception("读取Forge安装器内容失败，请检查安装器文件是否正确", e);
            }

            try
            {
                var installProfileJson = JObject.Parse(installProfileData!);
                string profileName = installProfileJson["profile"]?.ToString() ?? string.Empty;

                if (profileName != "forge")
                {
                    throw new Exception("安装器版本不正确，请检查安装器文件是否正确");
                }

                bool hasProcessors = installProfileJson.ContainsKey("processors") && installProfileJson["processors"]?.Count() > 0;
                return !hasProcessors;
            }
            catch (Exception e)
            {
                throw new Exception ("获取安装器标识失败",e);
            }
        }

        private void BackInstall(List<string> files, List<string> dirs)
        {
            //删除文件,回滚安装
            int deletedFileCount = 0;
            foreach (var file in files)
            {
                if (File.Exists(file))
                {
                    try
                    {
                        File.Delete(file);
                        Debug.WriteLine($"回滚删除文件: {file}");
                        deletedFileCount++;
                    }
                    catch (Exception e)
                    {
                        Debug.WriteLine($"回滚删除文件失败: {file}, 原因: {e.Message}");
                    }
                }
                else
                {
                    Debug.WriteLine($"回滚文件不存在，跳过: {file}");
                }
            }

            //删除目录
            int deletedDirCount = 0;
            foreach (var dir in dirs)
            {
                if (Directory.Exists(dir))
                {
                    try
                    {
                        Directory.Delete(dir, true);
                        Debug.WriteLine($"回滚删除目录: {dir}");
                        deletedDirCount++;
                    }
                    catch (Exception e)
                    {
                        Debug.WriteLine($"回滚删除目录失败: {dir}, 原因: {e.Message}");
                    }
                }
                else
                {
                    Debug.WriteLine($"回滚目录不存在，跳过: {dir}");
                }
            }

            Debug.WriteLine($"回滚操作完成 - 成功删除 {deletedFileCount}/{files.Count} 个文件，{deletedDirCount}/{dirs.Count} 个目录");
        }

        /// <summary>
        /// 获取缺失的 Forge 库文件列表
        /// </summary>
        /// <param name="forgeInstallerPath">Forge安装器路径</param>
        /// <param name="versionId">版本ID</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<LocalResourceHelper.MissFileData> GetMissForgeLibraries(string forgeInstallerPath, string versionId)
        {
            //读取Forge安装器内容
            var versionData = string.Empty;
            var installProfileData = string.Empty;
            try
            {
                versionData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "version.json"));
                installProfileData = Encoding.UTF8.GetString(GeneralHelper.ReadSpecifyFileFromZip(forgeInstallerPath, "install_profile.json"));
            }
            catch
            {
                throw new Exception("读取Forge安装器内容失败，请检查安装器文件是否正确");
            }


            //获取缺失 libs
            var libs = LocalResourceHelper.GetLibraries(installProfileData!);
            libs.AddRange(LocalResourceHelper.GetLibraries(versionData!));
            libs = LocalResourceHelper.CheckLibsVer(libs);

            var missFiles = new List<LocalResourceHelper.MissFileData>();
            foreach (var lib in libs)
            {
                var libPath = Path.Combine(this.gameDir, "libraries", lib.Path);
                if (!File.Exists(libPath))
                {
                    var url = string.Empty;
                    if (!string.IsNullOrEmpty(lib.Url))
                        if (SourceId != 0)
                            url = ResolveUrl(lib.Url);
                        else url = lib.Url;
                    else
                        url = $"{BaseUrl}/{lib.Path}";

                    missFiles.Add(new LocalResourceHelper.MissFileData
                    {
                        Name = $"{lib.Name}-{lib.Version}.jar",
                        Path = libPath,
                        Url = url,
                        Sha1 = lib.Hash
                    });
                }
            }
            return missFiles;
        }

        //执行Processor
        private async Task RunProcessor(JObject ipObj, JObject processor, string versionId, string gameDir, string javaPath)
        {
            if (processor == null)
            {
                //Processor对象为空，跳过执行
                return;
            }
            string separator = OperatingSystem.IsWindows() ? ";" : ":";

            string processorJar = processor["jar"]?.ToString() ?? "未知Jar";

            //检查构造是否已完成
            Debug.WriteLine("检查Processor输出文件是否已存在且校验通过");
            var outputPaths = ReplaceOutputs(ipObj, processor, gameDir);
            foreach (var output in outputPaths)
            {
                string rawKey = output.Key.TrimEnd(']').TrimStart('[');
                string libMavenPath = MavenToPath(rawKey);
                string filePath = Path.Combine(this.gameDir, "libraries", libMavenPath);
                filePath = filePath.Substring(0, filePath.Length - 4);
                filePath = filePath.Contains("@") ? filePath.Replace("@", ".") : $"{filePath}.jar";
                string fileSha1 = output.Value.Trim('\'');

                Debug.WriteLine($"校验文件: {filePath}，预期SHA1: {fileSha1}");
                if (File.Exists(filePath))
                {
                    Debug.WriteLine("文件已存在，开始SHA1校验");
                    var result = GeneralHelper.VerifyFileSha1(filePath, fileSha1);
                    if (result)
                    {
                        Debug.WriteLine("文件校验通过，跳过Processor执行");
                        return;
                    }
                    Debug.WriteLine("文件校验失败，需要重新执行Processor");
                }
                else
                {
                    Debug.WriteLine("文件不存在，需要执行Processor生成");
                }
            }

            //处理Processor依赖Jar
            Debug.WriteLine("处理Processor依赖Jar文件");
            var jar = processor["jar"]?.ToString();
            if (string.IsNullOrEmpty(jar))
            {
                throw new Exception("Processor Jar路径未定义");
            }

            var jarParts = jar.Split(':');
            if (jarParts.Length < 3)
            {
                throw new Exception($"Processor Jar格式错误: {jar}");
            }

            string jarPath = Path.Combine(gameDir, "libraries",
                jarParts[0].Replace(".", "/"),
                jarParts[1],
                jarParts[2],
                $"{jarParts[1]}-{jarParts[2]}.jar");
            Debug.WriteLine($"Processor依赖Jar路径: {jarPath}");

            if (!File.Exists(jarPath))
            {
                Debug.WriteLine("依赖Jar不存在，尝试下载");
                string downloadUrl = $"{BaseUrl}/{jarParts[0].Replace(".", "/")}/{jarParts[1]}/{jarParts[2]}/{jarParts[1]}-{jarParts[2]}.jar";
                try
                {
                    await DownloadFileAsync(downloadUrl, jarPath);
                    Debug.WriteLine($"依赖Jar下载成功: {jarPath}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"下载缺失的库文件失败: {jarPath}\n{ex.Message}");
                }
            }

            //构造classpath
            Debug.WriteLine("构造Processor执行的classpath");
            string cps = string.Empty;
            var classpathArr = processor["classpath"] as JArray;
            if (classpathArr == null || classpathArr.Count == 0)
            {
                Debug.WriteLine("Processor的classpath为空");
            }
            else
            {
                foreach (var cp in classpathArr)
                {
                    string cpStr = cp.ToString();
                    var cpParts = cpStr.Split(':');
                    if (cpParts.Length < 3)
                    {
                        throw new Exception($"Classpath格式错误: {cpStr}");
                    }

                    string cpJarPath = Path.Combine(gameDir, "libraries",
                        cpParts[0].Replace(".", "/"),
                        cpParts[1],
                        cpParts[2],
                        $"{cpParts[1]}-{cpParts[2]}.jar");
                    Debug.WriteLine($"处理classpath依赖: {cpJarPath}");

                    if (!File.Exists(cpJarPath))
                    {
                        Debug.WriteLine("classpath依赖不存在，尝试下载");
                        string downloadUrl = $"{BaseUrl}/{cpParts[0].Replace(".", "/")}/{cpParts[1]}/{cpParts[2]}/{cpParts[1]}-{cpParts[2]}.jar";
                        try
                        {
                            await DownloadFileAsync(downloadUrl, cpJarPath);
                            Debug.WriteLine($"classpath依赖下载成功: {cpJarPath}");
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"下载缺失的库文件失败: {cpJarPath}\n{ex.Message}");
                        }
                    }
                    cps += $"{cpJarPath};";
                }
                cps = cps.TrimEnd(';');
                Debug.WriteLine($"构造完成的classpath: {cps}");
            }

            //构造arguments
            Debug.WriteLine("构造Processor执行参数");
            string args = string.Empty;
            var argsArr = processor["args"] as JArray;
            if (argsArr != null && argsArr.Count > 0)
            {
                foreach (var arg in argsArr)
                {
                    args += $"{arg} ";
                }
                args = args.TrimEnd(' ');
                Debug.WriteLine($"替换前的参数: {args}");
                args = ReplaceArguments(ipObj, args);
                Debug.WriteLine($"替换后的参数: {args}");
            }
            else
            {
                Debug.WriteLine("Processor的args为空");
            }

            //获取主类并执行
            Debug.WriteLine($"获取Jar主类: {jarPath}");
            var mainClass = GetJarMainClass(jarPath);
            if (string.IsNullOrEmpty(mainClass))
            {
                throw new Exception($"无法获取Jar主类: {jarPath}");
            }
            Debug.WriteLine($"Jar主类: {mainClass}");

            string command = $"-cp \"{cps}{separator}{jarPath}\" {mainClass} {args}";
            Debug.WriteLine($"执行Processor命令: {javaPath} {command}");
            if (RunInstallProcess(command, javaPath) != 0)
            {
                throw new Exception($"Processor执行失败，命令: {javaPath} {command}");
            }

            //校验输出文件
            Debug.WriteLine("Processor执行完成，校验输出文件");
            outputPaths = ReplaceOutputs(ipObj, processor, gameDir);
            foreach (var output in outputPaths)
            {
                string rawKey = output.Key.TrimEnd(']').TrimStart('[');
                string libMavenPath = MavenToPath(rawKey);
                string filePath = Path.Combine(this.gameDir, "libraries", libMavenPath);
                filePath = filePath.Substring(0, filePath.Length - 4);
                filePath = filePath.Contains("@") ? filePath.Replace("@", ".") : $"{filePath}.jar";
                string fileSha1 = output.Value.Trim('\'');

                Debug.WriteLine($"校验文件: {filePath}，预期SHA1: {fileSha1}");
                if (!File.Exists(filePath))
                {
                    throw new Exception($"Processor执行失败: 输出文件不存在 - {filePath}");
                }

                var result = GeneralHelper.VerifyFileSha1(filePath, fileSha1);
                if (!result)
                {
                    throw new Exception($"输出文件SHA1不匹配: {filePath}");
                }
                Debug.WriteLine("输出文件校验通过");
            }

            Debug.WriteLine($"Processor {processorJar} 执行成功");
        }

        private Dictionary<string, string> ReplaceOutputs(JObject ipObj, JObject processor, string gameDir)
        {
            Debug.WriteLine("解析并替换Processor输出文件路径");
            var outputs = new Dictionary<string, string>();

            if (processor["outputs"] == null)
            {
                Debug.WriteLine("Processor的outputs节点为空，返回空字典");
                return outputs;
            }
            foreach (var output in processor["outputs"]!)
            {
                var prop = (JProperty)output;
                string key = prop.Name;
                string value = prop.Value!.ToString();
                Debug.WriteLine($"原始输出配置: {key}={value}");

                string replacedStr = ReplaceArguments(ipObj, $"{key}={value}");
                var splitArr = replacedStr.Split('=');
                if (splitArr.Length != 2)
                {
                    Debug.WriteLine($"替换后的输出格式错误: {replacedStr}，跳过该配置");
                    continue;
                }

                outputs[splitArr[0]] = splitArr[1];
                Debug.WriteLine($"替换后输出配置: {splitArr[0]}={splitArr[1]}");
            }
            Debug.WriteLine($"解析完成 {outputs.Count} 个输出配置");
            return outputs;
        }

        private string ReplaceArguments(JObject ipObj, string args)
        {
            Debug.WriteLine($"替换前的参数: {args}");

            //替换data节点中的变量
            if (ipObj["data"] != null)
            {
                var dataObj = (JObject)ipObj["data"]!;
                foreach (var prop in dataObj)
                {
                    var name = prop.Key;
                    var value = prop.Value?["client"]?.ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        string placeholder = $"{{{name}}}";
                        if (args.Contains(placeholder))
                        {
                            args = args.Replace(placeholder, value);
                            Debug.WriteLine($"替换变量 {placeholder} -> {value}");
                        }
                    }
                }
            }
            else
            {
                Debug.WriteLine("ipObj的data节点为空，跳过data变量替换");
            }

            //替换固定变量
            var replacements = new Dictionary<string, string>
    {
        { "{MINECRAFT_VERSION}", this.gameVersion },
        { "{MINECRAFT_JAR}", _mainJarPath },
        { "{ROOT}", this.gameDir },
        { "{LIBRARY_DIR}", $"{this.gameDir}/libraries" },
        { "{INSTALLER}", _installerPath },
        { "{SIDE}", "client" }
    };

            foreach (var kvp in replacements)
            {
                if (args.Contains(kvp.Key))
                {
                    args = args.Replace(kvp.Key, kvp.Value);
                    Debug.WriteLine($"替换固定变量 {kvp.Key} -> {kvp.Value}");
                }
            }

            Debug.WriteLine($"替换后的参数: {args}");
            return args;
        }
    }
}
