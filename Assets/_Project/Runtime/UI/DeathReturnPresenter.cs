using System;
using System.Collections.Generic;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>Shows one blocking return screen after the game session completes its death recovery.</summary>
	public sealed class DeathReturnPresenter : IDisposable
	{
		private readonly GameSession _session;
		private readonly PauseService _pause;
		private readonly EmberText _text;
		private readonly UiScreenStack _navigation;
		private readonly VisualElement _pausePanel;
		private readonly VisualElement _pauseActions;
		private readonly Button _resume;
		private readonly VisualElement _screen;
		private readonly Label _loss;
		private readonly Button _continue;

		public DeathReturnPresenter(GameSession session, PauseService pause, EmberText text, UiScreenStack navigation,
			VisualElement pausePanel, VisualElement pauseActions, Button resume, VisualElement screen)
		{
			_session = session;
			_pause = pause;
			_text = text;
			_navigation = navigation;
			_pausePanel = pausePanel;
			_pauseActions = pauseActions;
			_resume = resume;
			_screen = screen;
			_loss = screen.Q<Label>("death-loss");
			_continue = screen.Q<Button>("death-continue");
			_text.Apply(screen, ("death-title", "death.title"), ("death-message", "event.death"),
				("death-continue", "death.continue"));
			_session.ReturnedFromDeath += OnReturnedFromDeath;
			_continue.clicked += Continue;
		}

		public void Continue()
		{
			if (!ReferenceEquals(_navigation.CurrentModal, _screen))
			{
				return;
			}

			_navigation.CloseTop();
			_pause.SetPaused(false);
		}

		public void Dispose()
		{
			_session.ReturnedFromDeath -= OnReturnedFromDeath;
			_continue.clicked -= Continue;
		}

		private void OnReturnedFromDeath(IReadOnlyList<ItemStack> dropped)
		{
			if (ReferenceEquals(_navigation.CurrentModal, _screen))
			{
				return;
			}

			_loss.text = dropped != null && dropped.Count > 0
				? _text.Get("death.loss.items", _text.Stacks(dropped))
				: _text.Get("death.loss.none");
			_pause.SetPaused(true);
			if (!_pause.IsPaused)
			{
				return;
			}

			_pausePanel.style.display = DisplayStyle.Flex;
			_navigation.SetRoot(_pauseActions, _resume);
			_navigation.PushModal(_screen, _resume, _continue);
		}
	}
}