// Copyright (c) k1m0206. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Community.PowerToys.Run.Plugin.AskAI.Models;
using Community.PowerToys.Run.Plugin.AskAI.Properties;
using Community.PowerToys.Run.Plugin.AskAI.Services;
using ManagedCommon;
using Microsoft.PowerToys.Settings.UI.Library;
using Wox.Infrastructure;
using Wox.Plugin;
using Wox.Plugin.Logger;
using BrowserInfo = Wox.Plugin.Common.DefaultBrowserInfo;

namespace Community.PowerToys.Run.Plugin.AskAI
{
    public class Main : IPlugin, IPluginI18n, IContextMenu, ISettingProvider, IReloadable, IDisposable
    {
        private const string EnableAliasPrefixKey = "EnableAliasPrefix";
        private const string CopyFallbackKey = "CopyPromptWhenNoUrlParam";
        private const string AlwaysCopyPromptKey = "AlwaysCopyPrompt";
        private const string ProviderOrderKey = "ProviderOrder";
        private const string CustomProvidersKey = "CustomProviders";

        private const string ContextMenuFontFamily = "Segoe Fluent Icons,Segoe MDL2 Assets";

        private readonly Dictionary<string, bool> _builtInEnabledStates = new(StringComparer.OrdinalIgnoreCase);

        private PluginInitContext? _context;
        private string _iconPath = "Images/AskAI.dark.png";
        private bool _isLightTheme;
        private bool _disposed;

        private bool _enableAliasPrefix = true;
        private bool _copyPromptWhenNoUrlParam = true;
        private bool _alwaysCopyPrompt;
        private string _providerOrder = string.Empty;
        private string _customProvidersRaw = string.Empty;
        private List<AiProvider> _enabledProviders = new();

        public Main()
        {
            foreach (var provider in ProviderRegistry.BuiltInProviders)
            {
                _builtInEnabledStates[provider.Id] = provider.EnabledByDefault;
            }

            RebuildProviders();
        }

        public static string PluginID => "9563FF6C1A5D40DCACF5FEA3122D9926";

        public string Name => Resources.plugin_name;

        public string Description => Resources.plugin_description;

        public IEnumerable<PluginAdditionalOption> AdditionalOptions
        {
            get
            {
                var options = new List<PluginAdditionalOption>
                {
                    new()
                    {
                        Key = EnableAliasPrefixKey,
                        DisplayLabel = Resources.setting_enable_alias_label,
                        DisplayDescription = Resources.setting_enable_alias_desc,
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                        Value = true,
                    },
                    new()
                    {
                        Key = CopyFallbackKey,
                        DisplayLabel = Resources.setting_copy_fallback_label,
                        DisplayDescription = Resources.setting_copy_fallback_desc,
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                        Value = true,
                    },
                    new()
                    {
                        Key = AlwaysCopyPromptKey,
                        DisplayLabel = Resources.setting_always_copy_label,
                        DisplayDescription = Resources.setting_always_copy_desc,
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                        Value = false,
                    },
                    new()
                    {
                        Key = ProviderOrderKey,
                        DisplayLabel = Resources.setting_order_label,
                        DisplayDescription = Resources.setting_order_desc,
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Textbox,
                        TextValue = string.Empty,
                        PlaceholderText = "g, gpt, c, ds, k, p, grok",
                    },
                    new()
                    {
                        Key = CustomProvidersKey,
                        DisplayLabel = Resources.setting_custom_providers_label,
                        DisplayDescription = Resources.setting_custom_providers_desc,
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.MultilineTextbox,
                        TextValue = string.Empty,
                        PlaceholderText = "POE | poe | https://poe.com/\nMistral | mistral | https://chat.mistral.ai/chat | https://chat.mistral.ai/chat?q={query}",
                    },
                };

                foreach (var provider in ProviderRegistry.BuiltInProviders)
                {
                    options.Add(new PluginAdditionalOption
                    {
                        Key = ProviderRegistry.GetSettingKey(provider.Id),
                        DisplayLabel = string.Format(CultureInfo.CurrentCulture, Resources.setting_enable_provider_label, provider.Name),
                        DisplayDescription = string.Format(CultureInfo.CurrentCulture, Resources.setting_enable_provider_desc, provider.Alias, provider.NewChatUrl),
                        PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                        Value = provider.EnabledByDefault,
                    });
                }

                return options;
            }
        }

        public Control CreateSettingPanel() => throw new NotImplementedException();

