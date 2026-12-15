using System.Collections.Generic;
using Impact.Utility;
using UnityEngine;

namespace Impact.Objects;

[AddComponentMenu("Impact/Impact Object Rigidbody", 0)]
public class ImpactObjectRigidbody : ImpactObjectSingleMaterial
{
	public Dictionary<string, float> paramsDic = new Dictionary<string, float>();

	public bool isEquiped;

	public bool isWeapon;

	public ImpactRigidbodyWrapper Rigidbody { get; set; }

	protected override void Awake()
	{
		base.Awake();
		Rigidbody = new ImpactRigidbodyWrapper(base.gameObject);
	}

	private void FixedUpdate()
	{
		Rigidbody.FixedUpdate();
	}

	public override VelocityData GetVelocityDataAtPoint(Vector3 contactPoint)
	{
		VelocityData result = default(VelocityData);
		result.LinearVelocity = Rigidbody.Velocity;
		result.TangentialVelocity = PhysicsUtilities.CalculateTangentialVelocity(contactPoint, Rigidbody.AngularVelocity, Rigidbody.WorldCenterOfMass);
		return result;
	}

	public override Vector3 GetContactPointRelativePosition(Vector3 point)
	{
		return Quaternion.Inverse(base.transform.rotation) * (point - Rigidbody.WorldCenterOfMass);
	}
}
