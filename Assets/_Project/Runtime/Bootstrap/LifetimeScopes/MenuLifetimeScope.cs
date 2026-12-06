using RD.Audio;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Bootstrap
{
	/// <summary>Main menu scene scope; text, settings and scene flow come from <see cref="ApplicationLifetimeScope"/>.</summary>
	public sealed class MenuLifetimeScope : LifetimeScope
	{
		protected override void Configure(IContainerBuilder builder)
		{
			builder.RegisterComponentInHierarchy<MainMenu>();
			builder.RegisterComponentInHierarchy<MenuSoundscape>();
			builder.Register(_ => new AudioService(transform, new AudioServiceOptions(maxVoiceCount: 8, prewarmVoiceCount: 4)),
				Lifetime.Singleton);
		}
	}
}