        public void UpdateSettings(PowerLauncherPluginSettings settings)
        {
            if (settings?.AdditionalOptions is null)
            {
                return;
            }

            var options = settings.AdditionalOptions;

            _enableAliasPrefix = GetBoolOption(options, EnableAliasPrefixKey, true);
            _copyPromptWhenNoUrlParam = GetBoolOption(options, CopyFallbackKey, true);
            _alwaysCopyPrompt = GetBoolOption(options, AlwaysCopyPromptKey, false);
            _providerOrder = GetTextOption(options, ProviderOrderKey);
            _customProvidersRaw = GetMultilineOption(options, CustomProvidersKey);

            foreach (var provider in ProviderRegistry.BuiltInProviders)
            {
                string key = ProviderRegistry.GetSettingKey(provider.Id);
                _builtInEnabledStates[provider.Id] = GetBoolOption(options, key, provider.EnabledByDefault);
            }

            RebuildProviders();
        }

        public void Init(PluginInitContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _context.API.ThemeChanged += OnThemeChanged;
            UpdateIconPath(_context.API.GetCurrentTheme());
            BrowserInfo.UpdateIfTimePassed();
        }

        public List<Result> Query(Query query)
        {
            ArgumentNullException.ThrowIfNull(query);

            bool isGlobalQuery = string.IsNullOrEmpty(query.ActionKeyword);

            var providers = _enabledProviders;
            if (providers.Count == 0)
            {
                if (isGlobalQuery)
                {
                    return new List<Result>(0);
                }

                return new List<Result>
                {
                    new()
                    {
                        Title = Resources.no_providers_title,
                        SubTitle = Resources.no_providers_subtitle,
                        IcoPath = _iconPath,
                        Score = 100,
                    },
                };
            }

            var candidates = QueryParser.BuildCandidates(query.Search, providers, _enableAliasPrefix, isGlobalQuery);
            if (candidates.Count == 0)
            {
                return new List<Result>(0);
            }

            string browserName = BrowserInfo.Name ?? BrowserInfo.MSEdgeName;
            var results = new List<Result>(candidates.Count);

            foreach (var candidate in candidates)
            {
                results.Add(CreateResult(candidate, browserName));
            }

            return results;
        }

        public List<ContextMenuResult> LoadContextMenus(Result selectedResult)
        {
            if (selectedResult?.ContextData is not AskAiResultData data)
            {
                return new List<ContextMenuResult>(0);
            }

            var menus = new List<ContextMenuResult>
            {
                new()
                {
                    PluginName = Name,
                    Title = Resources.context_open_homepage,
                    Glyph = "\xE8A7",
                    FontFamily = ContextMenuFontFamily,
                    AcceleratorKey = Key.O,
                    AcceleratorModifiers = ModifierKeys.Control | ModifierKeys.Shift,
                    Action = _ => OpenUrlInDefaultBrowser(data.Provider.NewChatUrl),
                },
                new()
                {
                    PluginName = Name,
                    Title = Resources.context_copy_url,
                    Glyph = "\xE8C8",
                    FontFamily = ContextMenuFontFamily,
                    AcceleratorKey = Key.C,
                    AcceleratorModifiers = ModifierKeys.Control,
                    Action = _ => TryCopyToClipboard(data.TargetUrl),
                },
            };

            if (!string.IsNullOrWhiteSpace(data.Prompt))
            {
                menus.Add(new ContextMenuResult
                {
                    PluginName = Name,
                    Title = Resources.context_copy_prompt,
                    Glyph = "\xE8C8",
                    FontFamily = ContextMenuFontFamily,
                    AcceleratorKey = Key.C,
                    AcceleratorModifiers = ModifierKeys.Control | ModifierKeys.Shift,
                    Action = _ => TryCopyToClipboard(data.Prompt),
                });
            }

            return menus;
        }

        public string GetTranslatedPluginTitle() => Resources.plugin_name;

        public string GetTranslatedPluginDescription() => Resources.plugin_description;

        public void ReloadData()
        {
            if (_context is null)
            {
                return;
            }

            UpdateIconPath(_context.API.GetCurrentTheme());
            BrowserInfo.UpdateIfTimePassed();
            RebuildProviders();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                if (_context?.API is not null)
                {
                    _context.API.ThemeChanged -= OnThemeChanged;
                }

                _disposed = true;
            }
        }

