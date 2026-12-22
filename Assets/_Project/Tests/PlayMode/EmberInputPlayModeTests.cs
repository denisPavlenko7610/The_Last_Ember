using System;
using System.Collections;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class EmberInputPlayModeTests : InputTestFixture
	{
		private const string TestBindingsKey = "last-ember.tests.input-bindings.playmode";

		[Test]
		public void MovementStaysContinuousWhileButtonPressesAreBuffered()
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			InputActionAsset sourceAsset = EmberInput.CreateDefaultActionAsset();
			try
			{
				Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
				using var input = new EmberInput(sourceAsset, bindingsKey: TestBindingsKey);

				Press(keyboard.wKey);
				Press(keyboard.eKey);

				Assert.AreEqual(Vector2.up, input.Move.ReadValue<Vector2>());
				Assert.IsFalse(input.Consume(input.Move));
				Assert.IsTrue(input.Consume(input.Interact));
				Assert.IsFalse(input.Consume(input.Interact));
			}
			finally
			{
				UnityEngine.Object.Destroy(sourceAsset);
				PlayerPrefs.DeleteKey(TestBindingsKey);
			}
		}

		[Test]
		public void DodgeAndPulseAreBufferedOnSeparateButtons()
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			InputActionAsset sourceAsset = EmberInput.CreateDefaultActionAsset();
			try
			{
				Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
				using var input = new EmberInput(sourceAsset, bindingsKey: TestBindingsKey);

				Press(keyboard.leftShiftKey);
				Press(keyboard.spaceKey);

				Assert.IsTrue(input.Consume(input.Dodge));
				Assert.IsTrue(input.Consume(input.Pulse));
				Assert.IsFalse(input.Consume(input.Dodge));
				Assert.IsFalse(input.Consume(input.Pulse));
			}
			finally
			{
				UnityEngine.Object.Destroy(sourceAsset);
				PlayerPrefs.DeleteKey(TestBindingsKey);
			}
		}

		[TestCase(true)]
		[TestCase(false)]
		public void BlockingContextClearsPressesAndRestoresUnderlyingMaps(bool gameplayEnabled)
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			InputActionAsset sourceAsset = EmberInput.CreateDefaultActionAsset();
			try
			{
				Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
				using var input = new EmberInput(sourceAsset, bindingsKey: TestBindingsKey);
				input.SetGameplayEnabled(gameplayEnabled);

				Press(keyboard.escapeKey);
				Assert.IsTrue(input.Consume(input.Pause));
				Release(keyboard.escapeKey);
				Press(keyboard.escapeKey);

				using (input.PushBlockingContext())
				{
					Assert.IsFalse(input.GameplayMap.enabled);
					Assert.IsFalse(input.UIMap.enabled);
					Assert.IsFalse(input.Consume(input.Pause));
					Release(keyboard.escapeKey);
				}

				Assert.AreEqual(gameplayEnabled, input.GameplayMap.enabled);
				Assert.IsTrue(input.UIMap.enabled);
				Assert.IsFalse(input.Consume(input.Pause));
				Press(keyboard.escapeKey);
				Assert.IsTrue(input.Consume(input.Pause));
			}
			finally
			{
				UnityEngine.Object.Destroy(sourceAsset);
				PlayerPrefs.DeleteKey(TestBindingsKey);
			}
		}

		[UnityTest]
		public IEnumerator InteractiveRebindPersistsToTheNextInputInstance()
		{
			PlayerPrefs.DeleteKey(TestBindingsKey);
			InputActionAsset sourceAsset = EmberInput.CreateDefaultActionAsset();
			try
			{
				Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
				using var input = new EmberInput(sourceAsset, enableMaps: false, bindingsKey: TestBindingsKey);
				bool completed = false;
				bool applied = false;
				Exception failure = null;
				var awaiter = input.RebindAsync("Interact", 0).GetAwaiter();
				awaiter.OnCompleted(() =>
				{
					try
					{
						applied = awaiter.GetResult();
					}
					catch (Exception exception)
					{
						failure = exception;
					}
					completed = true;
				});

				yield return new WaitUntil(() => input.IsRebinding);
				Press(keyboard.qKey);
				yield return new WaitUntil(() => completed);

				Assert.IsNull(failure);
				Assert.IsTrue(applied);
				Assert.IsFalse(input.GameplayMap.enabled);
				Assert.AreEqual("<Keyboard>/q", input.Interact.bindings[0].effectivePath);
				using var restored = new EmberInput(sourceAsset, enableMaps: false, bindingsKey: TestBindingsKey);
				Assert.AreEqual("<Keyboard>/q", restored.Interact.bindings[0].effectivePath);
				Assert.IsTrue(restored.TryResetBindings());
			}
			finally
			{
				UnityEngine.Object.Destroy(sourceAsset);
				PlayerPrefs.DeleteKey(TestBindingsKey);
			}
		}
	}
}