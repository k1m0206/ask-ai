// Copyright (c) k1m0206. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;

namespace Community.PowerToys.Run.Plugin.AskAI.Models
{
    /// <summary>
    /// 表示一个可供快速选择的 AI 对话网站配置。
    /// </summary>
    public sealed record AiProvider
    {
        public const string QueryPlaceholder = "{query}";

        public required string Id { get; init; }

        public required string Name { get; init; }

        public string Alias { get; init; } = string.Empty;

        public required string NewChatUrl { get; init; }

        public string? PromptUrlTemplate { get; init; }

        public string? IconPath { get; init; }

        public bool EnabledByDefault { get; init; } = true;

        public bool IsCustom { get; init; }

        /// <summary>
        /// 是否支持通过 URL 查询参数直接带入提问内容。
        /// </summary>
        public bool SupportsUrlPrompt =>
            !string.IsNullOrWhiteSpace(PromptUrlTemplate) &&
            PromptUrlTemplate.Contains(QueryPlaceholder, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// 根据用户输入生成最终要打开的浏览器地址。
        /// </summary>
        public string BuildTargetUrl(string? prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt) || !SupportsUrlPrompt)
            {
                return NewChatUrl;
            }

            string encoded = Uri.EscapeDataString(prompt.Trim());
            return PromptUrlTemplate!.Replace(QueryPlaceholder, encoded, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 判断给定 token 是否精确匹配当前 AI 站点的别名、ID 或名称。
        /// </summary>
        public bool MatchesExactToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            return (!string.IsNullOrEmpty(Alias) && string.Equals(Alias, token, StringComparison.OrdinalIgnoreCase))
                || string.Equals(Id, token, StringComparison.OrdinalIgnoreCase)
                || string.Equals(Name, token, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 判断给定 token 是否前缀匹配当前 AI 站点的别名、ID 或名称。
        /// </summary>
        public bool MatchesPrefixToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            return (!string.IsNullOrEmpty(Alias) && Alias.StartsWith(token, StringComparison.OrdinalIgnoreCase))
                || Id.StartsWith(token, StringComparison.OrdinalIgnoreCase)
                || Name.StartsWith(token, StringComparison.OrdinalIgnoreCase);
        }
    }
}
