// Copyright (c) k1m0206. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using Community.PowerToys.Run.Plugin.AskAI.Models;

namespace Community.PowerToys.Run.Plugin.AskAI.Services
{
    /// <summary>
    /// 管理内置 AI 站点预设、用户自定义站点解析以及展示排序。
    /// </summary>
    public static class ProviderRegistry
    {
        public static IReadOnlyList<AiProvider> BuiltInProviders { get; } = new List<AiProvider>
        {
            // === 默认启用的主力 AI（10 个） ===
            new()
            {
                Id = "gemini",
                Name = "Gemini",
                Alias = "g",
                NewChatUrl = "https://gemini.google.com/app",
                PromptUrlTemplate = "https://gemini.google.com/app?q={query}",
                IconPathDark = "Images/providers/gemini.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "chatgpt",
                Name = "ChatGPT",
                Alias = "gpt",
                NewChatUrl = "https://chatgpt.com/",
                PromptUrlTemplate = "https://chatgpt.com/?q={query}",
                IconPathDark = "Images/providers/chatgpt.dark.png",
                IconPathLight = "Images/providers/chatgpt.light.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "claude",
                Name = "Claude",
                Alias = "c",
                NewChatUrl = "https://claude.ai/new",
                PromptUrlTemplate = "https://claude.ai/new?q={query}",
                IconPathDark = "Images/providers/claude.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "deepseek",
                Name = "DeepSeek",
                Alias = "ds",
                NewChatUrl = "https://chat.deepseek.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/deepseek.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "kimi",
                Name = "Kimi",
                Alias = "k",
                NewChatUrl = "https://www.kimi.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/kimi.dark.png",
                IconPathLight = "Images/providers/kimi.light.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "perplexity",
                Name = "Perplexity",
                Alias = "p",
                NewChatUrl = "https://www.perplexity.ai/",
                PromptUrlTemplate = "https://www.perplexity.ai/search?q={query}",
                IconPathDark = "Images/providers/perplexity.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "grok",
                Name = "Grok",
                Alias = "grok",
                NewChatUrl = "https://grok.com/",
                PromptUrlTemplate = "https://grok.com/?q={query}",
                IconPathDark = "Images/providers/grok.dark.png",
                IconPathLight = "Images/providers/grok.light.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "doubao",
                Name = "Doubao (豆包)",
                Alias = "db",
                NewChatUrl = "https://www.doubao.com/chat/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/doubao.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "qwen",
                Name = "Qwen (通义千问)",
                Alias = "qw",
                NewChatUrl = "https://chat.qwen.ai/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/qwen.png",
                EnabledByDefault = true,
            },
            new()
            {
                Id = "yuanbao",
                Name = "Yuanbao (腾讯元宝)",
                Alias = "yb",
                NewChatUrl = "https://yuanbao.tencent.com/chat",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/yuanbao.png",
                EnabledByDefault = true,
            },

            // === Google 与国际主流 AI（设置页一键勾选启用） ===
            new()
            {
                Id = "google-ai",
                Name = "Google AI Mode",
                Alias = "ai",
                NewChatUrl = "https://www.google.com/search?udm=50",
                PromptUrlTemplate = "https://www.google.com/search?udm=50&q={query}",
                IconPathDark = "Images/providers/google-ai.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "aistudio",
                Name = "Google AI Studio",
                Alias = "studio",
                NewChatUrl = "https://aistudio.google.com/prompts/new_chat",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/aistudio.dark.png",
                IconPathLight = "Images/providers/aistudio.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "notebooklm",
                Name = "NotebookLM",
                Alias = "nb",
                NewChatUrl = "https://notebooklm.google.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/notebooklm.dark.png",
                IconPathLight = "Images/providers/notebooklm.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "copilot",
                Name = "Microsoft Copilot",
                Alias = "cp",
                NewChatUrl = "https://copilot.microsoft.com/",
                PromptUrlTemplate = "https://copilot.microsoft.com/?q={query}",
                IconPathDark = "Images/providers/copilot.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "github-copilot",
                Name = "GitHub Copilot",
                Alias = "ghcp",
                NewChatUrl = "https://github.com/copilot",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/githubcopilot.dark.png",
                IconPathLight = "Images/providers/githubcopilot.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "mistral",
                Name = "Mistral Le Chat",
                Alias = "mistral",
                NewChatUrl = "https://chat.mistral.ai/chat",
                PromptUrlTemplate = "https://chat.mistral.ai/chat?q={query}",
                IconPathDark = "Images/providers/mistral.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "meta-ai",
                Name = "Meta AI",
                Alias = "meta",
                NewChatUrl = "https://www.meta.ai/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/meta-ai.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "poe",
                Name = "Poe",
                Alias = "poe",
                NewChatUrl = "https://poe.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/poe.dark.png",
                IconPathLight = "Images/providers/poe.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "cohere",
                Name = "Cohere Coral",
                Alias = "cohere",
                NewChatUrl = "https://coral.cohere.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/cohere.png",
                EnabledByDefault = false,
            },

            // === 更多国产热门 AI ===
            new()
            {
                Id = "chatglm",
                Name = "ChatGLM (智谱清言)",
                Alias = "glm",
                NewChatUrl = "https://chatglm.cn/main/alltoolsdetail",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/chatglm.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "zai",
                Name = "Z.ai (智谱国际)",
                Alias = "z",
                NewChatUrl = "https://chat.z.ai/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/zai.dark.png",
                IconPathLight = "Images/providers/zai.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "ernie",
                Name = "Ernie (文心一言)",
                Alias = "ernie",
                NewChatUrl = "https://yiyan.baidu.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/ernie.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "minimax",
                Name = "MiniMax (海螺 AI)",
                Alias = "hl",
                NewChatUrl = "https://chat.minimaxi.com/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/minimax.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "spark",
                Name = "Spark (讯飞星火)",
                Alias = "spark",
                NewChatUrl = "https://xinghuo.xfyun.cn/desk",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/spark.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "stepfun",
                Name = "StepFun (跃问)",
                Alias = "step",
                NewChatUrl = "https://yuewen.cn/chats/new",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/stepfun.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "tiangong",
                Name = "Tiangong (天工 AI)",
                Alias = "tg",
                NewChatUrl = "https://www.tiangong.cn/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/tiangong.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "longcat",
                Name = "LongCat (美团 AI)",
                Alias = "lc",
                NewChatUrl = "https://longcat.chat/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/longcat.dark.png",
                IconPathLight = "Images/providers/longcat.light.png",
                EnabledByDefault = false,
            },

            // === AI Agent、开发者与聚合平台 ===
            new()
            {
                Id = "manus",
                Name = "Manus",
                Alias = "manus",
                NewChatUrl = "https://manus.im/app",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/manus.dark.png",
                IconPathLight = "Images/providers/manus.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "monica",
                Name = "Monica",
                Alias = "monica",
                NewChatUrl = "https://monica.im/home/chat",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/monica.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "huggingface",
                Name = "HuggingChat",
                Alias = "hf",
                NewChatUrl = "https://huggingface.co/chat/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/huggingface.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "openrouter",
                Name = "OpenRouter Chat",
                Alias = "or",
                NewChatUrl = "https://openrouter.ai/chat",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/openrouter.dark.png",
                IconPathLight = "Images/providers/openrouter.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "v0",
                Name = "v0 (Vercel)",
                Alias = "v0",
                NewChatUrl = "https://v0.dev/",
                PromptUrlTemplate = "https://v0.dev/?q={query}",
                IconPathDark = "Images/providers/v0.dark.png",
                IconPathLight = "Images/providers/v0.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "lovable",
                Name = "Lovable",
                Alias = "lovable",
                NewChatUrl = "https://lovable.dev/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/lovable.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "flowith",
                Name = "Flowith",
                Alias = "flow",
                NewChatUrl = "https://flowith.io/",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/flowith.dark.png",
                IconPathLight = "Images/providers/flowith.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "phind",
                Name = "Phind",
                Alias = "phind",
                NewChatUrl = "https://www.phind.com/",
                PromptUrlTemplate = "https://www.phind.com/search?q={query}",
                IconPathDark = "Images/providers/phind.dark.png",
                IconPathLight = "Images/providers/phind.light.png",
                EnabledByDefault = false,
            },
            new()
            {
                Id = "coze",
                Name = "Coze (扣子)",
                Alias = "coze",
                NewChatUrl = "https://www.coze.cn/home",
                PromptUrlTemplate = null,
                IconPathDark = "Images/providers/coze.dark.png",
                IconPathLight = "Images/providers/coze.light.png",
                EnabledByDefault = false,
            },
        };

