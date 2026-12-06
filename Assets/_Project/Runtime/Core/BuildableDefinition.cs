using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Authoring definition of a placeable heat source (P0: campfire, lantern).</summary>
	[CreateAssetMenu(menuName = "Last Ember/Buildable", fileName = "Buildable")]
	public sealed class BuildableDefinition : ScriptableObject
	{
		public string Id;
		public string DisplayName;
		public ItemStack[] Cost;
		public Vector2Int Footprint = Vector2Int.one;
		public GameObject Prefab;
	}
}
