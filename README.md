# Ask AI for PowerToys Run

[![Release](https://img.shields.io/github/v/release/k1m0206/ask-ai)](https://github.com/k1m0206/ask-ai/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

一个轻量、可高度自定义的 **PowerToys Run** 社区插件：在 `Alt + Space` 唤出的启动器中输入 `aa`，即可在快速选择栏中一键选用 **Gemini、ChatGPT、Claude、DeepSeek、Kimi、Perplexity、Grok** 等主流及自定义 AI 网站，使用系统默认浏览器直达新对话页面并快速提问。

> Inspired by [ferraridavide/ChatGPTPowerToys](https://github.com/ferraridavide/ChatGPTPowerToys).

---

## 核心特性

- **多 AI 快速选择栏**：默认内置 Gemini、ChatGPT、Claude、DeepSeek、Kimi、Perplexity、Grok（另有 Google AI Mode、豆包、通义千问、Copilot 可一键开启），输入 `aa` 即可上下键快速切换。
- **短别名极速定位**：支持 `aa <别名> <问题>` 直接置顶指定 AI（如 `aa g 解释一下 Rust 生命周期` 直达 Gemini，`aa ds 快速排序` 直达 DeepSeek）。
- **URL 预填 + 剪贴板智能兜底**：
  - 对于支持 URL 查询参数的网站（Gemini、ChatGPT、Claude、Perplexity、Grok 等），打开默认浏览器时自动带入提问内容。
  - 对于暂不支持 URL 传参的网站（DeepSeek、Kimi、豆包、通义千问等），自动将提问内容复制到剪贴板并打开新对话页面，直接 `Ctrl + V` 即可发送。
- **自定义任意 AI 网站与排序**：在 PowerToys 设置页即可通过多行文本自由增删自定义 AI 网站、覆盖内置站点 URL，并按个人习惯自定义快速选择栏排序。
- **中英文自动本地化 & 深浅主题自适应**：内置英文与简体中文界面，支持右键菜单快捷操作。

---

## 内置 AI 站点一览

| AI 站点 | 默认启用 | 短别名 | 新对话 URL | URL 参数预填 |
| :--- | :---: | :---: | :--- | :---: |
| **Gemini** | ✅ | `g` | `https://gemini.google.com/app` | ✅ (`?q={query}`) |
| **ChatGPT** | ✅ | `gpt` | `https://chatgpt.com/` | ✅ (`?q={query}`) |
| **Claude** | ✅ | `c` | `https://claude.ai/new` | ✅ (`?q={query}`) |
| **DeepSeek** | ✅ | `ds` | `https://chat.deepseek.com/` | 📋 自动复制剪贴板 |
| **Kimi** | ✅ | `k` | `https://www.kimi.com/` | 📋 自动复制剪贴板 |
| **Perplexity** | ✅ | `p` | `https://www.perplexity.ai/` | ✅ (`?q={query}`) |
| **Grok** | ✅ | `grok` | `https://grok.com/` | ✅ (`?q={query}`) |
| **Google AI Mode** | ⬜ 可勾选 | `ai` | `https://www.google.com/search?udm=50` | ✅ (`&q={query}`) |
| **Doubao (豆包)** | ⬜ 可勾选 | `db` | `https://www.doubao.com/chat/` | 📋 自动复制剪贴板 |
| **Qwen (通义千问)** | ⬜ 可勾选 | `qw` | `https://chat.qwen.ai/` | 📋 自动复制剪贴板 |
| **Copilot** | ⬜ 可勾选 | `cp` | `https://copilot.microsoft.com/` | ✅ (`?q={query}`) |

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

- `aa` — 显示全部已启用的 AI 站点，回车直接打开对应的新对话页面。
- `aa 帮我把这段 SQL 改写成窗口函数` — 在所有已启用的 AI 列表中按上下键选择想问的 AI，回车即达。
- `aa g 帮我规划东京 3 日游` — 自动置顶 **Gemini**，打开并带入提问。
- `aa gpt 写一个正则匹配邮箱` — 自动置顶 **ChatGPT**。
- `aa ds 解释一下 Transformer 注意力机制` — 自动置顶 **DeepSeek**，复制问题到剪贴板并打开新对话页。
- `aa k` — 直接置顶 **Kimi**，回车打开新对话页。

### 快捷键（选中任意结果时）

- `Enter`：打开默认浏览器（带入提问或复制提问到剪贴板）
- `Ctrl + Shift + O`：仅打开该 AI 的新对话首页
- `Ctrl + C`：复制目标链接
- `Ctrl + Shift + C`：复制提问内容

---

## 自定义配置指南

打开 **PowerToys 设置 -> PowerToys Run -> 插件 -> Ask AI**，你可以自由配置：

1. **内置 AI 开关**：直接勾选/取消勾选每个内置 AI 站点。
2. **快速选择栏排序**：用逗号分隔别名或名称将常用 AI 固定在最前面，例如：
   ```text
   g, gpt, ds, k, c
   ```
3. **自定义 AI 网站（每行一条）**：支持以下格式（`#` 或 `//` 开头为注释行）：
   ```text
   # 仅填写名称与新对话 URL
   Yuanbao | https://yuanbao.tencent.com/chat

   # 填写名称、短别名与 URL（若包含 {query} 则自动支持 URL 预填）
   POE | poe | https://poe.com/
   Mistral | m | https://chat.mistral.ai/chat?q={query}

   # 完整四列：名称 | 短别名 | 新对话 URL | 提问 URL 模板
   AI Studio | studio | https://aistudio.google.com/prompts/new_chat | https://aistudio.google.com/prompts/new_chat?q={query}
   ```
   > 小技巧：如果自定义行的名称与内置 AI 相同（例如 `Gemini | g | https://gemini.google.com/app | https://gemini.google.com/app?prompt={query}`），将直接覆盖该内置站点的 URL 配置并保留原图标。

---

## 本地开发与测试

```powershell
# 运行单元测试
dotnet test AskAI.sln -c Release -p:Platform=x64

# 分别打包 x64 和 ARM64 发布包
./scripts/package.ps1 -Platform x64
./scripts/package.ps1 -Platform ARM64
```

> 如需启用 GitHub Actions 自动构建与发布，可将 [`docs/github-actions-release.yml`](docs/github-actions-release.yml) 移动到 `.github/workflows/release.yml` 并推送（需要 GitHub token 具备 `workflow` 权限）。

## License

MIT License. See [LICENSE](LICENSE) for details.
