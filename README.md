# Ask AI for PowerToys Run

[![Release](https://img.shields.io/github/v/release/k1m0206/ask-ai)](https://github.com/k1m0206/ask-ai/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

一个轻量、可高度自定义的 **PowerToys Run** 社区插件：在 `Alt + Space` 唤出的启动器中输入 `aa`，即可在快速选择栏中一键选用 **36 个国内外主流及开发者 AI 网站**（并支持无限自定义扩展），使用系统默认浏览器直达新对话页面并快速提问。

> Inspired by [ferraridavide/ChatGPTPowerToys](https://github.com/ferraridavide/ChatGPTPowerToys). Official brand icons sourced from [@lobehub/icons](https://github.com/lobehub/lobe-icons) (MIT License).

---

## 核心特性

- **内置 36 个主流 AI 网站**：默认启用 10 个最常用主力 AI（Gemini、ChatGPT、Claude、DeepSeek、Kimi、Perplexity、Grok、豆包、通义千问、腾讯元宝），其余 26 个覆盖 Google、国际大厂、国产大模型与 Agent / 编程平台，可在设置页一键勾选启用。
- **最新官方品牌图标 + 深浅主题双套适配**：采用最新官方矢量品牌图标（如四色 Gemini、DeepSeek 鲸鱼、豆包、腾讯元宝等），并对 ChatGPT、Kimi、Grok、Poe、AI Studio、NotebookLM、Z.ai、Manus、v0、OpenRouter 等单色/含暗笔画图标提供独立的深色与浅色主题版本。
- **短别名极速定位**：支持 `aa <别名> <问题>` 直接置顶指定 AI（如 `aa g 解释一下 Rust 生命周期` 直达 Gemini，`aa ds 快速排序` 直达 DeepSeek，`aa yb 总结这篇文章` 直达腾讯元宝）。
- **URL 预填 + 剪贴板智能兜底**：
  - 对于支持 URL 查询参数的网站（Gemini、ChatGPT、Claude、Perplexity、Grok、Mistral、Copilot、v0、Phind 等），打开默认浏览器时自动带入提问内容。
  - 对于暂不支持 URL 传参的网站（DeepSeek、Kimi、豆包、通义千问、腾讯元宝等），自动将提问内容复制到剪贴板并打开新对话页面，直接 `Ctrl + V` 即可发送。
- **自定义任意 AI 网站与排序**：在 PowerToys 设置页即可通过多行文本自由增删自定义 AI 网站、覆盖内置站点 URL，并按个人习惯自定义快速选择栏排序。
- **中英文自动本地化**：内置英文与简体中文界面，支持右键菜单快捷操作。

---

## 内置 36 个 AI 站点一览

### 默认启用（主力 10 席）

| AI 站点 | 短别名 | 新对话 URL | 传参方式 |
| :--- | :---: | :--- | :---: |
| **Gemini** | `g` | `https://gemini.google.com/app` | ✅ URL 预填 (`?q={query}`) |
| **ChatGPT** | `gpt` | `https://chatgpt.com/` | ✅ URL 预填 (`?q={query}`) |
| **Claude** | `c` | `https://claude.ai/new` | ✅ URL 预填 (`?q={query}`) |
| **DeepSeek** | `ds` | `https://chat.deepseek.com/` | 📋 自动复制剪贴板 |
| **Kimi** | `k` | `https://www.kimi.com/` | 📋 自动复制剪贴板 |
| **Perplexity** | `p` | `https://www.perplexity.ai/` | ✅ URL 预填 (`/search?q={query}`) |
| **Grok** | `grok` | `https://grok.com/` | ✅ URL 预填 (`?q={query}`) |
| **Doubao (豆包)** | `db` | `https://www.doubao.com/chat/` | 📋 自动复制剪贴板 |
| **Qwen (通义千问)** | `qw` | `https://chat.qwen.ai/` | 📋 自动复制剪贴板 |
| **Yuanbao (腾讯元宝)** | `yb` | `https://yuanbao.tencent.com/chat` | 📋 自动复制剪贴板 |

### 更多内置站点（设置页一键勾选启用，共 26 个）

| 分类 | AI 站点（短别名） |
| :--- | :--- |
| **Google & 国际大厂** | Google AI Mode (`ai`)、Google AI Studio (`studio`)、NotebookLM (`nb`)、Microsoft Copilot (`cp`)、GitHub Copilot (`ghcp`)、Mistral Le Chat (`mistral`)、Meta AI (`meta`)、Poe (`poe`)、Cohere Coral (`cohere`) |
| **国产热门大模型** | ChatGLM 智谱清言 (`glm`)、Z.ai 智谱国际 (`z`)、Ernie 文心一言 (`ernie`)、MiniMax 海螺 AI (`hl`)、Spark 讯飞星火 (`spark`)、StepFun 跃问 (`step`)、Tiangong 天工 AI (`tg`)、LongCat 美团 AI (`lc`) |
| **Agent / 编程 / 聚合** | Manus (`manus`)、Monica (`monica`)、HuggingChat (`hf`)、OpenRouter Chat (`or`)、v0 Vercel (`v0`)、Lovable (`lovable`)、Flowith (`flow`)、Phind (`phind`)、Coze 扣子 (`coze`) |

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

1. **内置 AI 开关**：直接勾选/取消勾选全部 36 个内置 AI 站点。
2. **快速选择栏排序**：用逗号分隔别名或名称将常用 AI 固定在最前面，例如：
   ```text
   g, gpt, c, ds, k, db, qw, yb
   ```
3. **自定义 AI 网站（每行一条）**：支持以下格式（`#` 或 `//` 开头为注释行）：
   ```text
   # 仅填写名称与新对话 URL
   Metaso | https://metaso.cn/

   # 填写名称、短别名与 URL（若包含 {query} 则自动支持 URL 预填）
   Genspark | gs | https://www.genspark.ai/
   You.com | you | https://you.com/search?q={query}&tbm=youchat

   # 完整四列：名称 | 短别名 | 新对话 URL | 提问 URL 模板
   MyLocalAI | local | http://localhost:3000/ | http://localhost:3000/?q={query}
   ```
   > 小技巧：如果自定义行的名称与内置 AI 相同（例如 `Gemini | g | https://gemini.google.com/app | https://gemini.google.com/app?prompt={query}`），将直接覆盖该内置站点的 URL 配置并保留原官方图标。

---

## 本地开发与测试

```powershell
# 运行单元测试（含全部 36 个站点别名唯一性与深浅色图标完整性校验）
dotnet test AskAI.sln -c Release -p:Platform=x64

# 分别打包 x64 和 ARM64 发布包
./scripts/package.ps1 -Platform x64
./scripts/package.ps1 -Platform ARM64
```

> 如需启用 GitHub Actions 自动构建与发布，可将 [`docs/github-actions-release.yml`](docs/github-actions-release.yml) 移动到 `.github/workflows/release.yml` 并推送（需要 GitHub token 具备 `workflow` 权限）。

## License

MIT License. See [LICENSE](LICENSE) for details.
