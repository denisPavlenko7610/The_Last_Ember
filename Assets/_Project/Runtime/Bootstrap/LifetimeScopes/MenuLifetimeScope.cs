using RD.Audio;
using RD.DependencyInjection;

namespace LastEmber.Bootstrap
{
	/// <summary>Main menu scene scope; text, settings and scene flow come from <see cref="ApplicationLifetimeScope"/>.</summary>
	public sealed class MenuLifetimeScope : LifetimeScope
	{
		protected override void Awake()
		{
			ApplicationLifetimeScope parent = ApplicationLifetimeScope.Active;
			if (parent == null)
			{
				throw new System.InvalidOperationException("Application lifetime scope must be built before a menu scope.");
			}

			Build(parent);
			base.Awake();
		}

		protected override void Configure(ContainerBuilder builder)
		{
			builder.RegisterComponentInHierarchy<MainMenu>();
			builder.RegisterComponentInHierarchy<MenuSoundscape>();
			builder.RegisterFactory<AudioService>(_ => new AudioService(transform, new AudioServiceOptions(maxVoiceCount: 8, prewarmVoiceCount: 4)),
				Lifetime.Singleton);
		}
	}
}
