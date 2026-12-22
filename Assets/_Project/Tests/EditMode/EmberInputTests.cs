using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastEmber.Tests.EditMode
{
	public sealed class EmberInputTests
	{
		private const string TestBindingsKey = "last-ember.tests.input-bindings.editmode";
		private InputActionAsset _sourceAsset;
		private EmberInput _input;

		[SetUp]
		public void SetUp()
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			_sourceAsset = EmberInput.CreateDefaultActionAsset();
			_input = new EmberInput(_sourceAsset, bindingsKey: TestBindingsKey);
		}

		[TearDown]
		public void TearDown()
		{
			_input?.Dispose();
			UnityEngine.Object.DestroyImmediate(_sourceAsset);
			PlayerPrefs.DeleteKey(TestBindingsKey);
		}

		[Test]
		public void GameplayAndUiActionsBelongToSeparateEnabledMaps()
		{
			Assert.AreEqual("Gameplay", _input.GameplayMap.name);
			Assert.AreEqual("UI", _input.UIMap.name);
			Assert.AreEqual(11, _input.GameplayMap.actions.Count);
			Assert.AreEqual(2, _input.UIMap.actions.Count);
			Assert.IsTrue(_input.GameplayMap.enabled);
			Assert.IsTrue(_input.UIMap.enabled);

			AssertGameplayAction(_input.Move);
			AssertGameplayAction(_input.Interact);
			AssertGameplayAction(_input.Alternate);
			AssertGameplayAction(_input.Attack);
			AssertGameplayAction(_input.Cancel);
			AssertGameplayAction(_input.Pulse);
			AssertGameplayAction(_input.Build);
			AssertGameplayAction(_input.Rotate);
			AssertGameplayAction(_input.Slot1);
			AssertGameplayAction(_input.Slot2);
			Assert.AreSame(_input.UIMap, _input.Pause.actionMap);
			Assert.AreSame(_input.UIMap, _input.Inventory.actionMap);
			Assert.IsNull(_input.GameplayMap.FindAction("Pause"));
			Assert.IsNull(_input.GameplayMap.FindAction("Inventory"));
			Assert.IsNull(_input.UIMap.FindAction("Move"));
		}

		[Test]
		public void DisablingOneMapDoesNotDisableTheOther()
		{
			_input.GameplayMap.Disable();

			Assert.IsFalse(_input.Move.enabled);
			Assert.IsTrue(_input.Pause.enabled);

			_input.UIMap.Disable();

			Assert.IsFalse(_input.Inventory.enabled);
		}

		[Test]
		public void ExistingKeyboardAndMouseBindingsArePreserved()
		{
			CollectionAssert.AreEqual(new[]
			{
				"2DVector", "<Keyboard>/w", "<Keyboard>/s", "<Keyboard>/a", "<Keyboard>/d",
				"2DVector", "<Keyboard>/upArrow", "<Keyboard>/downArrow", "<Keyboard>/leftArrow", "<Keyboard>/rightArrow"
			}, BindingPaths(_input.Move));
			AssertBinding(_input.Interact, "<Keyboard>/e");
			AssertBinding(_input.Alternate, "<Keyboard>/f");
			AssertBinding(_input.Attack, "<Mouse>/leftButton");
			AssertBinding(_input.Cancel, "<Mouse>/rightButton");
			AssertBinding(_input.Pulse, "<Keyboard>/space");
			AssertBinding(_input.Build, "<Keyboard>/b");
			AssertBinding(_input.Rotate, "<Keyboard>/r");
			AssertBinding(_input.Slot1, "<Keyboard>/1");
			AssertBinding(_input.Slot2, "<Keyboard>/2");
			AssertBinding(_input.Pause, "<Keyboard>/escape");
			AssertBinding(_input.Inventory, "<Keyboard>/tab");
		}

		[Test]
		public void DodgeUsesItsOwnBindingAndKeepsPulseOnSpace()
		{
			InputAction dodge = _input.GameplayMap.FindAction("Dodge");

			Assert.That(dodge, Is.Not.Null);
			AssertBinding(dodge, "<Keyboard>/leftShift");
			AssertBinding(_input.Pulse, "<Keyboard>/space");
		}

		[Test]
		public void SerializedDefaultActionsContainSeparatePulseAndDodgeBindings()
		{
			InputActionAsset asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
				"Assets/_Project/Settings/Input/DefaultInputActions.asset");

			Assert.That(asset, Is.Not.Null);
			AssertBinding(asset.FindAction("Gameplay/Dodge"), "<Keyboard>/leftShift");
			AssertBinding(asset.FindAction("Gameplay/Pulse"), "<Keyboard>/space");
		}

		[Test]
		public void BindingOverridesPersistAcrossInstancesAndCanBeReset()
		{
			_input.Interact.ApplyBindingOverride(0, "<Keyboard>/q");
			Assert.IsTrue(_input.TrySaveBindings());

			_input.Dispose();
			_input = new EmberInput(_sourceAsset, enableMaps: false, bindingsKey: TestBindingsKey);

			Assert.AreEqual("<Keyboard>/q", _input.Interact.bindings[0].effectivePath);
			Assert.IsTrue(_input.TryResetBindings());
			Assert.AreEqual("<Keyboard>/e", _input.Interact.bindings[0].effectivePath);
		}

		[Test]
		public void LocalizedPromptsAndHelpUseCurrentBindingOverrides()
		{
			_input.Interact.ApplyBindingOverride(0, "<Keyboard>/q");
			_input.Pulse.ApplyBindingOverride(0, "<Keyboard>/x");
			TextAsset strings = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Localization/EmberStrings.json");
			using var text = new EmberText(strings);

			string prompt = _input.ResolveBindingTokens(text.Get("hud.prompt.interact", text.Get("ui.action.inspect")));
			string controls = _input.ResolveBindingTokens(text.Get("hud.roads.controls"));

			StringAssert.StartsWith($"[{_input.GetBindingDisplayString("Interact", 0)}]", prompt);
			StringAssert.Contains(_input.GetBindingDisplayString("Pulse", 0), controls);
			StringAssert.Contains(_input.GetBindingDisplayString("Pause", 0), controls);
			StringAssert.DoesNotContain("<binding:", prompt + controls);
			StringAssert.DoesNotContain("[E]", prompt + controls);
			StringAssert.DoesNotContain("[Space]", prompt + controls);
		}

		private void AssertGameplayAction(InputAction action) => Assert.AreSame(_input.GameplayMap, action.actionMap);

		private static void AssertBinding(InputAction action, string path) =>
			CollectionAssert.AreEqual(new[] { path }, BindingPaths(action));

		private static string[] BindingPaths(InputAction action)
		{
			var paths = new string[action.bindings.Count];
			for (int i = 0; i < action.bindings.Count; i++)
			{
				paths[i] = action.bindings[i].path;
			}
			return paths;
		}
	}
}