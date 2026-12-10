using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastEmber.Tests.EditMode
{
	public sealed class HumanAnimatorTests
	{
		private const string ControllerPath = "Assets/_Project/Art/Animations/Human/AC_Human.controller";

		[Test]
		public void ControllerMapsLocomotionAndOneShotActionsToAuthoredClips()
		{
			AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
			Assert.That(controller, Is.Not.Null);

			AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
			AnimatorState[] states = stateMachine.states.Select(child => child.state).ToArray();
			AnimatorState locomotion = states.Single(state => state.name == "Locomotion");
			AnimatorState[] actions = states.Where(state => state.name != "Locomotion").ToArray();
			Assert.That(locomotion.motion, Is.InstanceOf<BlendTree>());
			CollectionAssert.AreEquivalent(new[] { "Human_Idle", "Human_Walk", "Human_Run" },
				((BlendTree)locomotion.motion).children.Select(child => child.motion.name).ToArray());

			string[] actionNames = { "Gather", "Attack", "Dodge", "Hurt" };
			string[] triggerNames = { "Gather", "Attack", "Dodge", "Hurt" };
			CollectionAssert.AreEquivalent(actionNames, actions.Select(state => state.name).ToArray());
			foreach (string trigger in triggerNames)
			{
				Assert.That(controller.parameters.Single(parameter => parameter.name == trigger).type,
					Is.EqualTo(AnimatorControllerParameterType.Trigger));
				Assert.That(stateMachine.anyStateTransitions.Any(transition =>
					transition.conditions.Any(condition => condition.parameter == trigger)
					&& transition.destinationState.name == trigger), Is.True, $"Missing Any State transition for {trigger}.");
				Assert.That(states.Single(state => state.name == trigger).transitions.Any(transition =>
					transition.hasExitTime && transition.destinationState == locomotion), Is.True,
					$"{trigger} must return to locomotion after its clip.");
			}

			CollectionAssert.AreEquivalent(new[] { "Human_Gather", "Human_Attack", "Human_Dodge", "Human_Hurt" },
				actions.Select(state => state.motion.name).ToArray());
		}
	}
}