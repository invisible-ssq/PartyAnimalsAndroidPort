using UnityEngine;

namespace Impact;

public struct InteractionData : IInteractionData
{
	public const int InteractionTypeCollision = 0;

	public const int InteractionTypeSlide = 1;

	public const int InteractionTypeRoll = 2;

	public const int InteractionTypeSimple = 3;

	public int InteractionType { get; set; }

	public Vector3 Velocity { get; set; }

	public Vector3 Point { get; set; }

	public Vector3 Normal { get; set; }

	public Rigidbody MyRigidbody { get; set; }

	public ImpactTagMask? TagMask { get; set; }

	public float CompositionValue { get; set; }

	public int? PriorityOverride { get; set; }

	public GameObject ThisObject { get; set; }

	public GameObject OtherObject { get; set; }

	public long GetKey()
	{
		long num = 0L;
		if (TagMask.HasValue)
		{
			num = TagMask.Value.Value;
		}
		return InteractionType + ThisObject.GetInstanceID() + OtherObject.GetInstanceID() + num;
	}

	public IInteractionData Clone()
	{
		InteractionData interactionData = default(InteractionData);
		interactionData.InteractionType = InteractionType;
		interactionData.Velocity = Velocity;
		interactionData.Point = Point;
		interactionData.Normal = Normal;
		interactionData.TagMask = TagMask;
		interactionData.CompositionValue = CompositionValue;
		interactionData.PriorityOverride = PriorityOverride;
		interactionData.ThisObject = ThisObject;
		interactionData.OtherObject = OtherObject;
		interactionData.MyRigidbody = MyRigidbody;
		return interactionData;
	}
}
