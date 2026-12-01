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
        public void DefaultResolvedProviders_IncludesUrlPrefillDefaultSitesInOrder()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);

            Assert.Equal(
                new[] { "chatgpt", "claude", "perplexity", "grok", "google-ai" },
                providers.Select(p => p.Id).ToArray());
        }

        [Fact]
        public void BuiltInProviders_HaveUniqueIdsAliasesUrlPromptSupportAndExistingIconFiles()
        {
            var providers = ProviderRegistry.BuiltInProviders;
            Assert.Equal(9, providers.Count);

            // 所有内置站点均必须支持 URL 直接带入提问，避免手动粘贴
            Assert.All(providers, p => Assert.True(p.SupportsUrlPrompt, $"Provider {p.Id} must support URL prompt"));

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
            var grok = ProviderRegistry.BuiltInProviders.First(p => p.Id == "grok");
            var chatgpt = ProviderRegistry.BuiltInProviders.First(p => p.Id == "chatgpt");
            var claude = ProviderRegistry.BuiltInProviders.First(p => p.Id == "claude");

            Assert.Equal("Images/providers/grok.dark.png", grok.ResolveIconPath(isLightTheme: false));
            Assert.Equal("Images/providers/grok.light.png", grok.ResolveIconPath(isLightTheme: true));
            Assert.Equal("Images/providers/chatgpt.dark.png", chatgpt.ResolveIconPath(isLightTheme: false));
            Assert.Equal("Images/providers/chatgpt.light.png", chatgpt.ResolveIconPath(isLightTheme: true));
            Assert.Equal("Images/providers/claude.png", claude.ResolveIconPath(isLightTheme: true));
        }

        [Fact]
        public void BuildTargetUrl_EncodesChineseAndSpecialCharacters()
        {
            var chatgpt = ProviderRegistry.BuiltInProviders.First(p => p.Id == "chatgpt");
            var customNoQuery = ProviderRegistry.ParseCustomProviders("MyChat | mc | https://example.com/chat")[0];

            Assert.Equal("https://chatgpt.com/", chatgpt.BuildTargetUrl("   "));
            Assert.Equal("https://chatgpt.com/?q=hello%20world%20%2B%20C%23", chatgpt.BuildTargetUrl("hello world + C#"));
            Assert.Equal("https://example.com/chat", customNoQuery.BuildTargetUrl("帮我写代码"));
            Assert.False(customNoQuery.SupportsUrlPrompt);
            Assert.True(chatgpt.SupportsUrlPrompt);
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
                p => p.Id is "claude" or "chatgpt" or "perplexity");

            string custom = "Claude | cl | https://claude.ai/new | https://claude.ai/new?prompt={query}";
            var providers = ProviderRegistry.ResolveEnabledProviders(enabledStates, custom, "p, cl, gpt");

            Assert.Equal(new[] { "perplexity", "claude", "chatgpt" }, providers.Select(p => p.Id).ToArray());
            Assert.Equal("cl", providers[1].Alias);
            Assert.Equal("Images/providers/claude.png", providers[1].ResolveIconPath(isLightTheme: false));
            Assert.Equal("https://claude.ai/new?prompt=test", providers[1].BuildTargetUrl("test"));
        }
    }
}
