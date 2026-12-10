using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	/// <summary>R03: dusk, the authored shelter and the clock/shelter form rule (GDD §3.1, §3.5, §24 P01–P06).</summary>
	public sealed class FormDirectorTests
	{
		private PlayerFormState _form;
		private FormDirector _director;
		private SanctuaryTuning _sanctuaryTuning;

		[TearDown]
		public void TearDown() => Object.DestroyImmediate(_sanctuaryTuning);

		[SetUp]
		public void SetUp()
		{
			_form = new PlayerFormState(new FormTuningSettings { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human });
			_director = new FormDirector(_form, 2f);
			_director.Tick(0.1f, night: false, isProtected: false); // initial resolve
		}

		[Test]
		public void DayIsHumanAndNightOnTheRoadTransformsAtOnce()
		{
			Assert.AreEqual(PlayerForm.Human, _form.Current);
			int changes = 0;
			_form.Changed += (_, animated) => { changes++; Assert.IsTrue(animated); };
			_director.Tick(0.1f, night: true, isProtected: false);
			Assert.AreEqual(PlayerForm.Spirit, _form.Current, "P01: no grace when night is met outside");
			_director.Tick(0.1f, night: true, isProtected: false);
			Assert.AreEqual(1, changes, "P01: one transformation");
		}

		[Test]
		public void NightInsideABurningShelterKeepsTheHuman()
		{
			_director.Tick(0.1f, night: true, isProtected: true);
			_director.Tick(30f, night: true, isProtected: true);
			Assert.AreEqual(PlayerForm.Human, _form.Current, "P02");
			Assert.IsTrue(_form.Allows(PlayerAction.Gather), "P02: tools stay allowed");
		}

		[Test]
		public void ShortExitIsCancelledWithoutFlicker()
		{
			_director.Tick(0.1f, night: true, isProtected: true);
			_director.Tick(1f, night: true, isProtected: false);
			Assert.IsTrue(_director.IsWarning, "Warning starts immediately");
			Assert.AreEqual(1f, _director.ExposureRemaining, 1e-4f);
			_director.Tick(0.1f, night: true, isProtected: true);
			Assert.IsFalse(_director.IsWarning);
			_director.Tick(1.5f, night: true, isProtected: false);
			Assert.AreEqual(PlayerForm.Human, _form.Current, "P03: the countdown restarted, not accumulated");
		}

		[Test]
		public void LongExitOrDyingHearthBecomesTheSpirit()
		{
			_director.Tick(0.1f, night: true, isProtected: true);
			_director.Tick(1.2f, night: true, isProtected: false);
			_director.Tick(0.9f, night: true, isProtected: false);
			Assert.AreEqual(PlayerForm.Spirit, _form.Current, "P04");
			Assert.IsFalse(_director.IsWarning);
		}

		[Test]
		public void SpiritEnteringTheShelterChangesOnlyByChoice()
		{
			_director.Tick(0.1f, night: true, isProtected: false);
			_director.Tick(5f, night: true, isProtected: true);
			Assert.AreEqual(PlayerForm.Spirit, _form.Current, "P05: no automatic change inside");
			Assert.AreEqual(FormRequest.Changed, _director.Request(PlayerForm.Human, night: true, isProtected: true));
			Assert.AreEqual(PlayerForm.Human, _form.Current);
		}

		[Test]
		public void HearthChoicesFollowTheRules()
		{
			Assert.AreEqual(FormRequest.DeniedByDay, _director.Request(PlayerForm.Spirit, night: false, isProtected: true));
			_director.Tick(0.1f, night: true, isProtected: true);
			Assert.AreEqual(FormRequest.Changed, _director.Request(PlayerForm.Spirit, night: true, isProtected: true),
				"A human may leave as the spirit by choice");
			_director.Tick(5f, night: true, isProtected: true);
			Assert.AreEqual(PlayerForm.Spirit, _form.Current, "The chosen spirit stays inside the shelter");
			Assert.AreEqual(FormRequest.DeniedUnprotected, _director.Request(PlayerForm.Human, night: true, isProtected: false));
			Assert.AreEqual(FormRequest.AlreadyInForm, _director.Request(PlayerForm.Spirit, night: true, isProtected: true));
		}

		[Test]
		public void DawnReturnsTheHumanEvenInsideAndMidTransformation()
		{
			_director.Tick(0.1f, night: true, isProtected: false);
			Assert.IsTrue(_form.IsTransforming);
			_director.Tick(0.1f, night: false, isProtected: true);
			Assert.AreEqual(PlayerForm.Human, _form.Current, "P06: the phase wins over everything");
			Assert.AreEqual(FormCheck.Transforming, _form.Check(PlayerAction.OpenCache), "P06: no transaction mid-change");
		}

		[Test]
		public void ResolveSnapsWithoutGraceOrEffect()
		{
			bool? animated = null;
			_form.Changed += (_, a) => animated = a;
			_director.RequestResolve();
			_director.Tick(0.1f, night: true, isProtected: false);
			Assert.AreEqual(PlayerForm.Spirit, _form.Current);
			Assert.AreEqual(false, animated, "Load/respawn never replays the transformation");

			_director.Request(PlayerForm.Human, night: true, isProtected: true);
			_director.RequestResolve();
			_director.Tick(0.1f, night: true, isProtected: true);
			Assert.AreEqual(PlayerForm.Human, _form.Current, "Inside a burning shelter the chosen form is kept");
			_director.RequestResolve();
			_director.Tick(0.1f, night: false, isProtected: false);
			Assert.AreEqual(PlayerForm.Human, _form.Current);
		}

		[Test]
		public void PreparedHearthLightsOnceAndBurnsOut()
		{
			_sanctuaryTuning = ScriptableObject.CreateInstance<SanctuaryTuning>();
			_sanctuaryTuning.PreparedFuelSeconds = 10f;
			_sanctuaryTuning.WoodFuelSeconds = 5f;
			_sanctuaryTuning.MaxFuelSeconds = 12f;
			var sanctuary = new Sanctuary(_sanctuaryTuning);
			sanctuary.PlayerInside = true;
			Assert.IsFalse(sanctuary.IsProtected, "An unlit hearth does not protect");
			Assert.IsTrue(sanctuary.TryLightPrepared());
			Assert.IsFalse(sanctuary.TryLightPrepared(), "Free lighting happens once");
			Assert.IsTrue(sanctuary.IsProtected);
			Assert.IsFalse(sanctuary.TryAddWood(), "Over capacity: no wood spent");
			sanctuary.Tick(6f);
			Assert.IsTrue(sanctuary.TryAddWood());
			sanctuary.Tick(9.1f);
			Assert.IsFalse(sanctuary.IsLit);
			sanctuary.PlayerInside = false;
			Assert.IsFalse(sanctuary.IsProtected);
		}

		[Test]
		public void ClockReportsDuskAndStartsWhereTuned()
		{
			var tuning = EmberTuningTestFactory.Create();
			EmberTuning legacyTuning = null;
			try
			{
				tuning.Weather.DaySeconds = 360f;
				tuning.Weather.NightSeconds = 240f;
				tuning.Weather.DuskSeconds = 45f;
				tuning.Weather.StartSeconds = 300f;
				tuning.Forms.Value = new FormTuningSettings { Rules = FormRuleSet.Roads, StartForm = PlayerForm.Human };
				var session = new GameSession(tuning);
				Assert.AreEqual(300f, session.Clock.Elapsed);
				Assert.IsFalse(session.Clock.IsDusk);
				session.Advance(0.1f);
				Assert.AreEqual(PlayerForm.Human, session.Form.Current);
				session.Advance(15f);
				Assert.IsTrue(session.Clock.IsDusk);
				Assert.AreEqual(44.9f, session.Clock.SecondsToNight, 0.01f);
				for (int i = 0; i < 46; i++)
				{
					session.Advance(1f);
				}
				Assert.IsTrue(session.Clock.IsNight);
				Assert.AreEqual(PlayerForm.Spirit, session.Form.Current, "Night met on the road");
				Assert.IsNotNull(session.Forms);

				legacyTuning = EmberTuningTestFactory.Create();
				var legacy = new GameSession(legacyTuning);
				Assert.IsNull(legacy.Forms, "The valley keeps its single form");
				Assert.AreEqual(0f, legacy.Clock.Elapsed);
			}
			finally
			{
				EmberTuningTestFactory.Destroy(tuning);
				EmberTuningTestFactory.Destroy(legacyTuning);
			}
		}
	}
}
