using LastEmber.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace LastEmber.Gameplay
{
	/// <summary>Grid placement with preview, validation and atomic spend (contracts §4). B toggles, 1/2 select, R rotates.</summary>
	[DefaultExecutionOrder(10)]
	[RequireComponent(typeof(PlayerController))]
	public sealed class BuildController : MonoBehaviour
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
		private readonly Collider[] _overlaps = new Collider[16];

		[SerializeField] private BuildableDefinition[] _buildables;
		[SerializeField] private Material _ghostMaterial;

		private GameSession _session;
		private EmberText _text;
		private IObjectResolver _resolver;
		private PlayerController _player;
		private GameObject _ghost;
		private Renderer[] _ghostRenderers;
		private MaterialPropertyBlock _block;
		private int _selected;
		private int _rotation;
		private float _placeCooldown;

		public bool IsActive => _ghost != null;
		public BuildableDefinition Selected => _buildables != null && _buildables.Length > 0 ? _buildables[_selected] : null;
		public bool LastValid { get; private set; }
		public string LastReason { get; private set; }
		public BuildableDefinition[] Buildables => _buildables;

		[Inject]
		public void Construct(GameSession session, IObjectResolver resolver, EmberText text)
		{
			_session = session;
			_text = text;
			_resolver = resolver;
		}

		private void Awake()
		{
			_player = GetComponent<PlayerController>();
			_block = new MaterialPropertyBlock();
		}

		private void Update()
		{
			if (Time.timeScale <= 0f || _buildables == null || _buildables.Length == 0)
			{
				return;
			}
			EmberInput input = _player.Input;
			_placeCooldown = Mathf.Max(0f, _placeCooldown - Time.deltaTime);
			if (input.Consume(input.Build))
			{
				if (IsActive)
				{
					Cancel();
				}
				else
				{
					Begin(_selected);
				}
			}
			if (input.Consume(input.Slot1))
			{
				Begin(0);
			}
			if (input.Consume(input.Slot2) && _buildables.Length > 1)
			{
				Begin(1);
			}
			if (!IsActive)
			{
				input.Consume(input.Cancel);
				input.Consume(input.Rotate);
				return;
			}
			if (input.Consume(input.Cancel))
			{
				Cancel();
				return;
			}
			if (input.Consume(input.Rotate))
			{
				_rotation = (_rotation + 1) % 4;
			}
			if (!_player.TryGetPointerGround(out Vector3 pointer))
			{
				return;
			}
			Vector3 center = Snap(pointer, Selected.Footprint);
			Quaternion rotation = Quaternion.Euler(0f, _rotation * 90f, 0f);
			_ghost.transform.SetPositionAndRotation(center, rotation);
			LastValid = Validate(center, Selected.Footprint, out string reason);
			LastReason = reason;
			Tint(LastValid ? new Color(0.4f, 1f, 0.5f, 0.45f) : new Color(1f, 0.3f, 0.25f, 0.45f));
			if (input.Consume(input.Attack) && _placeCooldown <= 0f)
			{
				TryPlace(center, rotation);
			}
		}

		private void Begin(int index)
		{
			if (!_player.Permit(PlayerAction.Build))
			{
				return;
			}
			_selected = Mathf.Clamp(index, 0, _buildables.Length - 1);
			DestroyGhost();
			BuildableDefinition definition = Selected;
			_ghost = Instantiate(definition.Prefab);
			_ghost.name = "BuildGhost";
			foreach (Behaviour behaviour in _ghost.GetComponentsInChildren<Behaviour>(true))
			{
				behaviour.enabled = false;
			}
			foreach (Collider collider in _ghost.GetComponentsInChildren<Collider>(true))
			{
				collider.enabled = false;
			}
			foreach (ParticleSystem particles in _ghost.GetComponentsInChildren<ParticleSystem>(true))
			{
				particles.gameObject.SetActive(false);
			}
			_ghostRenderers = _ghost.GetComponentsInChildren<Renderer>();
			foreach (Renderer target in _ghostRenderers)
			{
				var materials = new Material[target.sharedMaterials.Length];
				for (int i = 0; i < materials.Length; i++)
				{
					materials[i] = _ghostMaterial;
				}
				target.sharedMaterials = materials;
				target.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			}
		}

		public void Cancel()
		{
			DestroyGhost();
		}

		private void OnDisable() => DestroyGhost();

		private void DestroyGhost()
		{
			if (_ghost != null)
			{
				Destroy(_ghost);
				_ghost = null;
			}
		}

		private void Tint(Color color)
		{
			foreach (Renderer target in _ghostRenderers)
			{
				target.GetPropertyBlock(_block);
				_block.SetColor(BaseColorId, color);
				target.SetPropertyBlock(_block);
			}
		}

		private static Vector3 Snap(Vector3 point, Vector2Int footprint)
		{
			float x = footprint.x % 2 == 0 ? Mathf.Round(point.x) : Mathf.Floor(point.x) + 0.5f;
			float z = footprint.y % 2 == 0 ? Mathf.Round(point.z) : Mathf.Floor(point.z) + 0.5f;
			return new Vector3(x, 0f, z);
		}

		private bool Validate(Vector3 center, Vector2Int footprint, out string reason)
		{
			Vector2Int size = _session.Tuning.WorldSize;
			Vector2 half = new(footprint.x * 0.5f, footprint.y * 0.5f);
			if (center.x - half.x < 1f || center.z - half.y < 1f || center.x + half.x > size.x - 1 || center.z + half.y > size.y - 1)
			{
				reason = _text.Get("build.outside");
				return false;
			}
			Vector3 offset = center - transform.position;
			offset.y = 0f;
			if (offset.magnitude > _session.Tuning.PlacementMaxDistance + Mathf.Max(half.x, half.y))
			{
				reason = _text.Get("build.distance");
				return false;
			}
			int count = Physics.OverlapBoxNonAlloc(center + Vector3.up * 0.75f,
				new Vector3(half.x - 0.05f, 0.7f, half.y - 0.05f), _overlaps, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++)
			{
				if (_overlaps[i].GetComponentInParent<GroundSurface>() == null)
				{
					reason = _overlaps[i].GetComponentInParent<PlayerController>() != null ? _text.Get("build.player") : _text.Get("build.blocked");
					return false;
				}
			}
			if (!_session.Inventory.CanAfford(Selected.Cost))
			{
				reason = _text.Get("build.need", _session.Inventory.DescribeShortfall(Selected.Cost, _text.Item));
				return false;
			}
			reason = null;
			return true;
		}

		public HeatEmitter SpawnBuilding(BuildableDefinition definition, Vector3 center, Quaternion rotation, string instanceId)
		{
			GameObject building = _resolver.Instantiate(definition.Prefab, center, rotation);
			var emitter = building.GetComponent<HeatEmitter>();
			emitter.SetPlacement(definition.Id, instanceId);
			return emitter;
		}

		private void TryPlace(Vector3 center, Quaternion rotation)
		{
			BuildableDefinition definition = Selected;
			if (!_player.Permit(PlayerAction.Build))
			{
				return;
			}
			if (!Validate(center, definition.Footprint, out string reason))
			{
				_session.Notify(_text.Get("build.failure", _text.Building(definition.Id), reason));
				return;
			}
			if (!_session.Inventory.TrySpend(definition.Cost))
			{
				return;
			}
			_placeCooldown = 0.25f;
			try
			{
				SpawnBuilding(definition, center, rotation, System.Guid.NewGuid().ToString("N"));
				Physics.SyncTransforms();
			}
			catch
			{
				_session.Inventory.TryAddAll(definition.Cost);
				throw;
			}
			_session.Progress.SourcesBuilt++;
			_session.Notify(_text.Get("build.success", _text.Building(definition.Id)));
			Cancel();
		}
	}
}
