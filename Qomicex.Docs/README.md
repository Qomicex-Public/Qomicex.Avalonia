# Qomicex.Core 文档

> .NET 10 开发的 Minecraft 游戏启动核心文档

---

## 文档简介

本文档是 [Qomicex.Core](https://github.com/yourusername/qomicex) 的官方文档，面向有 C# 基础但零启动器开发经验的 .NET 开发者。

### 文档目标

- 📚 通俗解释 Qomicex.Core 的所有公共方法和参数
- 💡 提供可直接运行的代码示例
- 🔧 帮助开发者快速上手启动器开发
- 📖 作为日常开发参考手册

---

## 文档结构

```
Qomicex.Docs/
├── docfx.json              # docfx 配置文件
├── toc.yml                 # 站点目录
├── index.md                # 首页
├── api/                    # API 参考（自动生成）
│   └── index.md
└── docs/                   # 用户文档
    ├── getting-started.md  # 快速入门
    ├── introduction.md     # 项目介绍
    ├── DataModules/        # 数据模块
    ├── Helpers/            # 辅助工具
    ├── Account/            # 账户认证
    ├── Installers/         # 安装器
    ├── Resources/          # 资源管理
    ├── Expansion/          # 扩展资源
    ├── LogAnalysis/        # 日志分析
    ├── Launcher/           # 游戏启动
    └── SystemInfo/         # 系统信息
```

---

## 快速开始

### 1. 安装 docfx

```bash
dotnet tool install -g docfx
```

### 2. 构建文档

```bash
# 进入文档目录
cd Qomicex.Docs

# 构建文档
docfx build

# 或者构建并启动本地服务器
docfx docfx.json --serve
```

### 3. 查看文档

构建完成后，打开 `_site/index.html` 查看生成的文档。

---

## 编写文档指南

### Markdown 格式

所有文档使用 Markdown 格式编写，支持 GitHub 风格的 Markdown 扩展。

### 文档标题规范

```markdown
# 页面主标题

> 简短描述

---

## 二级标题

### 三级标题
```

### 代码示例规范

```csharp
// 示例代码
var helper = new JavaHelper();
var result = await helper.SearchJavaAsync(options);
```

### 表格规范

```markdown
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `path` | `string` | 文件路径 |
| `mode` | `FileMode` | 打开模式 |
```

---

## 自动生成 API 文档

API 文档通过 docfx 自动生成，基于代码中的 XML 注释。

### 生成 API 文档

```bash
# 生成元数据
docfx metadata

# 构建完整文档（包含 API）
docfx build
```

### XML 注释规范

在 C# 代码中使用 XML 注释：

```csharp
/// <summary>
/// 搜索系统中的 Java 安装
/// </summary>
/// <param name="options">搜索选项</param>
/// <returns>找到的 Java 列表</returns>
/// <exception cref="ArgumentNullException">当 options 为 null 时抛出</exception>
public async Task<List<JavaInfo>> SearchJavaAsync(JavaSearchOptions options)
{
    // 实现...
}
```

---

## 部署文档

### 部署到 GitHub Pages

1. 在 GitHub 仓库设置中启用 GitHub Pages
2. 选择部署来源为 GitHub Actions
3. 使用以下工作流文件：

```yaml
# .github/workflows/docs.yml
name: Deploy Docs

on:
  push:
    branches: [main]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0.x'

      - name: Install DocFX
        run: dotnet tool install -g docfx

      - name: Build Docs
        run: |
          cd Qomicex.Docs
          docfx build

      - name: Deploy to GitHub Pages
        uses: peaceiris/actions-gh-pages@v3
        with:
          github_token: ${{ secrets.GITHUB_TOKEN }}
          publish_dir: ./Qomicex.Docs/_site
```

---

## 贡献文档

欢迎社区贡献文档！你可以通过以下方式参与：

1. **报告问题** - 发现文档错误或不完善的地方
2. **提交改进** - 通过 Pull Request 改进文档
3. **翻译文档** - 将文档翻译成其他语言

### 贡献指南

1. Fork 本仓库
2. 创建你的分支 (`git checkout -b docs/improve-section`)
3. 提交你的修改 (`git commit -am 'Docs: improve section'`)
4. 推送到分支 (`git push origin docs/improve-section`)
5. 创建 Pull Request

---

## 许可证

本文档与 Qomicex.Core 项目使用相同的 [MIT 许可证](../LICENSE)。

---

## 相关链接

- [Qomicex.Core GitHub](https://github.com/yourusername/qomicex)
- [NuGet 包](https://www.nuget.org/packages/Qomicex.Core)
- [问题反馈](https://github.com/yourusername/qomicex/issues)
- [Discord 社区](https://discord.gg/qomicex)

---

<p align="center">Made with ❤️ for the Minecraft community</p>