        public static string GetSettingKey(string providerId) => $"EnableProvider_{providerId}";

        /// <summary>
        /// 组合内置启用项、自定义站点以及排序规则，输出最终启用的 AI 站点列表。
        /// </summary>
        public static List<AiProvider> ResolveEnabledProviders(
            IReadOnlyDictionary<string, bool>? enabledStates,
            string? customProvidersText,
            string? providerOrderText)
        {
            var resolved = new List<AiProvider>();

            foreach (var builtIn in BuiltInProviders)
            {
                bool isEnabled = enabledStates != null && enabledStates.TryGetValue(builtIn.Id, out bool state)
                    ? state
                    : builtIn.EnabledByDefault;

                if (isEnabled)
                {
                    resolved.Add(builtIn);
                }
            }

            foreach (var custom in ParseCustomProviders(customProvidersText))
            {
                int existingIndex = resolved.FindIndex(p =>
                    string.Equals(p.Name, custom.Name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(p.Id, custom.Id, StringComparison.OrdinalIgnoreCase));

                if (existingIndex >= 0)
                {
                    // 允许通过自定义配置覆盖已有站点的 URL/别名，同时保留原有双主题图标
                    resolved[existingIndex] = custom with
                    {
                        IconPathDark = resolved[existingIndex].IconPathDark ?? custom.IconPathDark,
                        IconPathLight = resolved[existingIndex].IconPathLight ?? custom.IconPathLight,
                    };
                }
                else
                {
                    // 若覆盖的是未启用的内置站点，也继承其图标
                    var matchedBuiltIn = BuiltInProviders.FirstOrDefault(p =>
                        string.Equals(p.Name, custom.Name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(p.Id, custom.Id, StringComparison.OrdinalIgnoreCase));

                    resolved.Add(matchedBuiltIn is not null
                        ? custom with
                        {
                            IconPathDark = matchedBuiltIn.IconPathDark,
                            IconPathLight = matchedBuiltIn.IconPathLight,
                        }
                        : custom);
                }
            }

            return ApplyOrder(resolved, providerOrderText);
        }

        /// <summary>
        /// 解析用户在设置多行文本框中填写的自定义 AI 站点列表。
        /// 支持以下格式（每行一条，支持 # 或 // 注释）：
        /// - Name | Url
        /// - Name | Alias | Url
        /// - Name | Alias | NewChatUrl | PromptUrlTemplate
        /// </summary>
        public static List<AiProvider> ParseCustomProviders(string? rawText)
        {
            var results = new List<AiProvider>();
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return results;
            }

            string[] lines = rawText.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
            int customIndex = 1;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#') || line.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] parts = line.Split('|', StringSplitOptions.TrimEntries);
                if (parts.Length < 2)
                {
                    continue;
                }

                string name = parts[0];
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                string alias = string.Empty;
                string newChatUrl;
                string? promptUrlTemplate = null;

                if (parts.Length == 2)
                {
                    (newChatUrl, promptUrlTemplate) = SplitUrlPair(parts[1]);
                }
                else if (parts.Length == 3)
                {
                    if (IsValidHttpUrl(parts[1]) && IsValidHttpUrlOrTemplate(parts[2]))
                    {
                        // 兼容 Name | NewChatUrl | PromptUrlTemplate（省略别名）
                        newChatUrl = parts[1];
                        promptUrlTemplate = parts[2];
                    }
                    else
                    {
                        alias = parts[1];
                        (newChatUrl, promptUrlTemplate) = SplitUrlPair(parts[2]);
                    }
                }
                else
                {
                    alias = parts[1];
                    newChatUrl = parts[2];
                    promptUrlTemplate = string.IsNullOrWhiteSpace(parts[3]) ? null : parts[3];
                }

                if (!IsValidHttpUrl(newChatUrl))
                {
                    continue;
                }

                if (promptUrlTemplate is not null && !IsValidHttpUrlOrTemplate(promptUrlTemplate))
                {
                    promptUrlTemplate = null;
                }

                string id = GenerateSlug(name, customIndex++);
                results.Add(new AiProvider
                {
                    Id = id,
                    Name = name,
                    Alias = alias,
                    NewChatUrl = newChatUrl,
                    PromptUrlTemplate = promptUrlTemplate,
                    IconPathDark = null,
                    IconPathLight = null,
                    EnabledByDefault = true,
                    IsCustom = true,
                });
            }

            return results;
        }

