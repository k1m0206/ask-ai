// Copyright (c) k1m0206. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Community.PowerToys.Run.Plugin.AskAI.Models;

namespace Community.PowerToys.Run.Plugin.AskAI.Services
{
    /// <summary>
    /// 表示一条解析后的候选动作（打开指定 AI 的新对话页或带入提问）。
    /// </summary>
    public sealed record AskAiCandidate(
        AiProvider Provider,
        string Prompt,
        int Score,
        bool IsAliasMatch);

    /// <summary>
    /// 解析 PowerToys Run 中的查询输入，生成有序的 AI 快速选择候选项。
    /// </summary>
    public static class QueryParser
    {
        private const int AliasExactScore = 2000;
        private const int PrefixFilterBaseScore = 1500;
        private const int DefaultBaseScore = 1000;
        private const int GlobalResultScore = 0;

        public static List<AskAiCandidate> BuildCandidates(
            string? rawSearch,
            IReadOnlyList<AiProvider> enabledProviders,
            bool enableAliasPrefix,
            bool isGlobalQuery = false)
        {
            var candidates = new List<AskAiCandidate>();
            if (enabledProviders.Count == 0)
            {
                return candidates;
            }

            string trimmed = rawSearch?.Trim() ?? string.Empty;

            // 0. 全局搜索模式（未输入 aa 直接在 Run 输入栏打字）：
            //    - 空输入不展示，避免污染空闲启动器
            //    - 不识别短别名，整句直接作为提问，防止搜索本地应用（如 c、g、k）时误触发
            //    - 使用低分（0）排在本地应用/文件等常规结果下方，按配置顺序展示全部已启用 AI
            if (isGlobalQuery)
            {
                if (string.IsNullOrEmpty(trimmed))
                {
                    return candidates;
                }

                for (int i = 0; i < enabledProviders.Count; i++)
                {
                    candidates.Add(new AskAiCandidate(enabledProviders[i], trimmed, GlobalResultScore, false));
                }

                return candidates;
            }

            // 1. 无输入：展示全部已启用的 AI 站点，一键打开新对话页面
            if (string.IsNullOrEmpty(trimmed))
            {
                for (int i = 0; i < enabledProviders.Count; i++)
                {
                    candidates.Add(new AskAiCandidate(enabledProviders[i], string.Empty, DefaultBaseScore - i, false));
                }

                return candidates;
            }

            // 2. 尝试识别首词别名（例如 "g 帮我总结" 或 "ds"）
            if (enableAliasPrefix)
            {
                int firstSpace = trimmed.IndexOf(' ');
                string firstToken = firstSpace < 0 ? trimmed : trimmed[..firstSpace];
                string remainder = firstSpace < 0 ? string.Empty : trimmed[(firstSpace + 1)..].TrimStart();

                AiProvider? exactMatch = null;
                foreach (var provider in enabledProviders)
                {
                    if (provider.MatchesExactToken(firstToken))
                    {
                        exactMatch = provider;
                        break;
                    }
                }

                if (exactMatch is not null)
                {
                    candidates.Add(new AskAiCandidate(exactMatch, remainder, AliasExactScore, true));

                    // 若有完整文本，仍保留其余 AI 的完整提问备选（防止正常问题碰巧以别名词开头）
                    for (int i = 0; i < enabledProviders.Count; i++)
                    {
                        var provider = enabledProviders[i];
                        if (ReferenceEquals(provider, exactMatch))
                        {
                            continue;
                        }

                        candidates.Add(new AskAiCandidate(provider, trimmed, DefaultBaseScore - i, false));
                    }

                    return candidates;
                }

                // 单词输入且前缀匹配某个 AI 名称/别名（例如输入 "deep"、"gem"、"kim"），优先给出直达新对话选项
                if (firstSpace < 0)
                {
                    int matchRank = 0;
                    var matchedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var provider in enabledProviders)
                    {
                        if (provider.MatchesPrefixToken(firstToken))
                        {
                            candidates.Add(new AskAiCandidate(provider, string.Empty, PrefixFilterBaseScore - matchRank, true));
                            matchedIds.Add(provider.Id);
                            matchRank++;
                        }
                    }

                    // 同时也列出所有 AI 的提问项，避免用户本来就只想问一个单词
                    for (int i = 0; i < enabledProviders.Count; i++)
                    {
                        candidates.Add(new AskAiCandidate(enabledProviders[i], trimmed, DefaultBaseScore - i, false));
                    }

                    return candidates;
                }
            }

            // 3. 常规提问：所有已启用的 AI 按配置顺序排列，随时上下键选择
            for (int i = 0; i < enabledProviders.Count; i++)
            {
                candidates.Add(new AskAiCandidate(enabledProviders[i], trimmed, DefaultBaseScore - i, false));
            }

            return candidates;
        }
    }
}
