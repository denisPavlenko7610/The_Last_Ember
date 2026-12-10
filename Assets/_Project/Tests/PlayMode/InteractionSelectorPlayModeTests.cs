using System.Collections;
using System.Collections.Generic;
using LastEmber.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastEmber.Tests.PlayMode
{
	public sealed class InteractionSelectorPlayModeTests
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
		private static readonly int ColorId = Shader.PropertyToID("_Color");
		private static readonly Color OriginalColor = new(0.38f, 0.47f, 0.59f, 1f);

		private readonly List<GameObject> _objects = new();
		private InteractionSelector _selector;
		private Material _material;
		private int _colorId;

		[SetUp]
		public void SetUp()
		{
			Shader shader = Shader.Find("Universal Render Pipeline/Lit");
			Assert.That(shader, Is.Not.Null, "The project URP Lit shader must be available to test selection tint.");
			_material = new Material(shader);
			_colorId = _material.HasProperty(BaseColorId) ? BaseColorId : ColorId;
			Assert.That(_material.HasProperty(_colorId), Is.True);
			_material.SetColor(_colorId, OriginalColor);
			_selector = new InteractionSelector();
		}

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			_selector?.Clear();
			foreach (GameObject item in _objects)
			{
				if (item != null)
				{
					Object.Destroy(item);
				}
			}
			if (_material != null)
			{
				Object.Destroy(_material);
			}
			yield return null;
		}

		[Test]
		public void NearestVisibleTargetWinsAndLosesHighlightWhenOutOfRange()
		{
			Transform actor = CreateActor();
			InteractionSelectorPlayModeTarget near = CreateTarget("near", new Vector3(0f, 0.75f, 2f));
			InteractionSelectorPlayModeTarget far = CreateTarget("far", new Vector3(2f, 0.75f, 2f));
			Physics.SyncTransforms();

			IInteractable selected = _selector.Select(actor, null, 4f, out string prompt);

			Assert.That(selected, Is.SameAs(near));
			Assert.That(prompt, Is.EqualTo("near"));
			Renderer renderer = near.GetComponent<Renderer>();
			var block = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(block);
			Assert.That(block.HasColor(_colorId), Is.True);
			Assert.That(block.GetColor(_colorId), Is.Not.EqualTo(OriginalColor));
			Assert.That(far.GetComponent<Renderer>().GetPropertyBlockColor(_colorId), Is.EqualTo(Color.clear));

			actor.position = new Vector3(0f, 0f, 12f);
			Physics.SyncTransforms();
			Assert.That(_selector.Select(actor, null, 4f, out prompt), Is.Null);
			renderer.GetPropertyBlock(block);
			Assert.That(Vector4.Distance(block.GetColor(_colorId), OriginalColor), Is.LessThan(0.001f));
			Assert.That(Vector4.Distance(_material.GetColor(_colorId), OriginalColor), Is.LessThan(0.001f));
		}

		[Test]
		public void CursorTargetOutranksNearerTarget()
		{
			Transform actor = CreateActor();
			CreateTarget("near", new Vector3(0f, 0.75f, 2f));
			InteractionSelectorPlayModeTarget cursorTarget = CreateTarget("cursor", new Vector3(2f, 0.75f, 2f));
			Physics.SyncTransforms();
			var pointerRay = new Ray(new Vector3(2f, 5f, 2f), Vector3.down);

			IInteractable selected = _selector.Select(actor, null, 4f, pointerRay, true, out string prompt);

			Assert.That(selected, Is.SameAs(cursorTarget));
			Assert.That(prompt, Is.EqualTo("cursor"));
		}

		[Test]
		public void SolidObstacleSkipsNearTargetAndSelectsVisibleAlternative()
		{
			Transform actor = CreateActor();
			InteractionSelectorPlayModeTarget blocked = CreateTarget("blocked", new Vector3(0f, 0.75f, 2f));
			InteractionSelectorPlayModeTarget visible = CreateTarget("visible", new Vector3(2f, 0.75f, 2f));
			GameObject wall = CreateObject("wall", new Vector3(0f, 0.75f, 1f));
			wall.AddComponent<BoxCollider>().size = new Vector3(0.8f, 2f, 0.2f);
			Physics.SyncTransforms();

			IInteractable selected = _selector.Select(actor, null, 4f, out string prompt);

			Assert.That(selected, Is.SameAs(visible));
			Assert.That(prompt, Is.EqualTo("visible"));
			Assert.That(blocked.GetComponent<Renderer>().GetPropertyBlockColor(_colorId), Is.EqualTo(Color.clear));
		}

		[Test]
		public void SolidObstaclePreventsFocusThroughWall()
		{
			Transform actor = CreateActor();
			CreateTarget("blocked", new Vector3(0f, 0.75f, 2f));
			GameObject wall = CreateObject("wall", new Vector3(0f, 0.75f, 1f));
			wall.AddComponent<BoxCollider>().size = new Vector3(0.8f, 2f, 0.2f);
			Physics.SyncTransforms();

			Assert.That(_selector.Select(actor, null, 4f, out string prompt), Is.Null);
			Assert.That(prompt, Is.Null);
		}

		private Transform CreateActor()
		{
			return CreateObject("actor", Vector3.zero).transform;
		}

		private InteractionSelectorPlayModeTarget CreateTarget(string prompt, Vector3 position)
		{
			GameObject targetObject = CreateObject(prompt, position);
			targetObject.AddComponent<SphereCollider>().radius = 0.35f;
			InteractionSelectorPlayModeTarget target = targetObject.AddComponent<InteractionSelectorPlayModeTarget>();
			target.Prompt = prompt;
			targetObject.AddComponent<MeshRenderer>().sharedMaterial = _material;
			return target;
		}

		private GameObject CreateObject(string name, Vector3 position)
		{
			var item = new GameObject(name);
			item.transform.position = position;
			_objects.Add(item);
			return item;
		}
	}

	internal static class InteractionSelectorTestRendererExtensions
	{
		public static Color GetPropertyBlockColor(this Renderer renderer, int colorId)
		{
			var block = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(block);
			return block.HasColor(colorId) ? block.GetColor(colorId) : Color.clear;
		}
	}
}