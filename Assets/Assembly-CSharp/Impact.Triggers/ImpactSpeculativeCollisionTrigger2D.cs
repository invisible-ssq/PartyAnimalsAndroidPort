using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/2D Collision Triggers/Impact Speculative Collision Trigger 2D", 0)]
public class ImpactSpeculativeCollisionTrigger2D : ImpactSpeculativeCollisionTriggerBase
{
	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processSpeculativeCollision(collision2);
		}
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processSpeculativeCollision(collision2);
		}
	}
}
