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

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			if (_playerRoot != null)
			{
				Object.Destroy(_playerRoot);
			}
			if (_tuning != null)
			{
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
			_tuning.Forms = new FormTuning { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human };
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