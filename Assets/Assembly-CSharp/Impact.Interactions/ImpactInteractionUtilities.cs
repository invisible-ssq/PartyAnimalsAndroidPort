using UnityEngine;

namespace Impact.Interactions;

public static class ImpactInteractionUtilities
{
	public static float GetCollisionIntensity<T>(T interactionData, float collisionNormalInfluence) where T : IInteractionData
	{
		float num = 0f;
		float magnitude = interactionData.Velocity.magnitude;
		if (interactionData.Normal.sqrMagnitude == 0f)
		{
			num = 1f;
		}
		else
		{
			Vector3 lhs = ((magnitude == 0f) ? Vector3.zero : (interactionData.Velocity / magnitude));
			num = ((interactionData.InteractionType != 0) ? (1f - Mathf.Abs(Vector3.Dot(lhs, interactionData.Normal))) : Mathf.Abs(Vector3.Dot(lhs, interactionData.Normal)));
		}
		return (num + (1f - num) * (1f - collisionNormalInfluence)) * magnitude;
	}

	public static bool GetKeyAndValidate<T>(T interactionData, ImpactInteractionBase interaction, out long key) where T : IInteractionData
	{
		key = 0L;
		if (interactionData.InteractionType != 0)
		{
			key = interactionData.GetKey() + interaction.GetInstanceID();
			if (ImpactManagerInstance.HasReachedContinuousInteractionLimit())
			{
				return false;
			}
		}
		return true;
	}
}
