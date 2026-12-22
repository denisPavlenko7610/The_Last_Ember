using System;
using LastEmber.Core;
using LastEmber.Gameplay;
using RD.Audio;
using RD.DependencyInjection;
using UnityEngine;

namespace LastEmber.Bootstrap
{
	/// <summary>Scene scope for one game session (valley or roads): tuning, session state, pause, ticking, scene components.</summary>
	[DefaultExecutionOrder(-5000)]
	[DisallowMultipleComponent]
	public sealed class GameLifetimeScope : LifetimeScope
	{
		[SerializeField] private EmberTuning _tuning;

		protected override void Awake()
		{
			ApplicationLifetimeScope parent = ApplicationLifetimeScope.Active;
			if (parent == null)
			{
				throw new InvalidOperationException("Application lifetime scope must be built before a game scope.");
			}

			Build(parent);
			base.Awake();

			foreach (GameObject root in gameObject.scene.GetRootGameObjects())
			{
				if (root != gameObject && !root.TryGetComponent(out LifetimeScope _))
				{
					Container.InjectGameObject(root);
				}
			}
		}

		protected override void Configure(ContainerBuilder builder)
		{
			if (_tuning == null)
			{
				throw new InvalidOperationException($"{nameof(GameLifetimeScope)} requires an {nameof(EmberTuning)} asset.");
			}
			builder.RegisterInstance(_tuning);
			builder.RegisterFactory<IPrefabInstantiator>(
				_ => new UnityPrefabInstantiator(() => Container, transform),
				Lifetime.Scoped
			);
			builder.Register<GameSession>(Lifetime.Singleton);
			builder.Register<ValleySaves>(Lifetime.Singleton);
			builder.Register<RoadsSaves>(Lifetime.Singleton);
			builder.Register<PauseService>(Lifetime.Singleton);
			builder.RegisterEntryPoint<SessionTicker>();
			builder.RegisterFactory<AudioService>(_ => new AudioService(transform, new AudioServiceOptions(maxVoiceCount: 24, prewarmVoiceCount: 8)),
				Lifetime.Singleton);
			builder.RegisterComponentInHierarchy<PlayerController>();
		}
	}
}
