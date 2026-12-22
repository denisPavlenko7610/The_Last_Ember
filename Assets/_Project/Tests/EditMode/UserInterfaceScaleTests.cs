using LastEmber.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace LastEmber.Tests.EditMode
{
	public sealed class UserInterfaceScaleTests
	{
		private PanelSettings _panelSettings;
		private UserInterfaceScale _uiScale;

		[SetUp]
		public void SetUp()
		{
			_panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
			_uiScale = new UserInterfaceScale();
		}

		[TearDown]
		public void TearDown() => Object.DestroyImmediate(_panelSettings);

		[TestCase(0.5f, 0.8f)]
		[TestCase(0.8f, 0.8f)]
		[TestCase(1f, 1f)]
		[TestCase(1.5f, 1.5f)]
		[TestCase(2f, 1.5f)]
		public void SetScaleAppliesOneClampedFactorToPanel(float requested, float expected)
		{
			_uiScale.Attach(_panelSettings);
			_uiScale.SetScale(requested);

			Assert.AreEqual(expected, _uiScale.Scale, 0.0001f);
			Assert.AreEqual(expected, _panelSettings.scale, 0.0001f);
		}

		[Test]
		public void ScaleSelectedBeforePanelIsAttachedIsAppliedOnAttach()
		{
			_uiScale.SetScale(1.25f);

			_uiScale.Attach(_panelSettings);

			Assert.AreEqual(1.25f, _panelSettings.scale, 0.0001f);
		}

		[Test]
		public void NonFiniteScaleIsRejectedWithoutChangingCurrentScale()
		{
			_uiScale.Attach(_panelSettings);

			Assert.Throws<System.ArgumentOutOfRangeException>(() => _uiScale.SetScale(float.NaN));
			Assert.AreEqual(UserInterfaceScale.DefaultScale, _panelSettings.scale, 0.0001f);
		}
	}
}