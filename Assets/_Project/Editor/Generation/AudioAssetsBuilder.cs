using System;
using LastEmber.Bootstrap;
using LastEmber.Gameplay;
using RD.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// Authors the soundscape (UX_AND_AUDIO §6): import settings of the licensed clips, AudioCue assets, the valley
	/// profile, and the sound objects in MainMenu, Valley_P0 and Roads_P0. Idempotent; create-or-update keeps GUIDs.
	/// </summary>
	public static class AudioAssetsBuilder
	{
		public const string AudioRoot = "Assets/_Project/Audio";
		public const string ProfilePath = AudioRoot + "/Soundscape_Valley.asset";
		private const string CueRoot = AudioRoot + "/Cues";
		private const string MenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
		private const string ClipRoot = "Assets/ThirdPartyAssets/Audio";
		private const string Buckley = ClipRoot + "/ScottBuckley/";
		private const string Freesound = ClipRoot + "/Freesound/";
		private const float StreamingAboveSeconds = 30f;

		private const string ColdWindClip = Freesound + "473815__guyburns__wind-during-snow-storm-1.ogg";
		private const string StormClip = Freesound + "574552__trp__winter-storm-wind-lashing-snow-distilery-190212.flac";
		private const string SnowfallClip = Freesound + "455929__florianreichelt__fresh-and-light-snowfall.wav";
		private const string CampfireClip = Freesound + "536935__defaultv__campfire.wav";
		private const string LifeClip = Freesound + "802195__mamickabeegames__fire-nature-sounds.mp3";
		private const string CreakClip = Freesound + "846045__dakenber__woodcrek_winter-tree-branch-squeak-cold_dakenber_h1e-32b.wav";

		[MenuItem("Last Ember/Build Audio Assets")]
		public static void BuildAll()
		{
			SoundscapeProfile profile = BuildAssets();
			MenuCues menu = BuildMenuCues();
			PlaceInMenuScene(menu);
			PlaceInScene(ValleySceneBuilder.ScenePath, scene => EnsureGameSoundscape(profile));
			AssetDatabase.SaveAssets();
			Debug.Log("[LastEmber] Built audio assets and placed soundscapes in MainMenu and Valley_P0.");
		}

		/// <summary>Cues and the valley profile; used by the valley scene generator as well.</summary>
		public static SoundscapeProfile BuildAssets()
		{
			ConfigureImports();
			SoundscapeProfile profile = BuilderUtility.GetOrCreate(ProfilePath, ScriptableObject.CreateInstance<SoundscapeProfile>);
			BuilderUtility.Set(profile, "_coldWind", Loop("Amb_ColdWind", ColdWindClip, 0.55f));
			BuilderUtility.Set(profile, "_storm", Loop("Amb_Storm", StormClip, 0.9f));
			BuilderUtility.Set(profile, "_snowfall", Loop("Amb_Snowfall", SnowfallClip, 0.35f));
			BuilderUtility.Set(profile, "_warmth", Loop("Amb_Warmth", CampfireClip, 0.6f));
			BuilderUtility.Set(profile, "_life", Loop("Amb_Life", LifeClip, 0.45f));
			BuilderUtility.Set(profile, "_creak", OneShot("Amb_Creak", CreakClip, 0.3f));
			BuilderUtility.Set(profile, "_firstFireTheme", Music("Mus_FirstFire", Buckley + "sb_lightindarkplaces.mp3"));
			BuilderUtility.Set(profile, "_dawnTheme", Music("Mus_Dawn", Buckley + "sb_snowfall.mp3"));
			BuilderUtility.Set(profile, "_hearthTheme", Music("Mus_HearthAwakened", Buckley + "sb_midvinter.mp3"));
			BuilderUtility.Set(profile, "_calm", Music("Mus_Calm", Buckley + "TheLongDark.mp3", Buckley + "Echoes.mp3", Buckley + "Katabasis_I.mp3"));
			EditorUtility.SetDirty(profile);
			return profile;
		}

		/// <summary>One-shot lantern chime for the human ↔ spirit transformation (Forgotten Roads).</summary>
		public static AudioCue FormShiftCue()
		{
			AudioCue cue = OneShot("Sfx_FormShift", "Assets/ThirdPartyAssets/kenney_impact-sounds/Audio/impactBell_heavy_000.ogg", 0.35f);
			AssetDatabase.SaveAssets();
			return cue;
		}

		/// <summary>Spatial bell cue for the night echo appearing (Forgotten Roads).</summary>
		public static AudioCue EchoAppearsCue()
		{
			AudioCue cue = OneShot("Sfx_EchoAppears", "Assets/ThirdPartyAssets/kenney_impact-sounds/Audio/impactBell_heavy_001.ogg",
				0.2f, spatialBlend: 1f, minDistance: 2f, maxDistance: 18f);
			AssetDatabase.SaveAssets();
			return cue;
		}

		/// <summary>Adds or updates the GameSoundscape object in the open valley scene.</summary>
		public static void EnsureGameSoundscape(SoundscapeProfile profile)
		{
			GameSoundscape soundscape = FindOrCreate<GameSoundscape>("Soundscape");
			BuilderUtility.Set(soundscape, "_profile", profile);
		}

		private readonly struct MenuCues
		{
			public MenuCues(AudioCue[] ambience, AudioCue[] playlist)
			{
				Ambience = ambience;
				Playlist = playlist;
			}

			public AudioCue[] Ambience { get; }
			public AudioCue[] Playlist { get; }
		}

		private static MenuCues BuildMenuCues() => new(
			new[]
			{
				Loop("Menu_Wind", ColdWindClip, 0.25f, fadeIn: 3f),
				Loop("Menu_Campfire", CampfireClip, 0.35f, fadeIn: 3f)
			},
			new[]
			{
				Music("Mus_Menu_WinterWaltz", Buckley + "WinterWaltz.mp3"),
				Music("Mus_Menu_Incredulity", Buckley + "Incredulity.mp3")
			});

		private static void PlaceInMenuScene(MenuCues cues) => PlaceInScene(MenuScenePath, _ =>
		{
			MenuSoundscape soundscape = FindOrCreate<MenuSoundscape>("Menu Soundscape");
			SetArray(soundscape, "_ambience", cues.Ambience);
			SetArray(soundscape, "_playlist", cues.Playlist);
		});

		private static void ConfigureImports()
		{
			foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { ClipRoot }))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				if (AssetImporter.GetAtPath(path) is not AudioImporter importer)
				{
					continue;
				}
				var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
				AudioImporterSampleSettings settings = importer.defaultSampleSettings;
				AudioClipLoadType loadType = clip != null && clip.length > StreamingAboveSeconds
					? AudioClipLoadType.Streaming
					: AudioClipLoadType.CompressedInMemory;
				if (settings.loadType == loadType && settings.compressionFormat == AudioCompressionFormat.Vorbis)
				{
					continue;
				}
				settings.loadType = loadType;
				settings.compressionFormat = AudioCompressionFormat.Vorbis;
				settings.quality = 0.6f;
				importer.defaultSampleSettings = settings;
				importer.SaveAndReimport();
			}
		}

		private static AudioCue Loop(string name, string clip, float volume, float fadeIn = 0f) =>
			Cue(name, new[] { clip }, volume, loop: true, priority: 64, fadeIn, fadeOut: 1f);

		private static AudioCue OneShot(string name, string clip, float volume, float? spatialBlend = 0f,
			float? minDistance = null, float? maxDistance = null) =>
			Cue(name, new[] { clip }, volume, loop: false, priority: 160, fadeIn: 0f, fadeOut: 0.5f, maxInstances: 1,
				spatialBlend: spatialBlend, minDistance: minDistance, maxDistance: maxDistance);

		private static AudioCue Music(string name, params string[] clips) =>
			Cue(name, clips, 0.6f, loop: false, priority: 0, fadeIn: 4f, fadeOut: 4f, maxInstances: 1);

		private static AudioCue Cue(string name, string[] clipPaths, float volume, bool loop, int priority, float fadeIn,
			float fadeOut, int maxInstances = 0, float? spatialBlend = null, float? minDistance = null, float? maxDistance = null)
		{
			AudioCue cue = BuilderUtility.GetOrCreate($"{CueRoot}/{name}.asset", ScriptableObject.CreateInstance<AudioCue>);
			var serialized = new SerializedObject(cue);
			SerializedProperty clips = serialized.FindProperty("_clips");
			clips.arraySize = clipPaths.Length;
			for (int index = 0; index < clipPaths.Length; index++)
			{
				var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPaths[index])
					?? throw new InvalidOperationException($"Audio clip not found: {clipPaths[index]}");
				SerializedProperty entry = clips.GetArrayElementAtIndex(index);
				entry.FindPropertyRelative("_clip").objectReferenceValue = clip;
				entry.FindPropertyRelative("_weight").floatValue = 1f;
			}
			serialized.FindProperty("_loop").boolValue = loop;
			serialized.FindProperty("_priority").intValue = priority;
			serialized.FindProperty("_volumeRange").vector2Value = new Vector2(volume, volume);
			serialized.FindProperty("_pitchRange").vector2Value = Vector2.one;
			if (spatialBlend.HasValue)
			{
				serialized.FindProperty("_spatialBlend").floatValue = spatialBlend.Value;
			}
			if (minDistance.HasValue)
			{
				serialized.FindProperty("_minDistance").floatValue = minDistance.Value;
			}
			if (maxDistance.HasValue)
			{
				serialized.FindProperty("_maxDistance").floatValue = maxDistance.Value;
			}
			serialized.FindProperty("_fadeInSeconds").floatValue = fadeIn;
			serialized.FindProperty("_fadeOutSeconds").floatValue = fadeOut;
			serialized.FindProperty("_maxInstances").intValue = maxInstances;
			serialized.ApplyModifiedPropertiesWithoutUndo();
			EditorUtility.SetDirty(cue);
			return cue;
		}

		private static void SetArray(Object target, string field, Object[] values)
		{
			var serialized = new SerializedObject(target);
			SerializedProperty array = serialized.FindProperty(field);
			array.arraySize = values.Length;
			for (int index = 0; index < values.Length; index++)
			{
				array.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
			}
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		private static T FindOrCreate<T>(string name) where T : Component
		{
			Scene scene = SceneManager.GetActiveScene();
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				var existing = root.GetComponentInChildren<T>(true);
				if (existing != null)
				{
					return existing;
				}
			}
			return new GameObject(name).AddComponent<T>();
		}

		/// <summary>Opens the scene additively when needed, edits it as the active scene and saves it.</summary>
		private static void PlaceInScene(string path, Action<Scene> edit)
		{
			Scene scene = SceneManager.GetSceneByPath(path);
			bool wasLoaded = scene.isLoaded;
			if (!wasLoaded)
			{
				scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
			}
			Scene previous = SceneManager.GetActiveScene();
			SceneManager.SetActiveScene(scene);
			edit(scene);
			EditorSceneManager.MarkSceneDirty(scene);
			EditorSceneManager.SaveScene(scene);
			if (previous.IsValid() && previous != scene)
			{
				SceneManager.SetActiveScene(previous);
			}
			if (!wasLoaded)
			{
				EditorSceneManager.CloseScene(scene, true);
			}
		}
	}
}
