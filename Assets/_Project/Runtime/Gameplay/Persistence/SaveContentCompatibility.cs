using System.Collections.Generic;
using RD.Save;

namespace LastEmber.Gameplay
{
	internal static class SaveContentCompatibility
	{
		internal static void RequireKnownResourcePlacement(string placementId, IReadOnlyDictionary<string, ResourceNode> knownNodes)
		{
			if (string.IsNullOrWhiteSpace(placementId))
			{
				throw new InvalidSaveDataException("Invalid resource placement ID.");
			}
			if (!knownNodes.ContainsKey(placementId))
			{
				throw new InvalidSaveDataException($"Save references removed or renamed resource placement ID '{placementId}'. "
					+ "Keep the matching content or add an explicit migration before loading.");
			}
		}
	}
}