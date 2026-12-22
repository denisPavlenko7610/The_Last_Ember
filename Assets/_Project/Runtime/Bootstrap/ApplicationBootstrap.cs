using System;
using System.Threading;
using LastEmber.Gameplay;
using RD.SceneFlow;
using UnityEngine;
using UnityEngine.SceneManagement;
using RD.DependencyInjection;

namespace LastEmber.Bootstrap
{
	/// <summary>
	/// Leaves the Boot scene once the application scope is built: to the main menu in a player, or in the Editor to the
	/// scene that was open when Play was pressed (Boot is always the Play Mode start scene).
	/// </summary>
	public sealed class ApplicationBootstrap : IStartable, IDisposable
	{
		/// <summary>SessionState key holding the scene path the Editor asked Play Mode to continue to.</summary>
		public const string EditorTargetSceneKey = "LastEmber.PlayModeTargetScene";

		private readonly ISceneFlow _scenes;
		private readonly CancellationTokenSource _lifetime = new();

		public ApplicationBootstrap(ISceneFlow scenes)
		{
			_scenes = scenes ?? throw new ArgumentNullException(nameof(scenes));
		}

		public void Start() => _ = EnterFirstSceneAsync(_lifetime.Token);

		public void Dispose()
		{
			_lifetime.Cancel();
			_lifetime.Dispose();
		}

		private async Awaitable EnterFirstSceneAsync(CancellationToken cancellation)
		{
			try
			{
				if (!_scenes.IsLoaded(SceneIds.Boot))
				{
					return;
				}
#if UNITY_EDITOR
				string target = UnityEditor.SessionState.GetString(EditorTargetSceneKey, string.Empty);
				UnityEditor.SessionState.EraseString(EditorTargetSceneKey);
				if (!string.IsNullOrEmpty(target))
				{
					// Labs and other scenes outside the catalog load by path; only the Editor can do that.
					await UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(target,
						new LoadSceneParameters(LoadSceneMode.Single));
					return;
				}
#endif
				await _scenes.ChangeSceneAsync(SceneIds.Menu, cancellation);
			}
			catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}
}
