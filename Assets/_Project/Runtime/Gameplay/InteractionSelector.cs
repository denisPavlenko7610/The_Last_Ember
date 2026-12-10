using System.Collections.Generic;
using UnityEngine;

namespace LastEmber.Gameplay
{
	/// <summary>Selects the nearest visible interactable and highlights the current target.</summary>
	public sealed class InteractionSelector
	{
		private const int CandidateBufferSize = 32;
		private const int RaycastBufferSize = 64;
		private const float RayOriginHeight = 0.75f;
		private const float FocusBlend = 0.4f;
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
		private static readonly int ColorId = Shader.PropertyToID("_Color");
		internal static readonly Color FocusColor = new(1f, 0.72f, 0.32f, 1f);

		private readonly Collider[] _candidates = new Collider[CandidateBufferSize];
		private readonly RaycastHit[] _rayHits = new RaycastHit[RaycastBufferSize];
		private readonly RaycastHit[] _pointerHits = new RaycastHit[RaycastBufferSize];
		private readonly List<RendererFocus> _rendererFocus = new();
		private MaterialPropertyBlock _properties;
		private IInteractable _focused;
		private IInteractionFocusVisual _focusedVisual;

		public IInteractable Select(Transform actor, Rigidbody actorBody, float reach, out string prompt)
			=> Select(actor, actorBody, reach, default, false, out prompt);

		public IInteractable Select(Transform actor, Rigidbody actorBody, float reach, Ray pointerRay,
			bool hasPointerRay, out string prompt)
		{
			prompt = null;
			if (actor == null || reach < 0f)
			{
				SetFocused(null);
				return null;
			}

			Vector3 actorPosition = actor.position;
			Vector3 rayOrigin = GetRayOrigin(actor, actorBody);
			Component pointerTarget = hasPointerRay ? FindPointerTarget(pointerRay, actorBody) : null;
			int count = Physics.OverlapSphereNonAlloc(actorPosition, reach + 1.5f, _candidates, ~0,
				QueryTriggerInteraction.Collide);
			IInteractable best = null;
			Component bestComponent = null;
			string bestPrompt = null;
			float bestDistanceSquared = float.MaxValue;
			bool bestIsPointerTarget = false;

			for (int i = 0; i < count; i++)
			{
				Collider hit = _candidates[i];
				if (hit == null || (actorBody != null && hit.attachedRigidbody == actorBody))
				{
					continue;
				}

				IInteractable candidate = hit.GetComponentInParent<IInteractable>();
				if (candidate is not Component component)
				{
					continue;
				}

				Vector3 closest = hit.ClosestPoint(actorPosition);
				closest.y = actorPosition.y;
				float distanceSquared = (closest - actorPosition).sqrMagnitude;
				if (distanceSquared > reach * reach || !candidate.TryGetPrompt(out string candidatePrompt))
				{
					continue;
				}

				bool isPointerTarget = component == pointerTarget;
				if (bestComponent != null && ((bestIsPointerTarget && !isPointerTarget)
					|| (bestIsPointerTarget == isPointerTarget && distanceSquared >= bestDistanceSquared)))
				{
					continue;
				}

				Vector3 rayTarget = closest;
				rayTarget.y = rayOrigin.y;
				if (!HasClearPath(rayOrigin, rayTarget, actorBody, candidate))
				{
					continue;
				}

				best = candidate;
				bestComponent = component;
				bestPrompt = candidatePrompt;
				bestDistanceSquared = distanceSquared;
				bestIsPointerTarget = isPointerTarget;
			}

			SetFocused(best);
			prompt = bestPrompt;
			return best;
		}

		public void Clear() => SetFocused(null);

		private Component FindPointerTarget(Ray pointerRay, Rigidbody actorBody)
		{
			int count = Physics.RaycastNonAlloc(pointerRay, _pointerHits, Mathf.Infinity,
				Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
			if (count >= _pointerHits.Length)
			{
				return null;
			}

			int nearest = -1;
			float nearestDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider collider = _pointerHits[i].collider;
				if (collider == null || (actorBody != null && collider.attachedRigidbody == actorBody)
					|| _pointerHits[i].distance >= nearestDistance)
				{
					continue;
				}

				IInteractable interactable = collider.GetComponentInParent<IInteractable>();
				if (collider.isTrigger && interactable == null)
				{
					continue;
				}

				nearest = i;
				nearestDistance = _pointerHits[i].distance;
			}

			return nearest < 0 ? null
				: _pointerHits[nearest].collider.GetComponentInParent<IInteractable>() as Component;
		}

