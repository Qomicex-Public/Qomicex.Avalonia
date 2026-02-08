using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Core.Modules.Helpers.Installers
{
    public interface IInstaller
    {
        void InstallAsync(string versionId, string inheritsFromJson, string? para1, string? para2, string? para3, string? para4);
        
    }
}
