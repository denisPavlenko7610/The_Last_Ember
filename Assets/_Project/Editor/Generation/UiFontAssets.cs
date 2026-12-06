using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace LastEmber.Editor.Generation
{
	/// <summary>
	/// Authors the dynamic UI Toolkit font assets for the game's two typefaces (UX_AND_AUDIO, VISUAL_DIRECTION):
	/// Alegreya Sans for body text and HUD, Cormorant SC for titles. Dynamic atlases cover EN, RU and UK on demand.
	/// Idempotent: existing assets keep their GUIDs so USS references stay valid.
	/// </summary>
	public static class UiFontAssets
	{
		private const string Source = "Assets/ThirdPartyAssets/Fonts/";
		private const string Target = "Assets/_Project/UI/Fonts/";

		[MenuItem("Last Ember/Build UI Font Assets")]
		public static void Build()
		{
			BuilderUtility.EnsureFolder(Target.TrimEnd('/'));
			FontAsset body = Create("AlegreyaSans/AlegreyaSans-Regular.ttf", "UI_Body");
			FontAsset bodyMedium = Create("AlegreyaSans/AlegreyaSans-Medium.ttf", "UI_BodyMedium");
			FontAsset bodyBold = Create("AlegreyaSans/AlegreyaSans-Bold.ttf", "UI_BodyBold");
			FontAsset title = Create("CormorantSC/CormorantSC-SemiBold.ttf", "UI_Title");
			FontAsset titleBold = Create("CormorantSC/CormorantSC-Bold.ttf", "UI_TitleBold");

			// Bold style switches to the heavier file instead of synthesizing it.
			body.fontWeightTable[7] = new FontWeightPair { regularTypeface = bodyBold };
			title.fontWeightTable[7] = new FontWeightPair { regularTypeface = titleBold };
			// Titles fall back to the body face for glyphs the display face lacks.
			title.fallbackFontAssetTable = new List<FontAsset> { body };
			titleBold.fallbackFontAssetTable = new List<FontAsset> { bodyBold };
			foreach (FontAsset asset in new[] { body, bodyMedium, bodyBold, title, titleBold })
			{
				EditorUtility.SetDirty(asset);
			}
			AssetDatabase.SaveAssets();
			Debug.Log("[LastEmber] Built UI font assets in " + Target);
		}

		private static FontAsset Create(string sourceFile, string name)
		{
			string path = Target + name + ".asset";
			var existing = AssetDatabase.LoadAssetAtPath<FontAsset>(path);
			if (existing != null)
			{
				return existing;
			}
			var font = AssetDatabase.LoadAssetAtPath<Font>(Source + sourceFile);
			FontAsset asset = FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
				AtlasPopulationMode.Dynamic, true);
			asset.name = name;
			AssetDatabase.CreateAsset(asset, path);
			// The atlas texture and material are sub-assets so the font asset is self-contained.
			foreach (Texture2D atlas in asset.atlasTextures)
			{
				atlas.name = name + " Atlas";
				AssetDatabase.AddObjectToAsset(atlas, asset);
			}
			asset.material.name = name + " Material";
			AssetDatabase.AddObjectToAsset(asset.material, asset);
			return asset;
		}
	}
}
