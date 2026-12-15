using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/3D Collision Triggers/Impact Simple Collision Trigger 3D", 0)]
public class ImpactSimpleCollisionTrigger3D : ImpactTriggerBase
{
	private void OnCollisionEnter()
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
