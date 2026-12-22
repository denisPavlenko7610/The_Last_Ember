using UnityEngine;

namespace LastEmber.Gameplay
{
	public interface IPrefabInstantiator
	{
		GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null);

		T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : MonoBehaviour;
	}
}