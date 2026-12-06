using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastEmber.Core
{
	/// <summary>One registered heat contributor. Gameplay owns its lifetime; the grid only reads it.</summary>
	public sealed class HeatSource
	{
		internal HeatSource(int id, Vector2 center, float radius, HeatSourceFlags flags)
		{
			Id = id;
			Center = center;
			Radius = radius;
			Flags = flags;
		}

		public int Id { get; }
		public Vector2 Center { get; set; }
		public float Radius { get; set; }
		public bool Active { get; set; }
		public HeatSourceFlags Flags { get; }
		public bool IsPulse => (Flags & HeatSourceFlags.Pulse) != 0;
		public bool IsPermanent => (Flags & HeatSourceFlags.Permanent) != 0;
	}

	[Flags]
	public enum HeatSourceFlags
	{
		None = 0,
		Permanent = 1,
		/// <summary>Temporary player pulse: thaws the ground, never warms its owner or opens a gate.</summary>
		Pulse = 2
	}

	/// <summary>
	/// Authoritative CPU heat grid (GDD §4, contracts §3). Max of influences, not a sum. Recomputed on a fixed tick.
	/// Stationary heat drives player warmth and gates; thaw is the slow visual/world state that also gates resin.
	/// </summary>
	public sealed class HeatGrid
	{
		private readonly float[] _stationary;
		private readonly float[] _permanent;
		private readonly float[] _target;
		private readonly float[] _thaw;
		private readonly List<HeatSource> _sources = new();
		private int _nextId = 1;

		public HeatGrid(int width, int height, Vector2 origin, float cellSize, float thawSeconds, float refreezeSeconds)
		{
			if (width <= 0 || height <= 0 || cellSize <= 0f || thawSeconds <= 0f || refreezeSeconds <= 0f)
			{
				throw new ArgumentException("Heat grid dimensions and rates must be positive.");
			}
			Width = width;
			Height = height;
			Origin = origin;
			CellSize = cellSize;
			ThawSeconds = thawSeconds;
			RefreezeSeconds = refreezeSeconds;
			int count = width * height;
			_stationary = new float[count];
			_permanent = new float[count];
			_target = new float[count];
			_thaw = new float[count];
		}

		public int Width { get; }
		public int Height { get; }
		public Vector2 Origin { get; }
		public float CellSize { get; }
		public float ThawSeconds { get; }
		public float RefreezeSeconds { get; }
		public IReadOnlyList<HeatSource> Sources => _sources;
		public IReadOnlyList<float> Thaw => _thaw;
		public int Version { get; private set; }

		public HeatSource AddSource(Vector2 center, float radius, HeatSourceFlags flags = HeatSourceFlags.None)
		{
			if (!(radius > 0f) || float.IsInfinity(radius))
			{
				throw new ArgumentException("Heat radius must be finite and positive.", nameof(radius));
			}
			var source = new HeatSource(_nextId++, center, radius, flags) { Active = true };
			_sources.Add(source);
			return source;
		}

		public void RemoveSource(HeatSource source) => _sources.Remove(source);

		/// <summary>Normalized influence: 1 inside 0.8R, 0.5 at R, 0 beyond 1.2R.</summary>
		public static float Falloff(float distance, float radius)
		{
			return Mathf.Clamp01(1f - (distance - 0.8f * radius) / (0.4f * radius));
		}

		/// <summary>Recompute heat fields and integrate thaw over one fixed simulation step.</summary>
		public void Tick(float dt)
		{
			Array.Clear(_stationary, 0, _stationary.Length);
			Array.Clear(_permanent, 0, _permanent.Length);
			Array.Clear(_target, 0, _target.Length);
			foreach (HeatSource source in _sources)
			{
				if (source.Active)
				{
					Stamp(source);
				}
			}

			float thawStep = dt / ThawSeconds;
			float freezeStep = dt / RefreezeSeconds;
			for (int i = 0; i < _thaw.Length; i++)
			{
				float target = _target[i];
				float current = _thaw[i];
				_thaw[i] = target > current
					? Mathf.Min(target, current + thawStep)
					: Mathf.Max(target, current - freezeStep);
			}
			Version++;
		}

		public void RestoreThaw(float[] thaw)
		{
			Array.Copy(thaw, _thaw, _thaw.Length);
			Tick(0f);
		}

		private void Stamp(HeatSource source)
		{
			float reach = source.Radius * 1.2f;
			int minX = Mathf.Max(0, Mathf.FloorToInt((source.Center.x - reach - Origin.x) / CellSize));
			int maxX = Mathf.Min(Width - 1, Mathf.FloorToInt((source.Center.x + reach - Origin.x) / CellSize));
			int minZ = Mathf.Max(0, Mathf.FloorToInt((source.Center.y - reach - Origin.y) / CellSize));
			int maxZ = Mathf.Min(Height - 1, Mathf.FloorToInt((source.Center.y + reach - Origin.y) / CellSize));
			for (int z = minZ; z <= maxZ; z++)
			{
				for (int x = minX; x <= maxX; x++)
				{
					Vector2 cellCenter = CellCenter(x, z);
					float value = Falloff(Vector2.Distance(cellCenter, source.Center), source.Radius);
					if (value <= 0f)
					{
						continue;
					}
					int index = z * Width + x;
					_target[index] = Mathf.Max(_target[index], value);
					if (source.IsPulse)
					{
						continue;
					}
					_stationary[index] = Mathf.Max(_stationary[index], value);
					if (source.IsPermanent)
					{
						_permanent[index] = Mathf.Max(_permanent[index], value);
					}
				}
			}
		}

		public Vector2 CellCenter(int x, int z) => Origin + new Vector2((x + 0.5f) * CellSize, (z + 0.5f) * CellSize);

		public bool TryGetCell(Vector2 worldXZ, out int x, out int z)
		{
			x = Mathf.FloorToInt((worldXZ.x - Origin.x) / CellSize);
			z = Mathf.FloorToInt((worldXZ.y - Origin.y) / CellSize);
			return x >= 0 && z >= 0 && x < Width && z < Height;
		}

		public float SampleStationary(Vector2 worldXZ) => Sample(_stationary, worldXZ);
		public float SamplePermanent(Vector2 worldXZ) => Sample(_permanent, worldXZ);
		public float SampleThaw(Vector2 worldXZ) => Sample(_thaw, worldXZ);
		public float StationaryAt(int x, int z) => InBounds(x, z) ? _stationary[z * Width + x] : 0f;
		public float ThawAt(int x, int z) => InBounds(x, z) ? _thaw[z * Width + x] : 0f;

		private bool InBounds(int x, int z) => x >= 0 && z >= 0 && x < Width && z < Height;

		private float Sample(float[] field, Vector2 worldXZ)
		{
			return TryGetCell(worldXZ, out int x, out int z) ? field[z * Width + x] : 0f;
		}
	}
}
