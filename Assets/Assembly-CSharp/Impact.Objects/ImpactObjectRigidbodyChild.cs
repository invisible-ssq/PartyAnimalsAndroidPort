using UnityEngine;

namespace Impact.Objects;

[AddComponentMenu("Impact/Impact Object Rigidbody Child", 0)]
public class ImpactObjectRigidbodyChild : ImpactObjectSingleMaterial
{
	private ImpactObjectRigidbody parent;

	protected override void Awake()
	{
		base.Awake();
		parent = GetComponentInParent<ImpactObjectRigidbody>();
	}

	public override VelocityData GetVelocityDataAtPoint(Vector3 contactPoint)
	{
		return parent.GetVelocityDataAtPoint(contactPoint);
	}

	public override Vector3 GetContactPointRelativePosition(Vector3 point)
	{
		return parent.GetContactPointRelativePosition(point);
	}
}
