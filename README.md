# Ask AI for PowerToys Run

[![Release](https://img.shields.io/github/v/release/k1m0206/ask-ai)](https://github.com/k1m0206/ask-ai/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

一个轻量、可高度自定义的 **PowerToys Run** 社区插件：在 `Alt + Space` 唤出的启动器中**直接输入问题**（或在输入 `aa` 后进入专属模式），即可在结果列表下方一键选用你启用的 **9 个支持 URL 直达提问的内置 AI 网站**（并支持无限自定义扩展），使用系统默认浏览器直接带入问题打开，无需手动粘贴。

> Inspired by [ferraridavide/ChatGPTPowerToys](https://github.com/ferraridavide/ChatGPTPowerToys). Official brand icons sourced from [@lobehub/icons](https://github.com/lobehub/lobe-icons) (MIT License).

---

## 核心特性

- **全局直出提示**：在 PowerToys Run 中直接打字即可在本地结果下方看到你启用的全部 AI 提问项（无需先输 `aa`），且全局模式不拆短别名，避免搜软件时误触发；输入 `aa` 可随时进入专属模式。
- **内置 9 个支持 URL 直达提问的 AI 网站**：所有内置站点均支持通过 URL 参数直接带入提问内容、无需手动粘贴。默认启用 5 个主力 AI（ChatGPT、Claude、Perplexity、Grok、Google AI Mode），其余 4 个（Microsoft Copilot、Mistral Le Chat、v0、Phind）可在设置页一键勾选启用。
- **最新官方品牌图标 + 深浅主题双套适配**：采用最新官方矢量品牌图标，并对 ChatGPT、Grok、v0、Phind 等单色/含暗笔画图标提供独立的深色与浅色主题版本。
- **短别名极速定位（`aa` 专属模式）**：支持 `aa <别名> <问题>` 直接置顶指定 AI（如 `aa gpt 写个正则` 直达 ChatGPT，`aa c 解释一下 Rust 生命周期` 直达 Claude，`aa p 最新 AI 进展` 直达 Perplexity）。
- **自定义任意 AI 网站与排序**：在 PowerToys 设置页即可通过多行文本自由增删自定义 AI 网站、覆盖内置站点 URL，并按个人习惯自定义快速选择栏排序；对于用户自定义的不支持 URL 传参的站点，仍支持自动复制到剪贴板兜底。
- **中英文自动本地化**：内置英文与简体中文界面，支持右键菜单快捷操作。

---

## 内置 9 个支持直达提问的 AI 站点一览

所有内置站点均支持通过 URL 查询参数直接带入提问内容，回车即可开始对话，无需手动粘贴。

### 默认启用（5 席）

| AI 站点 | 短别名 | 新对话 URL | 传参方式 |
| :--- | :---: | :--- | :---: |
| **ChatGPT** | `gpt` | `https://chatgpt.com/` | ✅ URL 预填 (`?q={query}`) |
| **Claude** | `c` | `https://claude.ai/new` | ✅ URL 预填 (`?q={query}`) |
| **Perplexity** | `p` | `https://www.perplexity.ai/` | ✅ URL 预填 (`/search?q={query}`) |
| **Grok** | `grok` | `https://grok.com/` | ✅ URL 预填 (`?q={query}`) |
| **Google AI Mode** | `ai` | `https://www.google.com/search?udm=50` | ✅ URL 预填 (`&q={query}`) |

### 更多内置站点（设置页一键勾选启用，共 4 个）

| AI 站点 | 短别名 | 新对话 URL | 传参方式 |
| :--- | :---: | :--- | :---: |
| **Microsoft Copilot** | `cp` | `https://copilot.microsoft.com/` | ✅ URL 预填 (`?q={query}`) |
| **Mistral Le Chat** | `mistral` | `https://chat.mistral.ai/chat` | ✅ URL 预填 (`?q={query}`) |
| **v0 (Vercel)** | `v0` | `https://v0.dev/` | ✅ URL 预填 (`?q={query}`) |
| **Phind** | `phind` | `https://www.phind.com/` | ✅ URL 预填 (`/search?q={query}`) |

---

## 安装方式

### 方式一：下载预编译包（推荐）

1. 前往 [Releases](https://github.com/k1m0206/ask-ai/releases) 下载对应架构的压缩包：
   - 普通 Windows PC：`AskAI-x.x.x-x64.zip`
   - ARM64 Windows 设备：`AskAI-x.x.x-ARM64.zip`
2. 退出 PowerToys。
3. 将压缩包内的 `AskAI` 文件夹解压到以下目录：
   ```text
   %LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\
   ```
   最终目录结构应为：`%LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\AskAI\plugin.json`。
4. 重新启动 PowerToys，按 `Alt + Space` 输入 `aa` 即可使用。

### 方式二：从源码本地编译并一键安装

需要 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（无需克隆整个 Microsoft PowerToys 仓库）：

```powershell
git clone https://github.com/k1m0206/ask-ai.git
cd ask-ai
./scripts/package.ps1 -Platform x64 -Install
```

重启 PowerToys 即可生效。

---

## 使用示例

按下 `Alt + Space` 唤起 PowerToys Run：

- **直接打字（全局结果）**：直接输入任何问题（例如 `帮我把这段 SQL 改写成窗口函数`），本地应用/文件结果下方会自动列出你启用的全部 AI 提问项，方向键选择回车即达（不触发短别名，避免搜软件时误判；可在 PowerToys 插件设置中随时关闭"包含在全局结果中"）。
- `aa` — 进入专属模式，显示全部已启用的 AI 站点，回车直接打开对应的新对话页面。
- `aa 帮我把这段 SQL 改写成窗口函数` — 在所有已启用的 AI 列表中按上下键选择想问的 AI，回车即达。
- `aa gpt 写一个正则匹配邮箱` — 自动置顶 **ChatGPT**，打开并带入提问。
- `aa c 解释一下 Transformer 注意力机制` — 自动置顶 **Claude**，打开并带入提问。
- `aa p 最新 .NET 8 特性` — 自动置顶 **Perplexity**，直接搜索提问。
- `aa ai 帮我规划东京 3 日游` — 自动置顶 **Google AI Mode**。

### 快捷键（选中任意结果时）

- `Enter`：打开默认浏览器（带入提问或复制提问到剪贴板）
- `Ctrl + Shift + O`：仅打开该 AI 的新对话首页
- `Ctrl + C`：复制目标链接
- `Ctrl + Shift + C`：复制提问内容

---

## 自定义配置指南

打开 **PowerToys 设置 -> PowerToys Run -> 插件 -> Ask AI**，你可以自由配置：

1. **内置 AI 开关**：直接勾选/取消勾选全部 9 个支持 URL 直达提问的内置 AI 站点。
2. **快速选择栏排序**：用逗号分隔别名或名称将常用 AI 固定在最前面，例如：
   ```text
   gpt, c, p, grok, ai
   ```
3. **自定义 AI 网站（每行一条）**：支持以下格式（`#` 或 `//` 开头为注释行）：
   ```text
   # 仅填写名称与新对话 URL（不支持 URL 传参时会自动复制提问到剪贴板）
   DeepSeek | ds | https://chat.deepseek.com/

   # 填写名称、短别名与 URL（若包含 {query} 则自动支持 URL 预填）
   You.com | you | https://you.com/search?q={query}&tbm=youchat

   # 完整四列：名称 | 短别名 | 新对话 URL | 提问 URL 模板
   MyLocalAI | local | http://localhost:3000/ | http://localhost:3000/?q={query}
   ```
   > 小技巧：如果自定义行的名称与内置 AI 相同（例如 `Claude | cl | https://claude.ai/new | https://claude.ai/new?q={query}`），将直接覆盖该内置站点的 URL 配置并保留原官方图标。

---

## 本地开发与测试

```powershell
# 运行单元测试（含全部内置站点 URL 预填支持、别名唯一性与深浅色图标完整性校验）
dotnet test AskAI.sln -c Release -p:Platform=x64

# 分别打包 x64 和 ARM64 发布包
./scripts/package.ps1 -Platform x64
./scripts/package.ps1 -Platform ARM64
```

> 如需启用 GitHub Actions 自动构建与发布，可将 [`docs/github-actions-release.yml`](docs/github-actions-release.yml) 移动到 `.github/workflows/release.yml` 并推送（需要 GitHub token 具备 `workflow` 权限）。

## License

MIT License. See [LICENSE](LICENSE) for details.
