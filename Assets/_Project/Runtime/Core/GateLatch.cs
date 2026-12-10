using System;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>Frozen passage: opens permanently after continuous stationary warmth on every control cell.</summary>
	public sealed class GateLatch
	{
		public GateLatch(string id, Vector2Int[] controlCells, float requiredSeconds)
		{
			Id = id;
			ControlCells = controlCells;
			RequiredSeconds = requiredSeconds;
		}

		public event Action Opened;
		public string Id { get; }
		public Vector2Int[] ControlCells { get; }
		public float RequiredSeconds { get; }
		public float Progress { get; private set; }
		public bool IsOpen { get; private set; }
		public int WarmCells { get; private set; }

		public void Tick(float dt, HeatGrid grid, float enterWarmAt)
		{
			if (IsOpen)
			{
				return;
			}
			WarmCells = 0;
			foreach (Vector2Int cell in ControlCells)
			{
				if (grid.StationaryAt(cell.x, cell.y) >= enterWarmAt)
				{
					WarmCells++;
				}
			}
			Progress = WarmCells == ControlCells.Length ? Progress + dt : 0f;
			if (Progress >= RequiredSeconds)
			{
				ForceOpen();
			}
		}

		public void Restore(bool open, float progress)
		{
			IsOpen = open;
			Progress = progress;
			WarmCells = open ? ControlCells.Length : 0;
		}

		public void ForceOpen()
		{
			if (IsOpen)
			{
				return;
			}
			IsOpen = true;
			Progress = RequiredSeconds;
			Opened?.Invoke();
		}
	}
}