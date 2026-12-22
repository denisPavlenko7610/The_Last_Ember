using System.Collections.Generic;
using LastEmber.Core;
using LastEmber.Gameplay;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	/// <summary>
	/// Binds the contextual field note on the HUD and the authored help screen (TutorialHelp.uxml) to
	/// <see cref="TutorialHelp"/>. The help screen only reads the one-time flags; it never marks or clears them.
	/// </summary>
	public sealed class TutorialHelpPresenter
	{
		private readonly GameSession _session;
		private readonly PlayerController _player;
		private readonly EmberText _text;
		private readonly TutorialHintTracker _tracker;
		private readonly Label _hudHint;
		private readonly VisualElement _screen;
		private readonly Label _empty;
		private readonly Dictionary<TutorialHint, Label> _entries = new();
		private readonly List<TutorialHint> _seen = new();
		private TutorialHint _shownHint;
		private bool _shownVisible;

		public TutorialHelpPresenter(GameSession session, PlayerController player, EmberText text, Label hudHint,
			VisualElement screen)
		{
			_session = session;
			_player = player;
			_text = text;
			_hudHint = hudHint;
			_screen = screen;
			_tracker = new TutorialHintTracker(hint => ReadingTime.Seconds(Line(hint)));
			_empty = screen.Q<Label>("help-empty");
			foreach (TutorialHint hint in TutorialHelp.Topics)
			{
				_entries.Add(hint, screen.Q<Label>(ElementName(hint)));
			}
			_text.Apply(screen, ("help-title", "help.title"), ("help-empty", "help.empty"), ("help-close", "help.close"));
			SetVisible(_hudHint, false);
		}

		public VisualElement Screen => _screen;
		public Button CloseButton => _screen.Q<Button>("help-close");
		public TutorialHint Active => _tracker.Active;

		public static string ElementName(TutorialHint hint) =>
			hint == TutorialHint.None ? string.Empty : TutorialHelp.LocalizationKey(hint).Replace('.', '-');

		/// <summary>Per frame: the note shows and its reading clock runs only while gameplay is on screen.</summary>
		public void Update(bool gameplayVisible, float deltaTime)
		{
			var context = new TutorialContext(_session.Quests.StageOf(QuestIds.LostCrossing), _session.Form.Current,
				!string.IsNullOrEmpty(_player.FocusPrompt), _session.Sanctuary.PlayerInside,
				_session.Sanctuary.EverLit, _session.Clock.IsDusk, _session.Clock.IsNight);
			TutorialHint hint = _tracker.Update(_session.Progress, context, gameplayVisible, deltaTime);
			bool visible = gameplayVisible && hint != TutorialHint.None;
			if (visible != _shownVisible)
			{
				_shownVisible = visible;
				SetVisible(_hudHint, visible);
			}
			if (visible && hint != _shownHint)
			{
				_shownHint = hint;
				_hudHint.text = Line(hint);
			}
		}

		/// <summary>Re-read every text in the current locale and bindings, e.g. after a pause or a load.</summary>
		public void Invalidate()
		{
			_shownHint = TutorialHint.None;
			_text.Apply(_screen, ("help-title", "help.title"), ("help-empty", "help.empty"), ("help-close", "help.close"));
		}

		/// <summary>The world's flags were replaced by a load: drop the note that was on screen.</summary>
		public void ResetAfterLoad()
		{
			_tracker.Reset();
			Invalidate();
		}

		/// <summary>Fill the help screen with the notes already read. Reading them again changes nothing.</summary>
		public void RefreshScreen()
		{
			TutorialHelp.CollectSeen(_session.Progress, _seen);
			foreach (KeyValuePair<TutorialHint, Label> entry in _entries)
			{
				bool seen = _seen.Contains(entry.Key);
				SetVisible(entry.Value, seen);
				if (seen)
				{
					entry.Value.text = Line(entry.Key);
				}
			}
			SetVisible(_empty, _seen.Count == 0);
		}

		private string Line(TutorialHint hint) =>
			_player.Input.ResolveBindingTokens(_text.Get(TutorialHelp.LocalizationKey(hint)));

		private static void SetVisible(VisualElement element, bool visible) =>
			element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
	}
}
