using LastEmber.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests
{
	public sealed class ReducedMotionPreferenceTests
	{
		private bool _hadPreference;
		private int _previousPreference;

		[SetUp]
		public void SetUp()
		{
			_hadPreference = PlayerPrefs.HasKey(ReducedMotionPreference.PreferenceKey);
			_previousPreference = PlayerPrefs.GetInt(ReducedMotionPreference.PreferenceKey);
		}

		[TearDown]
		public void TearDown()
		{
			if (_hadPreference)
			{
				PlayerPrefs.SetInt(ReducedMotionPreference.PreferenceKey, _previousPreference);
			}
			else
			{
				PlayerPrefs.DeleteKey(ReducedMotionPreference.PreferenceKey);
			}
			PlayerPrefs.Save();
		}

		[TestCase(true)]
		[TestCase(false)]
		public void PreferencePersistsAndAppliesOnlyToUiRoot(bool enabled)
		{
			var root = new VisualElement();
			root.AddToClassList("ui-root");
			float timeScale = Time.timeScale;

			ReducedMotionPreference.SetEnabled(enabled);
			ReducedMotionPreference.Apply(root);

			Assert.AreEqual(enabled, ReducedMotionPreference.IsEnabled);
			Assert.AreEqual(enabled, root.ClassListContains(ReducedMotionPreference.ClassName));
			Assert.AreEqual(timeScale, Time.timeScale);
		}
	}
}