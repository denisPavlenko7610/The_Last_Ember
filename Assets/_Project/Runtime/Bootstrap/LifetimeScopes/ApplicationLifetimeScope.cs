using System;
using LastEmber.Gameplay;
using RD.Foundation;
using RD.Menus;
using RD.SceneFlow;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Bootstrap
{
	/// <summary>
	/// Application-wide scope that lives in the Boot scene and survives scene changes: scene flow, game text and player
	/// settings. Menu and game scenes name it as their parent, so every scene shares one locale and one settings page.
	/// </summary>
	[DefaultExecutionOrder(-6000)]
	[DisallowMultipleComponent]
	public sealed class ApplicationLifetimeScope : LifetimeScope
	{
		private const string SettingsPrefix = "last-ember.settings.";

		private static ApplicationLifetimeScope _active;

		[Tooltip("Scenes the game loads by stable ID (see SceneIds).")]
		[SerializeField] private SceneCatalog _scenes;
		[Tooltip("Game string table (languages, fallback and ru/en/uk lines).")]
		[SerializeField] private TextAsset _strings;
		[Tooltip("Stable action and binding IDs used for saved player rebinds.")]
		[SerializeField] private InputActionAsset _inputActions;

		protected override void Awake()
		{
			if (_active != null && _active != this)
			{
				Destroy(gameObject);
				return;
			}
			_active = this;
			DontDestroyOnLoad(gameObject);
			base.Awake();
		}

		protected override void Configure(IContainerBuilder builder)
		{
			if (_scenes == null || _strings == null || _inputActions == null)
			{
				throw new InvalidOperationException($"{nameof(ApplicationLifetimeScope)} requires a scene catalog, string table and input actions.");
			}
			_scenes.ThrowIfInvalid();
			builder.RegisterInstance(_scenes);
			builder.RegisterInstance(_inputActions);
			builder.Register<SceneFlow>(resolver => new SceneFlow(resolver.Resolve<SceneCatalog>()), Lifetime.Singleton)
				.As<ISceneFlow>();
			builder.Register(_ => new EmberText(_strings), Lifetime.Singleton);
			builder.Register(_ => CreateSettings(), Lifetime.Singleton);
			builder.RegisterEntryPoint<ApplicationBootstrap>();
		}

		protected override void OnDestroy()
		{
			if (_active == this)
			{
				_active = null;
			}
			base.OnDestroy();
		}

		private static SettingsPage CreateSettings()
		{
			var page = new SettingsPage(new PlayerPrefsKeyValueStore(SettingsPrefix));
			SettingsSection display = page.AddSection("graphics", "Display");
			UnitySettingRows.AddDisplaySettings(display, useUnityModeNames: true);
			UnitySettingRows.AddVSync(display);
			UnitySettingRows.AddFrameRate(display, MenuProfile.Desktop);
			UnitySettingRows.AddMasterVolume(page.AddSection("audio", "Audio"));
			page.Load();
			return page;
		}
	}
}
