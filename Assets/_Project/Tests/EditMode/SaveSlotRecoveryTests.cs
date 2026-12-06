using System.IO;
using System.Linq;
using LastEmber.Core;
using NUnit.Framework;

namespace LastEmber.Tests.EditMode
{
	/// <summary>A damaged primary must not block saving, nor be pushed over the last valid backup (GDD §13, P09).</summary>
	public sealed class SaveSlotRecoveryTests
	{
		private string _directory;
		private string Primary => Path.Combine(_directory, "slot.json");
		private string Backup => Primary + ".bak";

		private static bool IsValid(string payload) => payload.StartsWith("valid");

		[SetUp]
		public void SetUp()
		{
			_directory = Path.Combine(Path.GetTempPath(), "LastEmberSaveRecovery_" + System.Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_directory);
		}

		[TearDown]
		public void TearDown() => Directory.Delete(_directory, true);

		private string[] Rejected() => Directory.GetFiles(_directory, "slot.json" + SaveSlotRecovery.RejectedSuffix + "*");

		[Test]
		public void DamagedPrimaryIsKeptAsideAndBackupRestored()
		{
			File.WriteAllText(Primary, "{ broken");
			File.WriteAllText(Backup, "valid old");
			string rejected = SaveSlotRecovery.RecoverPrimary(_directory, "slot", IsValid);
			Assert.IsNotNull(rejected);
			Assert.AreEqual("{ broken", File.ReadAllText(rejected), "The damaged copy is preserved");
			Assert.AreEqual("valid old", File.ReadAllText(Primary), "The next write rotates a valid copy into .bak");
			Assert.AreEqual("valid old", File.ReadAllText(Backup));
		}

		[Test]
		public void HealthyOrUnrecoverableSlotsAreLeftAlone()
		{
			Assert.IsNull(SaveSlotRecovery.RecoverPrimary(_directory, "slot", IsValid), "No files");

			File.WriteAllText(Primary, "valid new");
			File.WriteAllText(Backup, "{ broken");
			Assert.IsNull(SaveSlotRecovery.RecoverPrimary(_directory, "slot", IsValid), "Valid primary");
			Assert.AreEqual("valid new", File.ReadAllText(Primary));

			File.WriteAllText(Primary, "{ broken");
			Assert.IsNull(SaveSlotRecovery.RecoverPrimary(_directory, "slot", IsValid), "No valid copy: refuse, touch nothing");
			Assert.AreEqual("{ broken", File.ReadAllText(Primary));
			Assert.AreEqual("{ broken", File.ReadAllText(Backup));

			File.Delete(Backup);
			Assert.IsNull(SaveSlotRecovery.RecoverPrimary(_directory, "slot", IsValid), "Damaged primary without backup");
			Assert.IsFalse(Rejected().Any());
		}
	}
}
