using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	public static class ReducedMotionPreference
	{
		public const string PreferenceKey = "last-ember.ui.reduced-motion";
		public const string ClassName = "ui-reduced-motion";

		public static bool IsEnabled => PlayerPrefs.GetInt(PreferenceKey, 0) != 0;

		public static void SetEnabled(bool enabled)
		{
			PlayerPrefs.SetInt(PreferenceKey, enabled ? 1 : 0);
			PlayerPrefs.Save();
		}

		public static void Apply(VisualElement root)
		{
			if (root == null)
			{
				throw new ArgumentNullException(nameof(root));
			}
			root.EnableInClassList(ClassName, IsEnabled);
		}
	}
}