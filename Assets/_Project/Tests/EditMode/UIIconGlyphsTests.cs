using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class UIIconGlyphsTests
	{
		private const string IconPath = "Assets/_Project/UI/Icons/";
		private const string ReviewPath = "Assets/_Project/Editor/UI/GlyphReview.uxml";
		private const string GlyphStylesPath = "Assets/_Project/UI/Shared/Glyphs.uss";

		private static readonly string[] GlyphNames =
		{
			"action-interact", "action-attack", "action-dodge", "action-pulse", "form-human", "form-spirit",
			"weather-clear", "weather-rain", "weather-fog", "weather-snow", "weather-blizzard"
		};

		private static readonly string[] PreviewNames =
		{
			"interact", "attack", "dodge", "pulse", "human", "spirit", "clear", "rain", "fog", "snow", "blizzard"
		};

		[Test]
		public void GameplayGlyphsImportAsVectorImages()
		{
			foreach (string glyphName in GlyphNames)
			{
				string assetPath = IconPath + glyphName + ".svg";
				Assert.That(AssetDatabase.LoadAssetAtPath<VectorImage>(assetPath), Is.Not.Null, assetPath);
			}
		}

		[Test]
		public void ReviewUxmlReferencesEveryGlyphAndUsesTheBibleSizes()
		{
			VisualTreeAsset review = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ReviewPath);
			Assert.That(review, Is.Not.Null, ReviewPath);

			TemplateContainer root = review.CloneTree();
			foreach (string previewName in PreviewNames)
			{
				Assert.That(root.Q<VisualElement>("glyph-" + previewName), Is.Not.Null, previewName);
				Assert.That(root.Q<VisualElement>("icon-" + previewName), Is.Not.Null, previewName);
			}

			VisualElement action = root.Q<VisualElement>("icon-interact");
			VisualElement form = root.Q<VisualElement>("icon-human");
			VisualElement weather = root.Q<VisualElement>("icon-clear");
			Assert.That(action.ClassListContains("ui-glyph--action"), Is.True);
			Assert.That(form.ClassListContains("ui-glyph--form"), Is.True);
			Assert.That(weather.ClassListContains("ui-glyph--weather"), Is.True);
			string glyphStyles = File.ReadAllText(Path.Combine(Application.dataPath, "_Project", "UI", "Shared", "Glyphs.uss"))
				.Replace("\r\n", "\n");
			Assert.That(glyphStyles, Does.Contain(".ui-glyph--action {\n    width: 40px;\n    height: 40px;"));
			Assert.That(glyphStyles, Does.Contain(".ui-glyph--form {\n    width: 32px;\n    height: 32px;"));
			Assert.That(glyphStyles, Does.Contain(".ui-glyph--weather {\n    width: 24px;\n    height: 24px;"));

			string[] dependencies = AssetDatabase.GetDependencies(ReviewPath);
			CollectionAssert.Contains(dependencies, GlyphStylesPath);
			foreach (string glyphName in GlyphNames)
			{
				CollectionAssert.Contains(dependencies, IconPath + glyphName + ".svg");
			}
		}
	}
}