using System;
using LastEmber.Core;
using LastEmber.Gameplay;
using RD.Audio;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Bootstrap
{
	/// <summary>Scene scope for one game session (valley or roads): tuning, session state, pause, ticking, scene components.</summary>
	[DefaultExecutionOrder(-5000)]
	[DisallowMultipleComponent]
	public sealed class GameLifetimeScope : LifetimeScope
	{
		[SerializeField] private EmberTuning _tuning;

		protected override void Configure(IContainerBuilder builder)
		{
			if (_tuning == null)
			{
				throw new InvalidOperationException($"{nameof(GameLifetimeScope)} requires an {nameof(EmberTuning)} asset.");
			}
			builder.RegisterInstance(_tuning);
			builder.Register<GameSession>(Lifetime.Singleton);
			builder.Register<ValleySaves>(Lifetime.Singleton);
			builder.Register<RoadsSaves>(Lifetime.Singleton);
			builder.Register<PauseService>(Lifetime.Singleton);
			builder.RegisterEntryPoint<SessionTicker>();
			builder.Register(_ => new AudioService(transform, new AudioServiceOptions(maxVoiceCount: 24, prewarmVoiceCount: 8)),
				Lifetime.Singleton);
			builder.RegisterComponentInHierarchy<PlayerController>();
			builder.RegisterBuildCallback(resolver =>
			{
				foreach (GameObject root in gameObject.scene.GetRootGameObjects())
				{
					if (root != gameObject)
					{
						resolver.InjectGameObject(root);
					}
				}
			});
		}
	}
}
