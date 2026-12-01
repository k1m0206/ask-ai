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
            Assert.Equal("chatgpt", candidates[0].Provider.Id);
        }

        [Fact]
        public void BuildCandidates_ExactAliasWithPrompt_PrioritizesMatchedProviderAndStripsAlias()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("p 如何优化 SQL 查询", providers, enableAliasPrefix: true);

            Assert.Equal("perplexity", candidates[0].Provider.Id);
            Assert.Equal("如何优化 SQL 查询", candidates[0].Prompt);
            Assert.True(candidates[0].IsAliasMatch);
            Assert.True(candidates[0].Score > candidates[1].Score);

            // 其余站点保留完整原始查询，防止误判
            Assert.Equal("p 如何优化 SQL 查询", candidates[1].Prompt);
        }

        [Fact]
        public void BuildCandidates_ExactAliasOnly_PrioritizesNewChatForThatProvider()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("c", providers, enableAliasPrefix: true);

            Assert.Equal("claude", candidates[0].Provider.Id);
            Assert.Equal(string.Empty, candidates[0].Prompt);
            Assert.True(candidates[0].IsAliasMatch);
        }

        [Fact]
        public void BuildCandidates_SingleWordPrefix_PrioritizesMatchingProviderAndKeepsAskOptions()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("perp", providers, enableAliasPrefix: true);

            Assert.Equal("perplexity", candidates[0].Provider.Id);
            Assert.Equal(string.Empty, candidates[0].Prompt);
            Assert.Contains(candidates, c => c.Provider.Id == "chatgpt" && c.Prompt == "perp");
        }

        [Fact]
        public void BuildCandidates_DisabledAliasPrefix_TreatsFirstWordAsPartOfPrompt()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("gpt hello", providers, enableAliasPrefix: false);

            Assert.All(candidates, c => Assert.Equal("gpt hello", c.Prompt));
            Assert.Equal("chatgpt", candidates[0].Provider.Id);
        }

        [Fact]
        public void MainQuery_ReturnsResultsWithContextMenus()
        {
            using var plugin = new Main();
            var results = plugin.Query(new Query("aa gpt 写一首诗", "aa"));

            Assert.NotEmpty(results);
            Assert.Contains("ChatGPT", results[0].Title);
            Assert.Contains("写一首诗", results[0].Title);
            Assert.Equal("https://chatgpt.com/?q=%E5%86%99%E4%B8%80%E9%A6%96%E8%AF%97", results[0].ProgramArguments);

            var menus = plugin.LoadContextMenus(results[0]);
            Assert.Equal(3, menus.Count);
        }

        [Fact]
        public void MainUpdateSettings_AddsCustomProviderAndReordersResults()
        {
            using var plugin = new Main();
            var options = new List<PluginAdditionalOption>
            {
                new() { Key = "EnableAliasPrefix", Value = true },
                new() { Key = "CopyPromptWhenNoUrlParam", Value = true },
                new() { Key = "AlwaysCopyPrompt", Value = false },
                new() { Key = "ProviderOrder", TextValue = "myai, p, gpt" },
                new() { Key = "CustomProviders", TextValue = "MyAI | myai | https://example.com/chat" },
            };

            foreach (var p in ProviderRegistry.BuiltInProviders)
            {
                options.Add(new PluginAdditionalOption
                {
                    Key = ProviderRegistry.GetSettingKey(p.Id),
                    Value = p.Id is "chatgpt" or "perplexity",
                });
            }

            var settings = new PowerLauncherPluginSettings { AdditionalOptions = options };
            plugin.UpdateSettings(settings);
            var results = plugin.Query(new Query("aa", "aa"));

            Assert.Equal(3, results.Count);
            Assert.Contains("MyAI", results[0].Title);
            Assert.Contains("Perplexity", results[1].Title);
            Assert.Contains("ChatGPT", results[2].Title);
        }

        [Fact]
        public void BuildCandidates_GlobalEmptySearch_ReturnsEmpty()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("   ", providers, enableAliasPrefix: true, isGlobalQuery: true);

            Assert.Empty(candidates);
        }

        [Fact]
        public void BuildCandidates_GlobalSearch_ReturnsAllEnabledProvidersWithLowScoreAndNoAliasStripping()
        {
            var providers = ProviderRegistry.ResolveEnabledProviders(null, null, null);
            var candidates = QueryParser.BuildCandidates("g 写一段代码", providers, enableAliasPrefix: true, isGlobalQuery: true);

            Assert.Equal(providers.Count, candidates.Count);
            Assert.All(candidates, c =>
            {
                Assert.Equal("g 写一段代码", c.Prompt);
                Assert.Equal(0, c.Score);
                Assert.False(c.IsAliasMatch);
            });
            Assert.Equal(providers.Select(p => p.Id), candidates.Select(c => c.Provider.Id));
        }

        [Fact]
        public void MainQuery_GlobalQuery_ReturnsAllEnabledProvidersAtLowScore()
        {
            using var plugin = new Main();
            var results = plugin.Query(new Query("如何写快速排序", string.Empty));

            Assert.Equal(5, results.Count);
            Assert.All(results, r => Assert.Equal(0, r.Score));
            Assert.Contains("ChatGPT", results[0].Title);
            Assert.Contains("如何写快速排序", results[0].Title);
        }

        [Fact]
        public void MainQuery_GlobalEmptyOrNoProviders_ReturnsEmpty()
        {
            using var plugin = new Main();
            Assert.Empty(plugin.Query(new Query(string.Empty, string.Empty)));

            var disableAll = ProviderRegistry.BuiltInProviders
                .Select(p => new PluginAdditionalOption
                {
                    Key = ProviderRegistry.GetSettingKey(p.Id),
                    Value = false,
                })
                .ToList();

            plugin.UpdateSettings(new PowerLauncherPluginSettings { AdditionalOptions = disableAll });

            // 全局模式下未启用任何 AI 时静默返回空，避免污染常规搜索
            Assert.Empty(plugin.Query(new Query("hello", string.Empty)));

            // 显式输入 aa 时仍提示用户去设置页启用 AI
            var keywordResults = plugin.Query(new Query("aa", "aa"));
            Assert.Single(keywordResults);
        }
    }
}
