using UnityEngine;

namespace Impact;

public struct ImpactContactPoint
{
	public Vector3 Point { get; set; }

	public Vector3 Normal { get; set; }

	public GameObject ThisObject { get; set; }

	public GameObject OtherObject { get; set; }

	public PhysicsType PhysicsType { get; private set; }

	public int ThisPhysicsMaterialID { get; private set; }

	public int OtherPhysicsMaterialID { get; private set; }

	public ImpactContactPoint(ImpactContactPoint original)
	{
		Point = original.Point;
		Normal = original.Normal;
		ThisObject = original.ThisObject;
		OtherObject = original.OtherObject;
		PhysicsType = PhysicsType.Physics3D;
		ThisPhysicsMaterialID = original.ThisPhysicsMaterialID;
		OtherPhysicsMaterialID = original.OtherPhysicsMaterialID;
	}

	public ImpactContactPoint(ContactPoint contact3D)
	{
		Point = contact3D.point;
		Normal = contact3D.normal;
		ThisObject = contact3D.thisCollider.gameObject;
		OtherObject = contact3D.otherCollider.gameObject;
		PhysicsType = PhysicsType.Physics3D;
		ThisPhysicsMaterialID = 0;
		OtherPhysicsMaterialID = 0;
		if (contact3D.thisCollider.sharedMaterial != null)
		{
			ThisPhysicsMaterialID = contact3D.thisCollider.sharedMaterial.GetInstanceID();
		}
		if (contact3D.otherCollider.sharedMaterial != null)
		{
			OtherPhysicsMaterialID = contact3D.otherCollider.sharedMaterial.GetInstanceID();
		}
	}

	public ImpactContactPoint(ContactPoint2D contact2D)
	{
		Point = contact2D.point;
		Normal = contact2D.normal;
		ThisObject = contact2D.otherCollider.gameObject;
		OtherObject = contact2D.collider.gameObject;
		PhysicsType = PhysicsType.Physics2D;
		ThisPhysicsMaterialID = 0;
		OtherPhysicsMaterialID = 0;
		if (contact2D.otherCollider.sharedMaterial != null)
		{
			ThisPhysicsMaterialID = contact2D.otherCollider.sharedMaterial.GetInstanceID();
		}
		if (contact2D.otherCollider.sharedMaterial != null)
		{
			OtherPhysicsMaterialID = contact2D.collider.sharedMaterial.GetInstanceID();
		}
	}
}
