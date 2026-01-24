using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using static Qomicex.Core.DataModules;
using static Qomicex.Core.DataModules.DataDetails;

namespace Qomicex.Core.Modules.Launcher
{
    public  class Launcher
    {
        public event Action<string>? OnOutput;
        public event Action<string>? OnError;
        public event Action<int>? OnExited;
        public event Action<string>? OnCrashDetected;

        private Process? _process;
        private DateTime _startTime;
        private string? _logFilePath;
        private DateTime _logDate; // 用于判断是否需要换文件

        private void Log(string msg, string level)
        {
            Log(msg);
        }
        /// <summary>
        /// 统一日志写入方法 
        /// </summary>
        private void Log(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            Debug.WriteLine(line);

            if (_logFilePath == null) return;

            try
            {
                // 每天换新文件
                if (DateTime.Now.Date != _logDate)
                {
                    PrepareLogFile(Path.GetDirectoryName(Path.GetDirectoryName(_logFilePath)) ?? ".");
                }

                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
            catch
            {
                Debug.WriteLine("[WARN]写出崩溃日志文件失败");
            }
        }

        /// <summary>
        /// 准备日志文件（按日期）
        /// </summary>
        private void PrepareLogFile(string gameDir)
        {
            string logDir = Path.Combine(gameDir, "logs");
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

            _logDate = DateTime.Now.Date;
            _logFilePath = Path.Combine(logDir, $"launcher-{_logDate:yyyy-MM-dd}.log");

            if (!File.Exists(_logFilePath))
            {
                File.WriteAllText(_logFilePath, $"==== 创建日志文件 {DateTime.Now:yyyy-MM-dd HH:mm:ss} ====\n");
            }
        }

        private void CleanupOldCrashReports(string gameDir, int days = 3)
        {
            string crashDir = Path.Combine(gameDir, "crash-reports");
            if (!Directory.Exists(crashDir)) return;

            var cutoff = DateTime.Now.AddDays(-days);
            var oldReports = Directory.GetFiles(crashDir, "*.txt")
                .Where(f => File.GetLastWriteTime(f) < cutoff);

            foreach (var file in oldReports)
            {
                try
                {
                    File.Delete(file);
                    Debug.WriteLine($"已删除过期崩溃日志: {file}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"删除崩溃日志失败: {file}, 错误: {ex.Message}");
                }
            }
        }

        public bool Launch(LauncherParam param)
        {
            try
            {
                // ------------------ 准备日志文件 ------------------
                string logDir = Path.Combine(param.GameDir, "logs");
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

                _logFilePath = Path.Combine(logDir, "launcher.log");
                File.AppendAllText(_logFilePath,
                    $"\n\n========== 启动游戏 {param.Version} ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ==========\n");

                // ------------------ 启动前检查 ------------------
                //检查Java版本
                var majorVersion = Helpers.GeneralHelper.GetMinecraftRequireJavaVersion(param.Version, param.GameDir);
                var currentJavaVersion = Helpers.GeneralHelper.GetNormalizedMajorVersion(Helpers.GeneralHelper.GetJavaVersion(param.Java.Path));
                Log($"当前Java版本ID: {currentJavaVersion}, Minecraft版本要求的Java版本: {majorVersion}", LogLevels.INFO);
                if (majorVersion != "Unknown" && currentJavaVersion < int.Parse(majorVersion))
                {
                    string errorMessage = $"当前Java版本({currentJavaVersion})不满足Minecraft版本({param.Version})的要求({majorVersion})。请安装合适的Java版本。";
                    Log(errorMessage, LogLevels.ERROR);
                    throw new Exception(errorMessage);
                }

                //检查内存设置情况
                var physicalMemory = Helpers.MultiPlatforms.SystemMemoryHelper.GetTotalPhysicalMemory();
                if ((int)physicalMemory < int.Parse(param.MaxMemory) || int.Parse(param.MaxMemory) <= 256)
                {
                    Log($"分配的内存({param.MaxMemory}MB)超过了物理内存({physicalMemory}MB)或小于最低要求(256MB)，请检查设置。", LogLevels.ERROR);
                    throw new Exception($"分配的内存({param.MaxMemory}MB)超过了物理内存({physicalMemory}MB)或小于最低要求(256MB)，请检查设置。");
                }


                //解压Natives
                string versionDir = Path.Combine(param.GameDir, "versions", param.Version); //param.GameDir + "\\versions\\" + param.Version
                string jsonPath = Path.Combine(versionDir, $"{param.Version}.json"); //versionDir + "\\" + param.Version + ".json"
                bool IsSuccess = UnzipNatives(jsonPath, param.GameDir, versionDir);
                if (!IsSuccess)
                {
                    Log("解压Natives失败，请检查版本文件或游戏目录是否正确。", LogLevels.ERROR);
                    throw new Exception("解压Natives失败，请检查版本文件或游戏目录是否正确。");
                }


                //获取启动参数
                string paramString = SelectParam(param);

                //启动游戏线程
                _startTime = DateTime.Now;

                _process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = param.Java.Path,
                        Arguments = paramString,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    },
                    EnableRaisingEvents = true
                };

                _process.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        Log("[INFO] " + e.Data);
                        OnOutput?.Invoke(e.Data);
                        CheckForCrash(e.Data);
                    }
                };

