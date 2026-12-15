using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/2D Collision Triggers/Impact Collision Trigger 2D", 0)]
public class ImpactCollisionTrigger2D : ImpactCollisionTriggerBase
{
	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processCollision(collision2);
		}
	}
}
