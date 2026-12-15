using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

public abstract class ImpactSlideAndRollTriggerBase : ImpactTriggerBase
{
	[SerializeField]
	private SlideMode _slideMode;

	[SerializeField]
	private RollMode _rollMode;

	public SlideMode SlideMode
	{
		get
		{
			return _slideMode;
		}
		set
		{
			_slideMode = value;
		}
	}

	public RollMode RollMode
	{
		get
		{
			return _rollMode;
		}
		set
		{
			_rollMode = value;
		}
	}

	protected override void buildInteractionData(IImpactObject target, ImpactCollisionWrapper collision, ImpactContactPoint contactPoint, VelocityData myVelocityData, VelocityData otherVelocityData, ImpactTagMask? tagMask, float compositionValue, Rigidbody body)
	{
		Vector3 velocity = otherVelocityData.TotalPointVelocity - myVelocityData.TotalPointVelocity;
		if (SlideMode != SlideMode.None)
		{
			InteractionData interactionData = default(InteractionData);
			interactionData.TagMask = tagMask;
			interactionData.Point = contactPoint.Point;
			interactionData.Normal = contactPoint.Normal;
			interactionData.Velocity = velocity;
			interactionData.InteractionType = 1;
			interactionData.ThisObject = contactPoint.ThisObject;
			interactionData.OtherObject = contactPoint.OtherObject;
			interactionData.CompositionValue = compositionValue;
			interactionData.MyRigidbody = body;
			InteractionData interactionData2 = interactionData;
			ImpactManagerInstance.ProcessContinuousInteraction(interactionData2, target);
		}
		if (RollMode != RollMode.None)
		{
			float num = 1f - Mathf.Clamp01(velocity.magnitude * 0.1f);
			if (num > 0f)
			{
				Vector3 velocity2 = myVelocityData.TangentialVelocity * num;
				InteractionData interactionData = default(InteractionData);
				interactionData.TagMask = tagMask;
				interactionData.Point = contactPoint.Point;
				interactionData.Normal = contactPoint.Normal;
				interactionData.Velocity = velocity2;
				interactionData.InteractionType = 2;
				interactionData.ThisObject = contactPoint.ThisObject;
				interactionData.OtherObject = contactPoint.OtherObject;
				interactionData.CompositionValue = compositionValue;
				interactionData.MyRigidbody = body;
				InteractionData interactionData3 = interactionData;
				ImpactManagerInstance.ProcessContinuousInteraction(interactionData3, target);
			}
		}
	}
}
