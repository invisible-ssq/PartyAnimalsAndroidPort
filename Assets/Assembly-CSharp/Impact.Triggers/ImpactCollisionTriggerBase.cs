using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

public abstract class ImpactCollisionTriggerBase : ImpactTriggerBase
{
	protected override void buildInteractionData(IImpactObject target, ImpactCollisionWrapper collision, ImpactContactPoint contactPoint, VelocityData myVelocityData, VelocityData otherVelocityData, ImpactTagMask? tagMask, float CompositionValue, Rigidbody body)
	{
		Vector3 velocity = otherVelocityData.TotalPointVelocity - myVelocityData.TotalPointVelocity;
		InteractionData interactionData = default(InteractionData);
		interactionData.TagMask = tagMask;
		interactionData.Point = contactPoint.Point;
		interactionData.Normal = contactPoint.Normal;
		interactionData.Velocity = velocity;
		interactionData.InteractionType = 0;
		interactionData.ThisObject = contactPoint.ThisObject;
		interactionData.OtherObject = contactPoint.OtherObject;
		interactionData.CompositionValue = CompositionValue;
		interactionData.MyRigidbody = body;
		InteractionData interactionData2 = interactionData;
		ImpactManagerInstance.ProcessInteraction(interactionData2, target);
	}
}
