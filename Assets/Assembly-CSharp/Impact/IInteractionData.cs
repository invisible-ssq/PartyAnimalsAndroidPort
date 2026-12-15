using UnityEngine;

namespace Impact;

public interface IInteractionData
{
	int InteractionType { get; set; }

	Vector3 Velocity { get; set; }

	Vector3 Point { get; set; }

	Vector3 Normal { get; set; }

	ImpactTagMask? TagMask { get; set; }

	float CompositionValue { get; set; }

	int? PriorityOverride { get; set; }

	GameObject ThisObject { get; set; }

	GameObject OtherObject { get; set; }

	Rigidbody MyRigidbody { get; set; }

	long GetKey();

	IInteractionData Clone();
}
