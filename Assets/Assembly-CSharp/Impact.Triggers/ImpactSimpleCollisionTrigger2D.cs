using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/2D Collision Triggers/Impact Simple Collision Trigger 2D", 0)]
public class ImpactSimpleCollisionTrigger2D : ImpactTriggerBase
{
	private void OnCollisionEnter2D()
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			InteractionData interactionData = default(InteractionData);
			interactionData.InteractionType = 3;
			interactionData.Point = base.transform.position;
			InteractionData interactionData2 = interactionData;
			ImpactManagerInstance.ProcessInteraction(interactionData2, base.MainTarget);
		}
	}
}
