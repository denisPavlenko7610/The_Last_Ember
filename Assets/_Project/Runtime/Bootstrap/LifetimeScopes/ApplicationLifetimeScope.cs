using System;
using LastEmber.Gameplay;
using LastEmber.UI;
using RD.Audio;
using RD.Foundation;
using RD.Menus;
using RD.SceneFlow;
using RD.DependencyInjection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Bootstrap
{
	/// <summary>
	/// Application-wide scope that lives in the Boot scene and survives scene changes: scene flow, game text and player
	/// settings. Menu and game scopes build as children of it, so every scene shares one locale and one settings page.
	/// </summary>
	[DefaultExecutionOrder(-6000)]
	[DisallowMultipleComponent]
	public sealed class ApplicationLifetimeScope : LifetimeScope
	{
		private const string SettingsPrefix = "last-ember.settings.";

		private static ApplicationLifetimeScope _active;

		public static ApplicationLifetimeScope Active => _active;

		[Tooltip("Scenes the game loads by stable ID (see SceneIds).")]
		[SerializeField] private SceneCatalog _scenes;
		[Tooltip("Game string table (languages, fallback and ru/en/uk lines).")]
		[SerializeField] private TextAsset _strings;
		[Tooltip("Stable action and binding IDs used for saved player rebinds.")]
		[SerializeField] private InputActionAsset _inputActions;
		[Tooltip("Short interface click sound used by authored UI buttons.")]
		[SerializeField] private AudioCue _uiClickCue;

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

		protected override void Configure(ContainerBuilder builder)
		{
			if (_scenes == null || _strings == null || _inputActions == null || _uiClickCue == null)
			{
				throw new InvalidOperationException($"{nameof(ApplicationLifetimeScope)} requires a scene catalog, string table, input actions and UI click cue.");
			}
			_scenes.ThrowIfInvalid();
			builder.RegisterInstance(_scenes);
			builder.RegisterInstance(_inputActions);
			builder.RegisterInstance(_uiClickCue);
			builder.RegisterFactory<SceneFlow>(resolver => new SceneFlow(resolver.Resolve<SceneCatalog>()), Lifetime.Singleton)
				.As<ISceneFlow>();
			builder.RegisterFactory<EmberText>(_ => new EmberText(_strings), Lifetime.Singleton);
			builder.Register<UserInterfaceScale>(Lifetime.Singleton);
			builder.RegisterFactory<SettingsPage>(resolver => CreateSettings(resolver.Resolve<UserInterfaceScale>()), Lifetime.Singleton);
			builder.RegisterEntryPoint<ApplicationBootstrap>();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetActive()
		{
			_active = null;
		}

		protected override void OnDestroy()
		{
			if (_active == this)
			{
				_active = null;
			}
			base.OnDestroy();
		}

		private static SettingsPage CreateSettings(UserInterfaceScale uiScale)
		{
			var page = new SettingsPage(new PlayerPrefsKeyValueStore(SettingsPrefix));
			SettingsSection display = page.AddSection("graphics", "Display");
			UnitySettingRows.AddDisplaySettings(display, useUnityModeNames: true);
			UnitySettingRows.AddVSync(display);
			UnitySettingRows.AddFrameRate(display, MenuProfile.Desktop);
			SettingsSection accessibility = page.AddSection("accessibility", "Accessibility");
			accessibility.AddSlider("ui-scale", "UI scale", UserInterfaceScale.MinimumScale,
				UserInterfaceScale.MaximumScale, UserInterfaceScale.DefaultScale, 0.05f, SliderFormat.Number,
				uiScale.SetScale);
			UnitySettingRows.AddMasterVolume(page.AddSection("audio", "Audio"));
			page.Load();
			return page;
		}
	}
}
