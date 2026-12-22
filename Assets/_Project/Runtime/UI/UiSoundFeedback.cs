using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace LastEmber.UI
{
	public sealed class UiSoundFeedback : IDisposable
	{
		private readonly List<Button> _buttons = new();
		private readonly Action _playSound;

		public UiSoundFeedback(VisualElement root, Action playSound)
		{
			if (root == null)
			{
				throw new ArgumentNullException(nameof(root));
			}
			_playSound = playSound ?? throw new ArgumentNullException(nameof(playSound));
			root.Query<Button>().ForEach(RegisterButton);
		}

		public void Dispose()
		{
			foreach (Button button in _buttons)
			{
				button.clicked -= _playSound;
			}
			_buttons.Clear();
		}

		private void RegisterButton(Button button)
		{
			button.clicked += _playSound;
			_buttons.Add(button);
		}
	}
}