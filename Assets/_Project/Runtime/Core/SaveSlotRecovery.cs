using System;
using System.IO;

namespace LastEmber.Core
{
	/// <summary>
	/// Lets a save slot accept new writes after its primary copy went bad (GDD §13). A primary/backup pair rotates on
	/// every write (the old primary becomes <c>.bak</c>), so writing over a damaged primary would push it over the last
	/// valid backup. When the primary is rejected but the backup is valid, the primary is kept aside as
	/// <c>&lt;slot&gt;.json.rejected-&lt;UTC time&gt;</c> and the backup is copied back as the primary; the next write then rotates
	/// a valid copy into <c>.bak</c>. With no valid copy at all nothing is touched and the caller keeps refusing to save.
	/// </summary>
	public static class SaveSlotRecovery
	{
		public const string RejectedSuffix = ".rejected-";
		private const string BackupSuffix = ".bak";

		/// <returns>The path of the set-aside primary, or null when nothing needed recovering or nothing could be.</returns>
		public static string RecoverPrimary(string directory, string slot, Func<string, bool> isValid,
			string extension = ".json")
		{
			if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(slot) || isValid == null)
			{
				throw new ArgumentException("Directory, slot and validator are required.");
			}
			string primary = Path.Combine(directory, slot + extension);
			string backup = primary + BackupSuffix;
			if (!File.Exists(primary) || !File.Exists(backup) || isValid(File.ReadAllText(primary))
				|| !isValid(File.ReadAllText(backup)))
			{
				return null;
			}
			string rejected = $"{primary}{RejectedSuffix}{DateTime.UtcNow:yyyyMMdd-HHmmss}";
			File.Copy(primary, rejected, true);
			File.Copy(backup, primary, true);
			return rejected;
		}
	}
}