		private bool HasClearPath(Vector3 origin, Vector3 target, Rigidbody actorBody, IInteractable candidate)
		{
			Vector3 offset = target - origin;
			float distance = offset.magnitude;
			if (distance <= 0.001f)
			{
				return true;
			}

			int count = Physics.RaycastNonAlloc(origin, offset / distance, _rayHits, distance + 0.02f,
				Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
			if (count >= _rayHits.Length)
			{
				return false;
			}

			int nearest = -1;
			float nearestDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider collider = _rayHits[i].collider;
				if (collider == null || (actorBody != null && collider.attachedRigidbody == actorBody)
					|| _rayHits[i].distance >= nearestDistance)
				{
					continue;
				}
				nearest = i;
				nearestDistance = _rayHits[i].distance;
			}

			return nearest < 0 || _rayHits[nearest].collider.GetComponentInParent<IInteractable>() == candidate;
		}

		private static Vector3 GetRayOrigin(Transform actor, Rigidbody actorBody)
		{
			Collider bodyCollider = actorBody != null ? actorBody.GetComponent<Collider>() : null;
			return bodyCollider != null ? bodyCollider.bounds.center : actor.position + Vector3.up * RayOriginHeight;
		}

		private void SetFocused(IInteractable target)
		{
			if (ReferenceEquals(_focused, target))
			{
				return;
			}

			ClearHighlight();
			_focused = target;
			if (target is not Component component)
			{
				_focused = null;
				return;
			}

			if (target is IInteractionFocusVisual focusVisual)
			{
				_focusedVisual = focusVisual;
				focusVisual.SetInteractionFocused(true);
				return;
			}

			foreach (Renderer renderer in component.GetComponentsInChildren<Renderer>())
			{
				if (renderer == null)
				{
					continue;
				}

				Material material = renderer.sharedMaterial;
				if (material == null)
				{
					continue;
				}
				int colorId = material.HasProperty(BaseColorId) ? BaseColorId
					: material.HasProperty(ColorId) ? ColorId : 0;
				if (colorId == 0)
				{
					continue;
				}

				_properties ??= new MaterialPropertyBlock();
				renderer.GetPropertyBlock(_properties);
				bool hadColor = _properties.HasColor(colorId);
				Color originalColor = hadColor ? _properties.GetColor(colorId) : material.GetColor(colorId);
				_rendererFocus.Add(new RendererFocus(renderer, material, colorId, hadColor, originalColor));
				_properties.SetColor(colorId, Color.Lerp(originalColor, FocusColor, FocusBlend));
				renderer.SetPropertyBlock(_properties);
			}
		}

		private void ClearHighlight()
		{
			if (_focusedVisual != null && _focused is Component component && component != null)
			{
				_focusedVisual.SetInteractionFocused(false);
			}
			_focusedVisual = null;

			foreach (RendererFocus focus in _rendererFocus)
			{
				if (focus.Renderer == null)
				{
					continue;
				}

				focus.Renderer.GetPropertyBlock(_properties);
				Color restoreColor = focus.HadColorOverride || focus.Material == null
					? focus.OriginalColor
					: focus.Material.GetColor(focus.ColorId);
				_properties.SetColor(focus.ColorId, restoreColor);
				focus.Renderer.SetPropertyBlock(_properties);
			}
			_rendererFocus.Clear();
			_focused = null;
		}

		private readonly struct RendererFocus
		{
			public RendererFocus(Renderer renderer, Material material, int colorId, bool hadColorOverride,
				Color originalColor)
			{
				Renderer = renderer;
				Material = material;
				ColorId = colorId;
				HadColorOverride = hadColorOverride;
				OriginalColor = originalColor;
			}

			public Renderer Renderer { get; }
			public Material Material { get; }
			public int ColorId { get; }
			public bool HadColorOverride { get; }
			public Color OriginalColor { get; }
		}
	}
}