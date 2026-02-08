using FluentIcons.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 设置页面的左侧分类项模型
    /// </summary>
    public class SettingCategory
    {
        public string Name { get; set; }        // 显示名称，如“外观”
        public Symbol Icon { get; set; }        // FluentIcon 图标枚举
        public string Tag { get; set; }         // 唯一标识，用于切换逻辑

        public SettingCategory(string name, Symbol icon, string tag)
        {
            Name = name;
            Icon = icon;
            Tag = tag;
        }
    }
}