                _process.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        Log("[ERR] " + e.Data);
                        OnError?.Invoke(e.Data);
                        CheckForCrash(e.Data);
                    }
                };

                _process.Exited += (s, e) =>
                {
                    Log($"游戏进程退出，代码: {_process.ExitCode}", LogLevels.INFO);
                    OnExited?.Invoke(_process.ExitCode);
                    // 读取崩溃日志
                    string? crashLog = CheckCrashReport(param.GameDir);
                    if (!string.IsNullOrEmpty(crashLog))
                    {
                        OnCrashDetected?.Invoke(crashLog);
                    }
                    CleanupOldCrashReports(param.GameDir, 3);
                };

                _process.Start();
                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                return true;
            }
            catch (Exception ex)
            {
                string errorMessage = $"启动失败: {ex.Message}\n\n详情:\n{ex}";
                Log("[FATAL] " + errorMessage);
                OnError?.Invoke(errorMessage); // 不再强绑 UI
                return false;
            }
        }

        public void KillGame()
        {
            try
            {
                if (_process != null && !_process.HasExited)
                {
                    Log("手动结束游戏进程", LogLevels.INFO);
                    _process.Kill();
                }
            }
            catch (Exception ex)
            {
                Log("结束进程失败: " + ex.Message, LogLevels.ERROR);
                OnError?.Invoke($"结束游戏进程失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 实时检测崩溃日志输出
        /// </summary>
        private void CheckForCrash(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;

            // 关键字判定，尽量减少误报
            if (line.StartsWith("Exception in thread") ||
                line.Contains("A detailed walkthrough of the error") ||
                (line.Contains("java.lang.") && line.Contains("at ")))
            {
                Log("[CRASH-OUT] " + line, LogLevels.INFO);
                OnCrashDetected?.Invoke("检测到可能的崩溃日志输出");
            }
        }

        /// <summary>
        /// 检查 crash-reports 目录
        /// </summary>
        private string? CheckCrashReport(string gameDir)
        {
            string crashDir = Path.Combine(gameDir, "crash-reports");
            if (!Directory.Exists(crashDir)) return null;

            var recent = Directory.GetFiles(crashDir, "*.txt")
                .Where(f => File.GetLastWriteTime(f) >= _startTime.AddSeconds(-2)) // 容错 2 秒
                .OrderByDescending(f => File.GetLastWriteTime(f));

            var latest = recent.FirstOrDefault();
            if (latest != null)
            {
                try
                {
                    string content = File.ReadAllText(latest);
                    Log("[CRASH-REPORT] " + latest, LogLevels.INFO);
                    Log(content, LogLevels.INFO);
                    OnCrashDetected?.Invoke($"检测到崩溃报告: {latest}\n\n{content}");
                    return content;
                }
                catch (Exception ex)
                {
                    Log("读取崩溃报告失败: " + ex.Message, LogLevels.ERROR);
                    OnError?.Invoke($"读取崩溃报告失败: {ex.Message}");
                    return null;
                }
            }
            return null;
        }

        public struct LogLevels
        {
            public const string DEBUG = "DEBUG";
            public const string INFO = "INFO";
            public const string WARN = "WARN";
            public const string ERROR = "ERROR";
            public const string FATAL = "FATAL";
        }

        public class LauncherParam : DataDetails.Launcher
        {
            public string GameDir = string.Empty;
            public string LauncherName = string.Empty;
            public new DataDetails.Java Java = new DataDetails.Java();
            public bool FullScreen = false;
            public string Width = "854";
            public string Height = "480";
        }

        private string ReadVersionJson(string version, string gameDir)
        {
            string jsonPath = Path.Combine(gameDir, "versions", version, $"{version}.json"); //$"{gameDir}\\versions\\{version}\\{version}.json"
            if (File.Exists(jsonPath))
            {
                return File.ReadAllText(jsonPath);
            }
            else
            {
                throw new FileNotFoundException($"Version file not found: {jsonPath}");
            }
        }

        public string SelectParam(LauncherParam param)
        {
            Modules.Helpers.GeneralHelper helper = new Modules.Helpers.GeneralHelper();
            List<string> paramList = new List<string>();
            string jsonContent = string.Empty;
            string inheritsFrom = string.Empty;

            //读取Json文件  
            jsonContent = ReadVersionJson(param.Version, param.GameDir);

            //处理Json
            if (!string.IsNullOrEmpty(jsonContent))
            {
                //设置初始参数
                paramList.Add("-XX:+UseG1GC");
                paramList.Add("-XX:-UseAdaptiveSizePolicy");
                paramList.Add("-XX:-OmitStackTraceInFastThrow");
                paramList.Add("-Dfml.ignoreInvalidMinecraftCertificates=True");
                paramList.Add("-Dfml.ignorePatchDiscrepancies=True");
                paramList.Add("-Dlog4j2.formatMsgNoLookups=true");
                if (!string.IsNullOrEmpty(param.AdditionalParam))
                {
                    paramList.AddRange(param.AdditionalParam.Split(' '));
                }

                //windows适配
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    System.Version os_ver = Environment.OSVersion.Version;
                    if (os_ver.Major >= 10)
                    {
                        paramList.Add("-Dos.name=\"Windows 10\"");
                        paramList.Add("-Dos.version=\"10.0\"");
                    }
                }
                
                paramList.Add($"-Dminecraft.launcher.brand=\"{param.LauncherName}\"");
                paramList.Add("-Dminecraft.launcher.version=23");

                //解析Json
                JObject data = JObject.Parse(jsonContent);
                if (data == null)
                {
                    throw new FileLoadException("Invalid Json file");
                }

                if (data.TryGetValue("inheritsFrom", out JToken? inheritsFromToken))
                {
                    inheritsFrom = inheritsFromToken.ToString();
                }

                string inheritJsonContent = string.Empty;
                string inheritsFromVer = string.Empty;
                if (inheritsFrom != string.Empty)
                {
                    //如果有继承的版本，则获取继承版本的Json内容
                    var versions = helper.SearchVersionsFast(param.GameDir);
                    foreach (var ver in versions)
                    {
                        if (ver == inheritsFrom)
                        {
                            string inheritJsonPath = Path.Combine(param.GameDir, "versions", ver, $"{ver}.json"); //$"{param.GameDir}\\versions\\{ver}\\{ver}.json"
                            if (helper.CheckVersionAvailablity(param.GameDir, ver).Code == (int)State.StateCode.Available)
                            {
                                inheritJsonContent = File.ReadAllText(inheritJsonPath);
                                inheritsFromVer = ver;
                            }
                        }
                    }
                }

                List<string> jvmParams = new List<string>();
                jvmParams.AddRange(GetJVMParams(jsonContent));
                if (!string.IsNullOrEmpty(inheritJsonContent))
                {
                    //如果有继承版本，则获取继承版本的JVM参数
                    jvmParams.AddRange(GetJVMParams(inheritJsonContent));
                }
                jvmParams.RemoveAll(item => paramList.Contains(item));//去除重复的JVM参数
                jvmParams.RemoveAll(p => p.StartsWith("-Dos.version="));
                jvmParams.RemoveAll(p => p.StartsWith("-Dos.name="));

                //处理Java编码
                if (param.Java.VersionID >= 18)
                {
                    jvmParams.RemoveAll(p => p.StartsWith("-Dfile.encoding="));
                }
                else if (param.Java.VersionID > 8)
                {
                    jvmParams.RemoveAll(p => p.StartsWith("-Dstdout.encoding="));
                    jvmParams.RemoveAll(p => p.StartsWith("-Dstderr.encoding="));
                }
                paramList.AddRange(jvmParams);

                //处理Java字符串Bug
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    //写出JavaLaunchWapper
                    if (param.Java.VersionID <= 19)
                    {

                        File.WriteAllBytes(Path.Combine(Path.GetTempPath(), "JavaLaunchWrapper.jar"), Resources.Resources.JavaLaunchWrapper);
                        paramList.Add("-jar");
                        paramList.Add($"\"{Path.Combine(Path.GetTempPath(), "JavaLaunchWrapper.jar")}\"");
                    }
                }

                //拼接 mainClass
                if (data.ContainsKey("mainClass"))
                {
                    var mainClass = data["mainClass"]!.ToString();
                    if (!string.IsNullOrEmpty(mainClass))
                    {
                        paramList.Add(mainClass);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(inheritJsonContent))
                        {
                            //如果有继承版本，则获取继承版本的mainClass
                            var inheritMainClass = JObject.Parse(inheritJsonContent)["mainClass"]?.ToString() ?? throw new Exception("无法找到MainClass");
                            if (!string.IsNullOrEmpty(inheritMainClass))
                            {
                                paramList.Add(inheritMainClass);
                            }
                            else
                            {
                                throw new Exception("mainClass 字段不存在或格式错误");
                            }
                        }
                        else
                        {
                            throw new Exception("mainClass 字段不存在或格式错误");
                        }
                    }
                }

                //获取Game参数
                paramList.AddRange(GetGameParams(jsonContent));
                if (!string.IsNullOrEmpty(inheritJsonContent))
                {
                    //如果有继承版本，则获取继承版本的Game参数
                    paramList.AddRange(GetGameParams(inheritJsonContent));
                }
                paramList.Add("--width");
                paramList.Add(param.Width);
                paramList.Add("--height");
                paramList.Add(param.Height);

                //获取其他参数
                string assetsIndex = string.Empty;
                string uuid = string.Empty;
                string accessToken = string.Empty;

                //获取 assetIndex
                if (JObject.Parse(jsonContent).ContainsKey("assetIndex"))
                {
                    var assetIndexObj = data["assetIndex"] as JObject;
                    assetsIndex = assetIndexObj?["id"]?.ToString() ?? string.Empty;
                }
                else if (JObject.Parse(inheritJsonContent).ContainsKey("assetIndex"))
                {
                    var assetIndexObj = JObject.Parse(inheritJsonContent)["assetIndex"] as JObject;
                    assetsIndex = assetIndexObj?["id"]?.ToString() ?? string.Empty;
                }

                //处理账户
                if (param.Account.LoginMethod == "Legacy")
                {
                    //Tools.Tools tools = new Tools.Tools();
                    uuid = Modules.Helpers.AccountHelper.NameToUuid(param.Account.Name);
                    accessToken = "0";
                }
                else
                {
                    uuid = param.Account.Uuid;
                    accessToken = param.Account.AccessToken;
                }

                //获取ClassPathLibraries
                List<string> classPathLibraries = new List<string>();
                string classPathLibrariesString = string.Empty;
                if (!string.IsNullOrEmpty(inheritJsonContent))
                    classPathLibraries.AddRange(GetClassPathLibraries(inheritJsonContent, param.GameDir));
                classPathLibraries.AddRange(GetClassPathLibraries(jsonContent, param.GameDir));
                string mainJarPath = Path.Combine(param.GameDir, "versions", param.Version, $"{param.Version}.jar");
                if (!File.Exists(mainJarPath))
                {
                    mainJarPath = Path.Combine(param.GameDir, "versions", inheritsFromVer, $"{inheritsFromVer}.jar");
                }
                classPathLibraries.Add(mainJarPath);
                classPathLibrariesString = string.Join(SystemInfoHelper.Separator, classPathLibraries);

                //处理版本隔离路径
                var gameVersionDir = string.Empty;
                if (param.DevideVersion)
                {
                    gameVersionDir = Path.Combine(param.GameDir, "versions", param.Version);
                }
                else
                {
                    gameVersionDir = param.GameDir;
                }

                //处理OptiFine与Forge兼容
                if (paramList.Contains("optifine.OptiFineTweaker"))
                {
                    int index = paramList.IndexOf("optifine.OptiFineTweaker");
                    paramList.RemoveAt(index);
                    paramList.RemoveAt(index - 1);
                    paramList.Add("--tweakClass");
                    paramList.Add("optifine.OptiFineTweaker");
                }
                else if (paramList.Contains("optifine.OptiFineForgeTweaker"))
                {
                    int index = paramList.IndexOf("optifine.OptiFineForgeTweaker");
                    paramList.RemoveAt(index);
                    paramList.RemoveAt(index - 1);
                    paramList.Add("--tweakClass");
                    paramList.Add("optifine.OptiFineForgeTweaker");
                }

                //替换参数
                string paramString = string.Join(" ", paramList);
                paramString = paramString.Replace("${max_memory}", param.MaxMemory)
                    .Replace("${natives_directory}", $"\"{Path.Combine(param.GameDir,"versions", param.Version,$"{param.Version}-natives")}\"")
                    .Replace("${launcher_name}", $"\"{param.LauncherName}\"")
                    .Replace("${classpath_separator}", SystemInfoHelper.Separator)
                    .Replace("${game_assets}", $"\"{Path.Combine(param.GameDir,"assets")}\"")
                    .Replace("${uuid}", uuid)
                    .Replace("${user_properties}", "{}")
                    .Replace("${version_type}", $"\"{param.LauncherName}\"")
                    .Replace("${user_type}", param.Account.LoginMethod)
                    .Replace("${auth_access_token}", param.Account.AccessToken)
                    .Replace("${assets_index_name}", assetsIndex)
                    .Replace("${assets_root}", $"\"{Path.Combine(param.GameDir, "assets")}\"")
                    .Replace("${classpath}", $"\"{classPathLibrariesString}\"")
                    .Replace("${game_directory}", $"\"{gameVersionDir}\"")
                    .Replace("${version_name}", $"\"{param.Version}\"")
                    .Replace("${auth_uuid}", uuid)
                    .Replace("${auth_player_name}", param.Account.Name)
                    .Replace("${library_directory}", $"\"{Path.Combine(param.GameDir, "libraries")}\"")
                    .Replace("${launcher_version}", "23")
                    .Replace("${authlib_injector_param}", "");
                return paramString;
            }
            else
            {
                throw new Exception("版本Json文件内容为空");
            }
        }
        private List<string> GetClassPathLibraries(string jsonStr, string gameDir)
        {
            var list = new List<string>();
            var libs = Modules.Helpers.Resources.LocalResourceHelper.GetLibraries(jsonStr);
            //optifine Jar缓存
            var OfJar = new List<string>();
            foreach (var lib in libs)
            {
                if (lib.IsCpLib)
                {
                    if (lib.Name.ToLower().Contains("optifine"))
                    {
                        OfJar.Add(Path.Combine(gameDir, "libraries", lib.Path));
                        continue;
                    }
                    list.Add(Path.Combine(gameDir, "libraries", lib.Path));
                }
            }
            if (OfJar.Count != 0)
            {
                //如果有OptiFine Jar，则添加到ClassPath末尾(OptiFine的Jar必须在末尾，否则会导致无法启动)
                list.AddRange(OfJar);
            }
            return list;
        }
        private List<string> GetJVMParams(string jsonData)
        {
            var paramList = new List<string>();
            JObject datas = JObject.Parse(jsonData);
            if (datas == null)
            {
                throw new FileLoadException("Invalid Json file");
            }

            //获取jvm参数
            if (datas.ContainsKey("arguments"))
            {
                //arguments存在
                var data = (JObject)datas["arguments"]!;
                if (data.ContainsKey("jvm"))
                {
                    //jvm存在
                    JArray? jvmList = data["jvm"]! as JArray;
                    foreach (var item in jvmList!)
                    {
                        //检查参数
                        string value = string.Empty;
                        bool rulesSuitable = false;

                        if (item.Type == JTokenType.Object) // 处理对象项
                        {
                            // 解析 "rules"
                            var obj = (JObject?)item;
                            rulesSuitable = Helpers.Resources.LocalResourceHelper.CheckRules(obj!);

                            // 解析 "value"
                            if (obj!.ContainsKey("value"))
                            {
                                var valToken = obj["value"];

                                if (valToken!.Type == JTokenType.String)
                                {
                                    value = valToken.ToString();
                                }
                                else if (valToken.Type == JTokenType.Array)
                                {
                                    foreach (var subVal in valToken)
                                    {
                                        value += $"{subVal.ToString()} ";
                                    }
                                }
                            }
                        }
                        else if (item.Type == JTokenType.String) // 处理独立字符串项
                        {
                            rulesSuitable = true;
                            value = item.ToString();
                        }

                        // 如果满足条件，则添加到参数字符串
                        if (rulesSuitable)
                        {
                            paramList.Add(value.TrimEnd(' '));
                        }
                    }
                }
                else
                {
                    //适配老版本Modloader Json (例如LiteLoader)
                    paramList.Add("-Djava.library.path=${natives_directory}");
                    paramList.Add("-cp");
                    paramList.Add("${classpath}");
                    paramList.Add("${authlib_injector_param}");
                    paramList.Add("-Xmn256m");
                    paramList.Add("-Xmx${max_memory}m");
                }
            }
            else
            {
                //适配老版本Json
                paramList.Add("-Djava.library.path=${natives_directory}");
                paramList.Add("-cp");
                paramList.Add("${classpath}");
                paramList.Add("${authlib_injector_param}");
                paramList.Add("-Xmn256m");
                paramList.Add("-Xmx${max_memory}m");
            }
            return paramList;
        }

        private List<string> GetGameParams(string jsonData)
        {
            var list = new List<string>();
            JObject datas = JObject.Parse(jsonData);
            if (datas == null)
            {
                throw new FileLoadException("Invalid Json file");
            }

            //获取game参数
            if (datas.ContainsKey("arguments"))
            {
                var data = (JObject)datas["arguments"]!;
                if (data!.ContainsKey("game"))
                {
                    JArray? gameList = data["game"] as JArray;
                    foreach (var item in gameList!)
                    {
                        //检查参数
                        if (item.Type == JTokenType.String) // 处理独立字符串项
                        {
                            list.Add(item.ToString());
                        }
                    }
                }
            }
            //适配老版本及混合Json
            if (datas.ContainsKey("minecraftArguments"))
            {
                list.AddRange(datas["minecraftArguments"]!.ToString().Split(' '));
            }
            return list;
        }

        public bool UnzipNatives(string jsonPath, string minecraftPath, string versionPath) // versionPath是版本文件夹的路径 MinecraftPath是.minecraft的路径
        {
            try
            {
                string jsonContent = File.ReadAllText(jsonPath);
                //var validNatives = ParseNatives(jsonContent);
                var libs = Helpers.Resources.LocalResourceHelper.GetLibraries(jsonContent);
                List<Helpers.Resources.LocalResourceHelper.LibInfo> validNatives = libs.Where(lib => lib.IsNativesLib).ToList();

                if (validNatives.Count == 0)
                {
                    Debug.WriteLine("没有需要解压的Natives文件");
                    return true;
                }
                //创建Natives目录
                string versionName = Path.GetFileName(versionPath);
                string nativesDir = Path.Combine(versionPath, $"{versionName}-natives");
                Directory.CreateDirectory(nativesDir);

                foreach (var native in validNatives)
                {
                    // 正确处理Maven坐标格式：groupId:artifactId:version
                    string[] parts = native.FullName!.Split(':');
                    if (parts.Length < 3)
                    {
                        Debug.WriteLine($"无效的库格式: {native.FullName}");
                        continue;
                    }

                    string zipFilePath = Path.Combine(minecraftPath, "libraries", native.Path);

                    if (!Helpers.GeneralHelper.Unzip(zipFilePath, nativesDir))
                    {
                        Debug.WriteLine($"解压失败：{zipFilePath}");
                        return false;
                    }
                }
                Helpers.GeneralHelper.DeleteExcept(nativesDir, ".dll"); // 删除除.dll文件外的所有文件
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"解压Natives失败：{ex.Message}");
                return false;
            }
        }
    }
}
