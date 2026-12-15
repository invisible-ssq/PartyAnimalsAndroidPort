using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/3D Collision Triggers/Impact Speculative Collision Trigger 3D", 0)]
public class ImpactSpeculativeCollisionTrigger3D : ImpactSpeculativeCollisionTriggerBase
{
	private void OnCollisionEnter(Collision collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processSpeculativeCollision(collision2);
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processSpeculativeCollision(collision2);
		}
	}
}
