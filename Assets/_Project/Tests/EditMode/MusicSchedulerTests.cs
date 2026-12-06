using LastEmber.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests
{
	public sealed class MusicSchedulerTests
	{
		private static MusicTuning Tuning() => new()
		{
			InitialSilenceSeconds = 120f,
			SilenceGapSeconds = new Vector2(180f, 360f),
			CalmMaxSeconds = 180f,
			PendingEventSeconds = 20f
		};

		private static MusicScheduler NewScheduler() => new(Tuning(), () => 0f);

		private static MusicCommand Run(MusicScheduler scheduler, float seconds, bool suppressed = false)
		{
			MusicCommand last = MusicCommand.Nothing;
			for (float t = 0f; t < seconds; t += 1f)
			{
				MusicCommand command = scheduler.Tick(1f, suppressed);
				if (command.Kind != MusicCommandKind.None)
				{
					last = command;
				}
			}
			return last;
		}

		[Test]
		public void M01_SessionStartsWithPureAmbienceThenCalmMusic()
		{
			MusicScheduler scheduler = NewScheduler();
			Assert.That(Run(scheduler, 119f).Kind, Is.EqualTo(MusicCommandKind.None));
			MusicCommand command = scheduler.Tick(1f, false);
			Assert.That(command.Kind, Is.EqualTo(MusicCommandKind.Play));
			Assert.That(command.Moment, Is.EqualTo(MusicMoment.Calm));
		}

		[Test]
		public void M02_CalmMusicIsCutAndFollowedByANewSilence()
		{
			MusicScheduler scheduler = NewScheduler();
			Run(scheduler, 120f);
			MusicCommand stop = Run(scheduler, 180f);
			Assert.That(stop.Kind, Is.EqualTo(MusicCommandKind.Stop));
			Assert.That(stop.Moment, Is.EqualTo(MusicMoment.Calm));
			Assert.That(scheduler.SilenceRemaining, Is.EqualTo(180f));
		}

		[Test]
		public void M03_EventThemePlaysOnceAndInterruptsCalm()
		{
			MusicScheduler scheduler = NewScheduler();
			Run(scheduler, 120f);
			scheduler.Trigger(MusicMoment.FirstFire);
			MusicCommand command = scheduler.Tick(1f, false);
			Assert.That(command.Kind, Is.EqualTo(MusicCommandKind.Play));
			Assert.That(command.Moment, Is.EqualTo(MusicMoment.FirstFire));

			scheduler.NotifyFinished();
			scheduler.Trigger(MusicMoment.FirstFire);
			Assert.That(scheduler.Pending, Is.EqualTo(MusicMoment.None), "Event themes play once per session.");
		}

		[Test]
		public void M04_EventDoesNotInterruptAnotherEvent()
		{
			MusicScheduler scheduler = NewScheduler();
			scheduler.Trigger(MusicMoment.Dawn);
			scheduler.Tick(1f, false);
			scheduler.Trigger(MusicMoment.HearthAwakened);
			Assert.That(scheduler.Tick(1f, false).Kind, Is.EqualTo(MusicCommandKind.None));
			Assert.That(scheduler.Playing, Is.EqualTo(MusicMoment.Dawn));
			scheduler.NotifyFinished();
			Assert.That(scheduler.Tick(1f, false).Moment, Is.EqualTo(MusicMoment.HearthAwakened));
		}

		[Test]
		public void M05_StormStopsMusicAndDropsStaleEvents()
		{
			MusicScheduler scheduler = NewScheduler();
			scheduler.Trigger(MusicMoment.HearthAwakened);
			scheduler.Tick(1f, false);
			MusicCommand stop = scheduler.Tick(1f, true);
			Assert.That(stop.Kind, Is.EqualTo(MusicCommandKind.Stop));
			Assert.That(stop.Moment, Is.EqualTo(MusicMoment.HearthAwakened));

			scheduler.Trigger(MusicMoment.Dawn);
			Run(scheduler, 25f, suppressed: true);
			Assert.That(scheduler.Pending, Is.EqualTo(MusicMoment.None));
			Assert.That(scheduler.Tick(1f, false).Kind, Is.EqualTo(MusicCommandKind.None));
		}

		[Test]
		public void M06_SilenceRestartsAfterSuppression()
		{
			MusicScheduler scheduler = NewScheduler();
			Run(scheduler, 100f);
			Run(scheduler, 30f, suppressed: true);
			Assert.That(Run(scheduler, 119f).Kind, Is.EqualTo(MusicCommandKind.None));
			Assert.That(scheduler.Tick(1f, false).Moment, Is.EqualTo(MusicMoment.Calm));
		}
	}
}
