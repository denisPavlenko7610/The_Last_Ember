using System;
using System.Reflection;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class ContinueRequestLifecycleTests
	{
		[TestCase(typeof(RoadsSaves))]
		[TestCase(typeof(ValleySaves))]
		public void ContinueRequestResetsAtSubsystemRegistration(Type savesType)
		{
			PropertyInfo continueRequested = savesType.GetProperty(nameof(RoadsSaves.ContinueRequested));
			MethodInfo reset = savesType.GetMethod("ResetContinueRequested", BindingFlags.Static | BindingFlags.NonPublic);
			Assert.IsNotNull(reset);
			RuntimeInitializeOnLoadMethodAttribute callback = reset.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
			Assert.IsNotNull(callback);
			Assert.AreEqual(RuntimeInitializeLoadType.SubsystemRegistration, callback.loadType);

			try
			{
				continueRequested.SetValue(null, true);
				reset.Invoke(null, null);
				Assert.IsFalse((bool)continueRequested.GetValue(null));
			}
			finally
			{
				continueRequested.SetValue(null, false);
			}
		}
	}
}