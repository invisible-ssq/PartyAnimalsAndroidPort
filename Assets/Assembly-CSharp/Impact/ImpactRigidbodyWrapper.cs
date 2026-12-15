using UnityEngine;

namespace Impact;

public class ImpactRigidbodyWrapper
{
	public PhysicsType PhysicsType { get; private set; }

	public Rigidbody Rigidbody3D { get; private set; }

	public Rigidbody2D Rigidbody2D { get; private set; }

	public Vector3 Velocity { get; private set; }

	public Vector3 AngularVelocity { get; private set; }

	public Vector3 WorldCenterOfMass { get; private set; }

	public ImpactRigidbodyWrapper(GameObject gameObject)
	{
		Rigidbody componentInParent = gameObject.GetComponentInParent<Rigidbody>();
		if (componentInParent != null)
		{
			Rigidbody3D = componentInParent;
			PhysicsType = PhysicsType.Physics3D;
			return;
		}
		Rigidbody2D componentInParent2 = gameObject.GetComponentInParent<Rigidbody2D>();
		if (componentInParent2 != null)
		{
			Rigidbody2D = componentInParent2;
			PhysicsType = PhysicsType.Physics2D;
		}
	}

	public ImpactRigidbodyWrapper(Rigidbody rigidbody3D)
	{
		Rigidbody3D = rigidbody3D;
		PhysicsType = PhysicsType.Physics3D;
	}

	public ImpactRigidbodyWrapper(Rigidbody2D rigidbody2D)
	{
		Rigidbody2D = rigidbody2D;
		PhysicsType = PhysicsType.Physics2D;
	}

	public void FixedUpdate()
	{
		if (PhysicsType == PhysicsType.Physics3D)
		{
			WorldCenterOfMass = Rigidbody3D.worldCenterOfMass;
			Velocity = Rigidbody3D.velocity;
			AngularVelocity = Rigidbody3D.angularVelocity;
		}
		else
		{
			WorldCenterOfMass = Rigidbody2D.worldCenterOfMass;
			Velocity = Rigidbody2D.velocity;
			AngularVelocity = new Vector3(0f, 0f, Rigidbody2D.angularVelocity);
		}
	}
}
