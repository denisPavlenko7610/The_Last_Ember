using System;
using System.Collections.Generic;
using LastEmber.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastEmber.Gameplay
{
	internal sealed class PlayerDeathController
	{
		private readonly GameSession _session;
		private readonly Transform _transform;
		private readonly Rigidbody _body;
		private readonly RD.TopDownCharacter.TopDownCharacter _character;
		private readonly PlayerMovementController _movement;
		private readonly PlayerInteractionController _interaction;
		private readonly EmberInput _input;
		private readonly Func<LootBag> _lootBagPrefab;
		private readonly Func<IPrefabInstantiator> _prefabInstantiator;
		private readonly Action _cancelBuild;
		private readonly Action _closeInventory;

		public bool CanSpawnLoot => _lootBagPrefab() != null;

		public PlayerDeathController(GameSession session, Transform transform, Rigidbody body,
			RD.TopDownCharacter.TopDownCharacter character, PlayerMovementController movement,
			PlayerInteractionController interaction, EmberInput input, Func<LootBag> lootBagPrefab,
			Func<IPrefabInstantiator> prefabInstantiator, Action cancelBuild, Action closeInventory)
		{
			_session = session;
			_transform = transform;
			_body = body;
			_character = character;
			_movement = movement;
			_interaction = interaction;
			_input = input;
			_lootBagPrefab = lootBagPrefab;
			_prefabInstantiator = prefabInstantiator;
			_cancelBuild = cancelBuild;
			_closeInventory = closeInventory;
		}

		public void Die()
		{
			_cancelBuild?.Invoke();
			_interaction.Reset();
			_closeInventory?.Invoke();
			_input?.ClearPresses();
			List<ItemStack> dropped = CreateDeathDrop();
			Vector3 checkpoint = _session.Progress.Checkpoint;
			_body.position = checkpoint;
			_transform.position = checkpoint;
			_movement.ResetMovement();
			_movement.CancelDodge();
			_character.ResetMotion();
			_session.Vitals.Restore();
			// Respawn decides the form from clock and place, without replaying the transformation (GDD §3.5).
			_session.Forms?.RequestResolve();
			_session.ReportReturnedFromDeath(dropped);
		}

		public LootBag SpawnLoot(Vector3 position, IEnumerable<ItemStack> stacks)
		{
			LootBag bag = _prefabInstantiator().Instantiate(_lootBagPrefab(), position, Quaternion.identity);
			try
			{
				bag.SetContents(stacks);
				return bag;
			}
			catch (Exception)
			{
				if (bag != null)
				{
					bag.gameObject.SetActive(false);
					Object.Destroy(bag.gameObject);
				}
				throw;
			}
		}

		private List<ItemStack> CreateDeathDrop()
		{
			if (!CanSpawnLoot)
			{
				return new List<ItemStack>();
			}

			List<ItemStack> dropped = _session.Inventory.PreviewFraction(_session.Tuning.DeathDropFraction, ItemIds.IsOrdinary);
			if (dropped.Count == 0)
			{
				return dropped;
			}

			LootBag bag;
			try
			{
				bag = SpawnLoot(new Vector3(_transform.position.x, 0f, _transform.position.z), dropped);
			}
			catch (Exception)
			{
				return new List<ItemStack>();
			}
			if (bag == null)
			{
				return new List<ItemStack>();
			}

			if (!_session.Inventory.TrySpend(dropped))
			{
				bag.gameObject.SetActive(false);
				Object.Destroy(bag.gameObject);
				return new List<ItemStack>();
			}
			return dropped;
		}
	}
}