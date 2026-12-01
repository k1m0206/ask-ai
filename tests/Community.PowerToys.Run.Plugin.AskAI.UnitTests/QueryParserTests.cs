using System.Collections.Generic;
using System.Linq;
using Community.PowerToys.Run.Plugin.AskAI.Services;
using Microsoft.PowerToys.Settings.UI.Library;
using Wox.Plugin;
using Xunit;

namespace Community.PowerToys.Run.Plugin.AskAI.UnitTests
{
    public class QueryParserTests
    {
        [Fact]
        public void BuildCandidates_EmptySearch_ReturnsAllEnabledProvidersInOrder()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates(string.Empty, providers, enableAliasPrefix: true);

            Assert.Equal(providers.Count, candidates.Count);
            Assert.All(candidates, c => Assert.Equal(string.Empty, c.Prompt));
            Assert.True(candidates[0].Score > candidates[1].Score);
            Assert.Equal("gemini", candidates[0].Provider.Id);
        }

        [Fact]
        public void BuildCandidates_ExactAliasWithPrompt_PrioritizesMatchedProviderAndStripsAlias()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("ds 如何优化 SQL 查询", providers, enableAliasPrefix: true);

            Assert.Equal("deepseek", candidates[0].Provider.Id);
            Assert.Equal("如何优化 SQL 查询", candidates[0].Prompt);
            Assert.True(candidates[0].IsAliasMatch);
            Assert.True(candidates[0].Score > candidates[1].Score);

            // 其余站点保留完整原始查询，防止误判
            Assert.Equal("ds 如何优化 SQL 查询", candidates[1].Prompt);
        }

        [Fact]
        public void BuildCandidates_ExactAliasOnly_PrioritizesNewChatForThatProvider()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("k", providers, enableAliasPrefix: true);

            Assert.Equal("kimi", candidates[0].Provider.Id);
            Assert.Equal(string.Empty, candidates[0].Prompt);
            Assert.True(candidates[0].IsAliasMatch);
        }

        [Fact]
        public void BuildCandidates_SingleWordPrefix_PrioritizesMatchingProviderAndKeepsAskOptions()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("deep", providers, enableAliasPrefix: true);

            Assert.Equal("deepseek", candidates[0].Provider.Id);
            Assert.Equal(string.Empty, candidates[0].Prompt);
            Assert.Contains(candidates, c => c.Provider.Id == "gemini" && c.Prompt == "deep");
        }

        [Fact]
        public void BuildCandidates_DisabledAliasPrefix_TreatsFirstWordAsPartOfPrompt()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("g hello", providers, enableAliasPrefix: false);

            Assert.All(candidates, c => Assert.Equal("g hello", c.Prompt));
            Assert.Equal("gemini", candidates[0].Provider.Id);
        }

        [Fact]
        public void MainQuery_ReturnsResultsWithContextMenus()
        {
            using var plugin = new Main();
            var results = plugin.Query(new Query("aa g 写一首诗", "aa"));

            Assert.NotEmpty(results);
            Assert.Contains("Gemini", results[0].Title);
            Assert.Contains("写一首诗", results[0].Title);
            Assert.Equal("https://gemini.google.com/app?q=%E5%86%99%E4%B8%80%E9%A6%96%E8%AF%97", results[0].ProgramArguments);

            var menus = plugin.LoadContextMenus(results[0]);
            Assert.Equal(3, menus.Count);
        }

        [Fact]
        public void MainUpdateSettings_AddsCustomProviderAndReordersResults()
        {
            using var plugin = new Main();
            var settings = new PowerLauncherPluginSettings
            {
                AdditionalOptions = new List<PluginAdditionalOption>
                {
                    new() { Key = "EnableAliasPrefix", Value = true },
                    new() { Key = "CopyPromptWhenNoUrlParam", Value = true },
                    new() { Key = "AlwaysCopyPrompt", Value = false },
                    new() { Key = "ProviderOrder", TextValue = "poe, ds, g" },
                    new() { Key = "CustomProviders", TextValue = "POE | poe | https://poe.com/" },
                    new() { Key = ProviderRegistry.GetSettingKey("gemini"), Value = true },
                    new() { Key = ProviderRegistry.GetSettingKey("deepseek"), Value = true },
                    new() { Key = ProviderRegistry.GetSettingKey("chatgpt"), Value = false },
                    new() { Key = ProviderRegistry.GetSettingKey("claude"), Value = false },
                    new() { Key = ProviderRegistry.GetSettingKey("kimi"), Value = false },
                    new() { Key = ProviderRegistry.GetSettingKey("perplexity"), Value = false },
                    new() { Key = ProviderRegistry.GetSettingKey("grok"), Value = false },
                },
            };

            plugin.UpdateSettings(settings);
            var results = plugin.Query(new Query("aa", "aa"));

            Assert.Equal(3, results.Count);
            Assert.Contains("POE", results[0].Title);
            Assert.Contains("DeepSeek", results[1].Title);
            Assert.Contains("Gemini", results[2].Title);
        }
    }
}
