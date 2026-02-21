using System.Collections.Generic;

namespace Qomicex.Launcher.Models
{
    public class AppConfig
    {
        public string MicrosoftClientId { get; set; } = string.Empty;
        public List<ExternalAuthServer> ExternalAuthServers { get; set; } = new();
        public List<string> RecentExternalServers { get; set; } = new();

        public static AppConfig GetDefault()
        {
            return new AppConfig
            {
                MicrosoftClientId = string.Empty,
                ExternalAuthServers = new List<ExternalAuthServer>
                {
                    new ExternalAuthServer { Name = "LittleSkin", Url = "https://littleskin.cn/api/yggdrasil", ServerType = ExternalServerType.Yggdrasil },
                    new ExternalAuthServer { Name = "统一通行证 (Blessing Skin)", Url = "", ServerType = ExternalServerType.Tongyi, ServerId = "" },
                    new ExternalAuthServer { Name = "Authlib Injector", Url = "", ServerType = ExternalServerType.Yggdrasil }
                }
            };
        }
    }

    public class ExternalAuthServer
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public ExternalServerType ServerType { get; set; } = ExternalServerType.Yggdrasil;
        public string? ServerId { get; set; }
        public bool IsPreset { get; set; } = false;
    }

    public enum ExternalServerType
    {
        Yggdrasil,
        Tongyi
    }
}
