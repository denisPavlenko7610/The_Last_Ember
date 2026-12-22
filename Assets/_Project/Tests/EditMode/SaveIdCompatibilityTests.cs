using System;
using System.Collections.Generic;
using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;

namespace LastEmber.Tests.EditMode
{
	public sealed class SaveIdCompatibilityTests
	{
		[Test]
		public void UnknownResourcePlacementIdRequiresExplicitMigration()
		{
			Type policyType = typeof(RoadsSaves).Assembly.GetType("LastEmber.Gameplay.SaveContentCompatibility");
			Assert.IsNotNull(policyType);
			MethodInfo requireKnown = policyType.GetMethod("RequireKnownResourcePlacement", BindingFlags.Static | BindingFlags.NonPublic);
			Assert.IsNotNull(requireKnown);
			var knownNodes = new Dictionary<string, ResourceNode>(StringComparer.Ordinal)
			{
				["roads.wood.current"] = null
			};

			TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() =>
				requireKnown.Invoke(null, new object[] { "roads.wood.removed", knownNodes }));

			StringAssert.Contains("roads.wood.removed", exception.InnerException.Message);
			StringAssert.Contains("explicit migration", exception.InnerException.Message);
		}

		[Test]
		public void KnownResourcePlacementIdRemainsLoadable()
		{
			Type policyType = typeof(RoadsSaves).Assembly.GetType("LastEmber.Gameplay.SaveContentCompatibility");
			Assert.IsNotNull(policyType);
			MethodInfo requireKnown = policyType.GetMethod("RequireKnownResourcePlacement", BindingFlags.Static | BindingFlags.NonPublic);
			Assert.IsNotNull(requireKnown);
			var knownNodes = new Dictionary<string, ResourceNode>(StringComparer.Ordinal)
			{
				["roads.wood.current"] = null
			};

			Assert.DoesNotThrow(() => requireKnown.Invoke(null, new object[] { "roads.wood.current", knownNodes }));
		}
	}
}