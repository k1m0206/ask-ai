using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Community.PowerToys.Run.Plugin.AskAI.Services;
using Xunit;

namespace Community.PowerToys.Run.Plugin.AskAI.UnitTests
{
    public class ProviderRegistryTests
    {
        [Fact]
        public void DefaultResolvedProviders_IncludesTop10PopularAiSitesInOrder()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);

            Assert.Equal(
                new[] { "gemini", "chatgpt", "claude", "deepseek", "kimi", "perplexity", "grok", "doubao", "qwen", "yuanbao" },
                providers.Select(p => p.Id).ToArray());
        }

        [Fact]
        public void BuiltInProviders_HaveUniqueIdsAliasesAndExistingIconFiles()
        {
            var providers = ProviderRegistry.BuiltInProviders;
            Assert.True(providers.Count >= 36);

            // Id 与 Alias 不允许重复
            Assert.Equal(providers.Count, providers.Select(p => p.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Equal(providers.Count, providers.Select(p => p.Alias).Distinct(StringComparer.OrdinalIgnoreCase).Count());

            // 校验每一个内置站点的深浅色图标文件都已正确复制到输出目录
            string baseDir = AppContext.BaseDirectory;
            foreach (var p in providers)
            {
                string? darkIcon = p.ResolveIconPath(isLightTheme: false);
                string? lightIcon = p.ResolveIconPath(isLightTheme: true);

                Assert.False(string.IsNullOrWhiteSpace(darkIcon), $"Missing dark icon for {p.Id}");
                Assert.False(string.IsNullOrWhiteSpace(lightIcon), $"Missing light icon for {p.Id}");
                Assert.True(File.Exists(Path.Combine(baseDir, darkIcon!)), $"Dark icon file not found: {darkIcon}");
                Assert.True(File.Exists(Path.Combine(baseDir, lightIcon!)), $"Light icon file not found: {lightIcon}");
            }
        }

        [Fact]
        public void ThemedProviders_ResolveDifferentIconsForDarkAndLightModes()
        {
            var kimi = ProviderRegistry.BuiltInProviders.First(p => p.Id == "kimi");
            var chatgpt = ProviderRegistry.BuiltInProviders.First(p => p.Id == "chatgpt");
            var gemini = ProviderRegistry.BuiltInProviders.First(p => p.Id == "gemini");

            Assert.Equal("Images/providers/kimi.dark.png", kimi.ResolveIconPath(isLightTheme: false));
            Assert.Equal("Images/providers/kimi.light.png", kimi.ResolveIconPath(isLightTheme: true));
            Assert.Equal("Images/providers/chatgpt.dark.png", chatgpt.ResolveIconPath(isLightTheme: false));
            Assert.Equal("Images/providers/chatgpt.light.png", chatgpt.ResolveIconPath(isLightTheme: true));
            Assert.Equal("Images/providers/gemini.png", gemini.ResolveIconPath(isLightTheme: true));
        }

        [Fact]
        public void BuildTargetUrl_EncodesChineseAndSpecialCharacters()
        {
            var gemini = ProviderRegistry.BuiltInProviders.First(p => p.Id == "gemini");
            var deepseek = ProviderRegistry.BuiltInProviders.First(p => p.Id == "deepseek");

            Assert.Equal("https://gemini.google.com/app", gemini.BuildTargetUrl("   "));
            Assert.Equal("https://gemini.google.com/app?q=hello%20world%20%2B%20C%23", gemini.BuildTargetUrl("hello world + C#"));
            Assert.Equal("https://chat.deepseek.com/", deepseek.BuildTargetUrl("帮我写代码"));
            Assert.False(deepseek.SupportsUrlPrompt);
            Assert.True(gemini.SupportsUrlPrompt);
        }

        [Fact]
        public void ParseCustomProviders_SupportsMultipleFormatsAndIgnoresInvalidLines()
        {
            string config = """
                # 注释行应该被忽略
                // 这行也应该被忽略
                POE | https://poe.com/
                Mistral | m | https://chat.mistral.ai/chat?q={query}
                AI Studio | studio | https://aistudio.google.com/prompts/new_chat | https://aistudio.google.com/prompts/new_chat?q={query}
                InvalidLineWithoutUrl | not-a-url
                JavaScriptScheme | javascript:alert(1)
                """;

            var custom = ProviderRegistry.ParseCustomProviders(config);

            Assert.Equal(3, custom.Count);

            Assert.Equal("POE", custom[0].Name);
            Assert.Equal("https://poe.com/", custom[0].NewChatUrl);
            Assert.False(custom[0].SupportsUrlPrompt);

            Assert.Equal("Mistral", custom[1].Name);
            Assert.Equal("m", custom[1].Alias);
            Assert.Equal("https://chat.mistral.ai/chat", custom[1].NewChatUrl);
            Assert.True(custom[1].SupportsUrlPrompt);

            Assert.Equal("AI Studio", custom[2].Name);
            Assert.Equal("studio", custom[2].Alias);
            Assert.Equal("https://aistudio.google.com/prompts/new_chat?q=hi", custom[2].BuildTargetUrl("hi"));
        }

        [Fact]
        public void ResolveEnabledProviders_AppliesOverrideAndCustomOrder()
        {
            var enabledStates = ProviderRegistry.BuiltInProviders.ToDictionary(
                p => p.Id,
                p => p.Id is "gemini" or "chatgpt" or "deepseek");

            string custom = "Gemini | gem | https://gemini.google.com/app | https://gemini.google.com/app?prompt={query}";
            var providers = ProviderRegistry.ResolveEnabledProviders(enabledStates, custom, "ds, gem, gpt");

            Assert.Equal(new[] { "deepseek", "gemini", "chatgpt" }, providers.Select(p => p.Id).ToArray());
            Assert.Equal("gem", providers[1].Alias);
            Assert.Equal("Images/providers/gemini.png", providers[1].ResolveIconPath(isLightTheme: false));
            Assert.Equal("https://gemini.google.com/app?prompt=test", providers[1].BuildTargetUrl("test"));
        }
    }
}
