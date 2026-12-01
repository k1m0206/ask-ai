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
            // === 默认启用的主力 AI（均支持 URL 直接带入提问，无需手动粘贴） ===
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
                Id = "google-ai",
                Name = "Google AI Mode",
                Alias = "ai",
                NewChatUrl = "https://www.google.com/search?udm=50",
                PromptUrlTemplate = "https://www.google.com/search?udm=50&q={query}",
                IconPathDark = "Images/providers/google-ai.png",
                EnabledByDefault = true,
            },

            // === 更多支持 URL 直接带入提问的内置 AI（设置页一键勾选启用） ===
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
                Id = "phind",
                Name = "Phind",
                Alias = "phind",
                NewChatUrl = "https://www.phind.com/",
                PromptUrlTemplate = "https://www.phind.com/search?q={query}",
                IconPathDark = "Images/providers/phind.dark.png",
                IconPathLight = "Images/providers/phind.light.png",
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
