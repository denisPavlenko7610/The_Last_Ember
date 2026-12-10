using LastEmber.Core;
using UnityEngine;
using VContainer.Unity;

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
		public bool SaveOperationInProgress { get; set; }
		public bool IsPaused { get; private set; }

		public void SetPaused(bool paused)
		{
			if (SaveOperationInProgress)
			{
				return;
			}
			IsPaused = paused;
			Time.timeScale = paused ? 0f : 1f;
		}

		public void Toggle() => SetPaused(!IsPaused);

		public void Dispose() => Time.timeScale = 1f;
	}

	public interface IInteractable
	{
		/// <summary>False when the object offers nothing right now.</summary>
		bool TryGetPrompt(out string prompt);

		float InteractSeconds { get; }

		/// <summary>What the hero does here; the form's capabilities are checked before <see cref="Interact"/>.</summary>
		PlayerAction Action { get; }

		void Interact();
	}

	public interface IInteractionFocusVisual
	{
		void SetInteractionFocused(bool focused);
	}

	/// <summary>A second, instant choice on the same object, bound to [F] (e.g. the hearth's form choice).</summary>
	public interface IAlternateInteractable
	{
		bool TryGetAlternatePrompt(out string prompt);

		PlayerAction AlternateAction { get; }

		void InteractAlternate();
	}

	internal static class WorldXZ
	{
		public static Vector2 Of(Vector3 position) => new(position.x, position.z);
	}
}
