using System.Collections;
using LastEmber.Core;
using LastEmber.Gameplay;
using LastEmber.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class PlayerFormPresenterPlayModeTests
	{
		private GameObject _playerRoot;
		private EmberTuning _tuning;
		private ItemCatalog _itemCatalog;

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			if (_playerRoot != null)
			{
				Object.Destroy(_playerRoot);
			}
			if (_tuning != null)
			{
				Object.Destroy(_tuning.World);
				Object.Destroy(_tuning.Player);
				Object.Destroy(_tuning.Heat);
				Object.Destroy(_tuning.Weather);
				Object.Destroy(_tuning.Sources);
				Object.Destroy(_tuning.Enemy);
				Object.Destroy(_tuning.Forms);
				Object.Destroy(_tuning.Sanctuary);
				if (_itemCatalog != null)
				{
					foreach (ItemDefinition item in _itemCatalog.Items)
					{
						Object.Destroy(item);
					}
					Object.Destroy(_itemCatalog);
				}
				Object.Destroy(_tuning.Inventory);
				Object.Destroy(_tuning);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator StartSnapsToRestoredFormWithoutPlayingTransition()
		{
			GameSession session = CreateSession();
			session.Form.Restore(PlayerForm.Spirit);

			PlayerFormPresenter presenter = CreatePresenter(session);
			yield return null;

			Assert.That(presenter.Shown, Is.EqualTo(PlayerForm.Spirit));
			Assert.That(presenter.IsPlaying, Is.False);
		}

		[UnityTest]
		public IEnumerator AnimatedChangeUpdatesPresenterAndRestoreSnapsImmediately()
		{
			GameSession session = CreateSession();
			PlayerFormPresenter presenter = CreatePresenter(session);
			yield return null;

			Assert.That(presenter.Shown, Is.EqualTo(PlayerForm.Human));
			Assert.That(presenter.IsPlaying, Is.False);

			Assert.That(session.Form.Transform(PlayerForm.Spirit), Is.True);
			Assert.That(presenter.Shown, Is.EqualTo(PlayerForm.Spirit));
			Assert.That(presenter.IsPlaying, Is.True);

			session.Form.Restore(PlayerForm.Human);
			Assert.That(presenter.Shown, Is.EqualTo(PlayerForm.Human));
			Assert.That(presenter.IsPlaying, Is.False);
		}

		private GameSession CreateSession()
		{
			_tuning = ScriptableObject.CreateInstance<EmberTuning>();
			_tuning.World = ScriptableObject.CreateInstance<WorldTuning>();
			_tuning.Player = ScriptableObject.CreateInstance<PlayerTuning>();
			_tuning.Heat = ScriptableObject.CreateInstance<HeatTuning>();
			_tuning.Weather = ScriptableObject.CreateInstance<WeatherTuning>();
			_tuning.Sources = ScriptableObject.CreateInstance<SourceTuning>();
			_tuning.Enemy = ScriptableObject.CreateInstance<EnemyTuning>();
			_tuning.Forms = ScriptableObject.CreateInstance<FormTuning>();
			_tuning.Forms.Value = new FormTuningSettings { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human };
			_tuning.Sanctuary = ScriptableObject.CreateInstance<SanctuaryTuning>();
			_tuning.Inventory = ScriptableObject.CreateInstance<InventoryTuning>();
			_itemCatalog = ScriptableObject.CreateInstance<ItemCatalog>();
			ItemDefinition wood = ScriptableObject.CreateInstance<ItemDefinition>();
			wood.Id = ItemIds.Wood;
			wood.NameKey = "item.wood";
			_itemCatalog.Items = new[] { wood };
			_tuning.Inventory.ItemCatalog = _itemCatalog;
			return new GameSession(_tuning);
		}

		private PlayerFormPresenter CreatePresenter(GameSession session)
		{
			_playerRoot = new GameObject(nameof(PlayerFormPresenter));
			PlayerFormPresenter presenter = _playerRoot.AddComponent<PlayerFormPresenter>();
			presenter.Construct(session, null, null);
			return presenter;
		}
	}
}