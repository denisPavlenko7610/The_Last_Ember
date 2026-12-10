using System;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Permanent progress flags; death never rolls them back.</summary>
	[Serializable]
	public sealed class GameProgress
	{
		public bool FirstResin;
		public bool SeedAcquired;
		public bool SeedConsumed;
		public bool GateOpened;
		public bool HearthActivated;
		public int SourcesBuilt;
		public string[] SeenStoryIds = Array.Empty<string>();
		public Vector3 Checkpoint;
	}
}