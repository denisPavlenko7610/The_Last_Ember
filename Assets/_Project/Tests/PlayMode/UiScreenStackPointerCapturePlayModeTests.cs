using System.Collections;
using System.Reflection;
using LastEmber.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LastEmber.Tests.PlayMode
{
	public sealed class UiScreenStackPointerCapturePlayModeTests
	{
		private GameObject _documentObject;
		private PanelSettings _panelSettings;

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			if (_documentObject != null)
			{
				Object.Destroy(_documentObject);
			}
			if (_panelSettings != null)
			{
				Object.Destroy(_panelSettings);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator ClosingModalReleasesItsCapturedPointer()
		{
			_panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
			FieldInfo noThemeWarning = typeof(PanelSettings).GetField("m_DisableNoThemeWarning",
				BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.IsNotNull(noThemeWarning);
			noThemeWarning.SetValue(_panelSettings, true);
			_documentObject = new GameObject("UiScreenStackTestDocument");
			UIDocument document = _documentObject.AddComponent<UIDocument>();
			document.panelSettings = _panelSettings;
			yield return null;

			VisualElement screen = new();
			var screenButton = new Button();
			screen.Add(screenButton);
			VisualElement modal = new();
			var modalButton = new Button();
			modal.Add(modalButton);
			document.rootVisualElement.Add(screen);
			document.rootVisualElement.Add(modal);

			var navigation = new UiScreenStack(_ => { });
			navigation.SetRoot(screen);
			navigation.PushModal(modal, screenButton, modalButton);
			int backRequests = 0;
			navigation.BackHandler = () =>
			{
				backRequests++;
				return navigation.CloseTop();
			};
			modalButton.CapturePointer(PointerId.mousePointerId);

			Assert.IsTrue(modalButton.HasPointerCapture(PointerId.mousePointerId));
			Assert.IsTrue(navigation.CancelPointerCapture());
			Assert.IsFalse(modalButton.HasPointerCapture(PointerId.mousePointerId));
			Assert.AreSame(modal, navigation.CurrentModal);
			Assert.AreEqual(0, backRequests);

			Assert.IsTrue(navigation.BackHandler());
			Assert.IsNull(navigation.CurrentModal);
			Assert.AreEqual(1, backRequests);
			yield return null;
		}
	}
}