        private Result CreateResult(AskAiCandidate candidate, string browserName)
        {
            AiProvider provider = candidate.Provider;
            string prompt = candidate.Prompt;
            bool hasPrompt = !string.IsNullOrWhiteSpace(prompt);
            string targetUrl = provider.BuildTargetUrl(prompt);
            bool shouldCopyPrompt = hasPrompt && (_alwaysCopyPrompt || (_copyPromptWhenNoUrlParam && !provider.SupportsUrlPrompt));

            string title;
            string subtitle;

            if (!hasPrompt)
            {
                title = string.Format(CultureInfo.CurrentCulture, Resources.open_new_chat_title, provider.Name);
                subtitle = string.IsNullOrWhiteSpace(provider.Alias)
                    ? string.Format(CultureInfo.CurrentCulture, Resources.open_new_chat_subtitle, browserName)
                    : string.Format(CultureInfo.CurrentCulture, Resources.open_new_chat_subtitle_with_alias, browserName, provider.Alias);
            }
            else
            {
                title = string.Format(CultureInfo.CurrentCulture, Resources.ask_provider_title, provider.Name, prompt);
                if (provider.SupportsUrlPrompt)
                {
                    subtitle = string.Format(CultureInfo.CurrentCulture, Resources.ask_provider_subtitle_url, provider.Name, browserName);
                }
                else if (shouldCopyPrompt)
                {
                    subtitle = string.Format(CultureInfo.CurrentCulture, Resources.ask_provider_subtitle_clipboard, provider.Name, browserName);
                }
                else
                {
                    subtitle = string.Format(CultureInfo.CurrentCulture, Resources.ask_provider_subtitle_open_only, provider.Name, browserName);
                }
            }

            var contextData = new AskAiResultData(provider, prompt, targetUrl);

            return new Result
            {
                Title = title,
                SubTitle = subtitle,
                QueryTextDisplay = hasPrompt ? prompt : provider.Name,
                IcoPath = provider.ResolveIconPath(_isLightTheme) ?? _iconPath,
                ProgramArguments = targetUrl,
                Score = candidate.Score,
                ContextData = contextData,
                Action = _ =>
                {
                    if (shouldCopyPrompt)
                    {
                        TryCopyToClipboard(prompt);
                    }

                    return OpenUrlInDefaultBrowser(targetUrl);
                },
            };
        }

        private bool OpenUrlInDefaultBrowser(string url)
        {
            BrowserInfo.UpdateIfTimePassed();

            bool opened = !string.IsNullOrWhiteSpace(BrowserInfo.Path)
                ? Helper.OpenCommandInShell(BrowserInfo.Path, BrowserInfo.ArgumentsPattern, url)
                : Helper.OpenInShell(url);

            if (!opened)
            {
                // 若默认浏览器路径启动失败，再尝试一次系统默认 URL 关联打开
                opened = Helper.OpenInShell(url);
            }

            if (!opened)
            {
                string browserName = BrowserInfo.Name ?? BrowserInfo.MSEdgeName;
                string errorMsg = string.Format(CultureInfo.CurrentCulture, Resources.open_failed, browserName);
                Log.Error(errorMsg, GetType());
                _context?.API?.ShowMsg($"Plugin: {Name}", errorMsg);
                return false;
            }

            return true;
        }

        private void RebuildProviders()
        {
            _enabledProviders = ProviderRegistry.ResolveEnabledProviders(
                _builtInEnabledStates,
                _customProvidersRaw,
                _providerOrder);
        }

        private void OnThemeChanged(Theme oldTheme, Theme newTheme)
        {
            UpdateIconPath(newTheme);
        }

        private void UpdateIconPath(Theme theme)
        {
            _isLightTheme = theme == Theme.Light || theme == Theme.HighContrastWhite;
            _iconPath = _isLightTheme
                ? "Images/AskAI.light.png"
                : "Images/AskAI.dark.png";
        }

        private static bool GetBoolOption(IEnumerable<PluginAdditionalOption> options, string key, bool defaultValue)
        {
            var option = options.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
            return option?.Value ?? defaultValue;
        }

        private static string GetTextOption(IEnumerable<PluginAdditionalOption> options, string key)
        {
            var option = options.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
            return option?.TextValue ?? string.Empty;
        }

        private static string GetMultilineOption(IEnumerable<PluginAdditionalOption> options, string key)
        {
            var option = options.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
            if (option is null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrEmpty(option.TextValue))
            {
                return option.TextValue;
            }

            if (option.TextValueAsMultilineList is { Count: > 0 })
            {
                return string.Join(Environment.NewLine, option.TextValueAsMultilineList);
            }

            return string.Empty;
        }

        private static bool TryCopyToClipboard(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            try
            {
                if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
                {
                    Clipboard.SetDataObject(text, true);
                    return true;
                }

                if (Application.Current?.Dispatcher is not null)
                {
                    Application.Current.Dispatcher.Invoke(() => Clipboard.SetDataObject(text, true));
                    return true;
                }

                bool copied = false;
                var staThread = new Thread(() =>
                {
                    try
                    {
                        Clipboard.SetDataObject(text, true);
                        copied = true;
                    }
                    catch
                    {
                        copied = false;
                    }
                });
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.Start();
                staThread.Join(TimeSpan.FromSeconds(1));
                return copied;
            }
            catch (Exception ex)
            {
                Log.Exception("Failed to copy text to clipboard.", ex, typeof(Main));
                return false;
            }
        }

        private sealed record AskAiResultData(AiProvider Provider, string Prompt, string TargetUrl);
    }
}
