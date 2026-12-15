using UnityEngine;

namespace Impact.Triggers;

[AddComponentMenu("Impact/2D Collision Triggers/Impact Slide and Roll Trigger 2D", 0)]
public class ImpactSlideAndRollTrigger2D : ImpactSlideAndRollTriggerBase
{
	private void OnCollisionStay2D(Collision2D collision)
	{
		if (base.Enabled && (base.HighPriority || !ImpactManagerInstance.HasReachedPhysicsInteractionsLimit()))
		{
			ImpactCollisionWrapper collision2 = new ImpactCollisionWrapper(collision);
			processCollision(collision2);
		}
	}
}