        private static (string NewChatUrl, string? PromptUrlTemplate) SplitUrlPair(string inputUrl)
        {
            if (string.IsNullOrWhiteSpace(inputUrl))
            {
                return (string.Empty, null);
            }

            if (inputUrl.Contains(AiProvider.QueryPlaceholder, StringComparison.OrdinalIgnoreCase))
            {
                string probe = inputUrl.Replace(AiProvider.QueryPlaceholder, "test", StringComparison.OrdinalIgnoreCase);
                if (Uri.TryCreate(probe, UriKind.Absolute, out Uri? uri) && IsHttpScheme(uri))
                {
                    string baseUrl = $"{uri.Scheme}://{uri.Authority}{uri.AbsolutePath}";
                    return (baseUrl, inputUrl);
                }

                return (string.Empty, null);
            }

            return (inputUrl, null);
        }

        private static List<AiProvider> ApplyOrder(List<AiProvider> providers, string? orderText)
        {
            if (string.IsNullOrWhiteSpace(orderText) || providers.Count <= 1)
            {
                return providers;
            }

            string[] tokens = orderText.Split(new[] { ',', '，', ';', '；' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Length == 0)
            {
                return providers;
            }

            var ordered = new List<AiProvider>(providers.Count);
            var remaining = new List<AiProvider>(providers);

            foreach (string token in tokens)
            {
                int idx = remaining.FindIndex(p => p.MatchesExactToken(token));
                if (idx >= 0)
                {
                    ordered.Add(remaining[idx]);
                    remaining.RemoveAt(idx);
                }
            }

            ordered.AddRange(remaining);
            return ordered;
        }

        private static bool IsValidHttpUrl(string? url)
        {
            return !string.IsNullOrWhiteSpace(url)
                && Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
                && IsHttpScheme(uri);
        }

        private static bool IsValidHttpUrlOrTemplate(string? template)
        {
            if (string.IsNullOrWhiteSpace(template))
            {
                return false;
            }

            string probe = template.Replace(AiProvider.QueryPlaceholder, "test", StringComparison.OrdinalIgnoreCase);
            return IsValidHttpUrl(probe);
        }

        private static bool IsHttpScheme(Uri uri) =>
            uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
            uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        private static string GenerateSlug(string name, int fallbackIndex)
        {
            var chars = name.Trim().ToLowerInvariant()
                .Select(c => char.IsLetterOrDigit(c) ? c : '-')
                .ToArray();

            string slug = new string(chars).Trim('-');
            while (slug.Contains("--", StringComparison.Ordinal))
            {
                slug = slug.Replace("--", "-", StringComparison.Ordinal);
            }

            return string.IsNullOrEmpty(slug) ? $"custom-{fallbackIndex}" : slug;
        }
    }
}
