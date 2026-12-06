using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using LastEmber.Core;
using RD.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Gameplay
{
	/// <summary>
	/// Game text from the authored string table (ru/en/uk). One instance lives in the application scope, so the chosen
	/// locale is shared by every scene; the table asset is supplied by composition, never looked up by name.
	/// </summary>
	public sealed class EmberText : IDisposable
	{
		private const string LocalePreference = "last-ember.locale";
		private const string LanguageNamePrefix = "language.";
		private readonly LocalizationService _localization;
		private readonly CatalogProvider _catalog;

		public EmberText(TextAsset table)
		{
			_catalog = new CatalogProvider(table);
			_localization = new LocalizationService(_catalog);
		}

		public string Locale => _localization.CurrentLocale;
		/// <summary>Locale codes declared by the table, in table order.</summary>
		public IReadOnlyList<string> Locales => _catalog.Languages;
		/// <summary>The language's own name (key <c>language.&lt;code&gt;</c>), the same in every locale.</summary>
		public string LanguageName(string locale) => Get(LanguageNamePrefix + locale);
		public string Get(string key, params object[] arguments) => _localization.Get(key, arguments);
		public string Item(string id) => Get("item." + id);
		public string Building(string id) => Get("building." + id);
		public string Stack(ItemStack stack) => $"{stack.Count} × {Item(stack.Id)}";
		public string Stacks(IEnumerable<ItemStack> stacks, string separator = ", ") => string.Join(separator, stacks.Select(Stack));

		public void Apply(VisualElement root, params (string Name, string Key)[] bindings)
		{
			foreach (var (name, key) in bindings)
			{
				root.Q<TextElement>(name).text = Get(key);
			}
		}

		public async Awaitable SetLocaleAsync(string locale, CancellationToken cancellation)
		{
			await _localization.SetLocaleAsync(locale, cancellation);
			PlayerPrefs.SetString(LocalePreference, Locale);
			PlayerPrefs.Save();
		}

		public void Dispose() => _localization.Dispose();

		private sealed class CatalogProvider : ILocalizationProvider
		{
			private readonly Dictionary<string, Entry> _entries;
			private readonly string _fallback;
			private CultureInfo _culture;

			public CatalogProvider(TextAsset asset)
			{
				if (asset == null)
				{
					throw new InvalidOperationException("EmberStrings catalog is missing.");
				}
				Catalog catalog = JsonUtility.FromJson<Catalog>(asset.text);
				if (catalog.languages == null || catalog.languages.Length == 0 || !catalog.languages.Contains(catalog.fallback))
				{
					throw new InvalidOperationException("EmberStrings must declare its languages and a fallback among them.");
				}
				Languages = catalog.languages;
				_fallback = catalog.fallback;
				_entries = catalog.strings.ToDictionary(entry => entry.id, StringComparer.Ordinal);
				string stored = PlayerPrefs.GetString(LocalePreference, _fallback);
				CurrentLocale = Languages.Contains(stored) ? stored : _fallback;
				_culture = CultureInfo.GetCultureInfo(CurrentLocale);
			}

			public string[] Languages { get; }
			public string CurrentLocale { get; private set; }
			public IReadOnlyCollection<string> AvailableLocales => Languages;
			public event Action<LocaleChanged> LocaleChanged;

			public bool TryGet(string key, object[] arguments, out string text)
			{
				text = null;
				if (!_entries.TryGetValue(key, out Entry entry))
				{
					return false;
				}
				string format = CurrentLocale switch
				{
					"ru" => entry.ru,
					"uk" => entry.uk,
					_ => entry.en
				};
				format = string.IsNullOrEmpty(format) ? entry.en : format;
				text = arguments.Length == 0 ? format : string.Format(_culture, format, arguments);
				return true;
			}

			public async Awaitable SetLocaleAsync(string locale, CancellationToken cancellationToken = default)
			{
				await Awaitable.MainThreadAsync();
				cancellationToken.ThrowIfCancellationRequested();
				string previous = CurrentLocale;
				CurrentLocale = locale;
				_culture = CultureInfo.GetCultureInfo(locale);
				LocaleChanged?.Invoke(new LocaleChanged(previous, locale));
			}
		}

		[Serializable]
		private sealed class Catalog
		{
			public string[] languages;
			public string fallback;
			public Entry[] strings;
		}

		[Serializable]
		private sealed class Entry
		{
			public string id;
			public string en;
			public string ru;
			public string uk;
		}
	}
}
