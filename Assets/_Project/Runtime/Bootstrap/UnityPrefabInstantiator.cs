using System;
using LastEmber.Gameplay;
using RD.DependencyInjection;
using UnityEngine;

namespace LastEmber.Bootstrap
{
	public sealed class UnityPrefabInstantiator : IPrefabInstantiator, IDisposable
	{
		private readonly Func<Container> _container;
		private readonly Transform _stagingRoot;

		public UnityPrefabInstantiator(Func<Container> container, Transform scope)
		{
			_container = container ?? throw new ArgumentNullException(nameof(container));
			if (scope == null)
			{
				throw new ArgumentNullException(nameof(scope));
			}

			GameObject stagingRoot = new GameObject(nameof(UnityPrefabInstantiator) + "Staging");
			stagingRoot.SetActive(false);
			stagingRoot.transform.SetParent(scope, false);
			_stagingRoot = stagingRoot.transform;
		}

		public GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
		{
			GameObject instance = _container().Instantiate(prefab, _stagingRoot);
			instance.transform.SetPositionAndRotation(position, rotation);
			instance.transform.SetParent(parent, true);
			return instance;
		}

		public T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : MonoBehaviour
		{
			T instance = _container().Instantiate(prefab, _stagingRoot);
			instance.transform.SetPositionAndRotation(position, rotation);
			instance.transform.SetParent(parent, true);
			return instance;
		}

		public void Dispose()
		{
			if (_stagingRoot != null)
			{
				UnityEngine.Object.Destroy(_stagingRoot.gameObject);
			}
		}
	}
}