using LastEmber.Core;
using UnityEngine;
using RD.DependencyInjection;

namespace LastEmber.Gameplay
{
	/// <summary>Drives the session with scaled game time; pausing (timeScale 0) freezes clock, heat and fuel.</summary>
	public sealed class SessionTicker : ITickable
	{
		private readonly GameSession _session;

		public SessionTicker(GameSession session) => _session = session;

		public void Tick() => _session.Advance(Mathf.Min(Time.deltaTime, 0.25f));
	}

	public sealed class PauseService : System.IDisposable
	{
		private bool _saveOperationInProgress;

		public event System.Action<bool> PausedChanged;
		public event System.Action<bool> SaveOperationChanged;

		public bool SaveOperationInProgress
		{
			get => _saveOperationInProgress;
			set
			{
				if (_saveOperationInProgress == value)
				{
					return;
				}

				_saveOperationInProgress = value;
				SaveOperationChanged?.Invoke(value);
			}
		}

		public bool IsPaused { get; private set; }
		public System.Func<bool> BackHandler { get; set; }

		public void SetPaused(bool paused)
		{
			if (SaveOperationInProgress)
			{
				return;
			}
			bool changed = IsPaused != paused;
			IsPaused = paused;
			Time.timeScale = paused ? 0f : 1f;
			if (changed)
			{
				PausedChanged?.Invoke(paused);
			}
		}

		public void Toggle() => SetPaused(!IsPaused);

		public void ToggleFromInput()
		{
			if (SaveOperationInProgress)
			{
				return;
			}

			if (IsPaused && BackHandler?.Invoke() == true)
			{
				return;
			}

			Toggle();
		}

		public void Dispose() => Time.timeScale = 1f;
	}

	public interface IInteractable
	{
		/// <summary>False when the object offers nothing right now.</summary>
		bool TryGetPrompt(out string prompt);

		ActionAvailability Availability { get; }

		float InteractSeconds { get; }

		/// <summary>What the hero does here; the form's capabilities are checked before <see cref="Interact"/>.</summary>
		PlayerAction Action { get; }

		CommandResult Interact();
	}

	public interface IInteractionFocusVisual
	{
		void SetInteractionFocused(bool focused);
	}

	/// <summary>A second, instant choice on the same object, bound to Alternate (e.g. the hearth's form choice).</summary>
	public interface IAlternateInteractable
	{
		bool TryGetAlternatePrompt(out string prompt);

		ActionAvailability AlternateAvailability { get; }

		PlayerAction AlternateAction { get; }

		CommandResult InteractAlternate();
	}

	internal static class WorldXZ
	{
		public static Vector2 Of(Vector3 position) => new(position.x, position.z);
	}
}
