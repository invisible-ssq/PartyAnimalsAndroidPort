using UnityEngine;

namespace Impact;

public struct ImpactCollisionWrapper
{
	private Collision source3D;

	private Collision2D source2D;

	public int ContactCount { get; private set; }

	public PhysicsType PhysicsType { get; private set; }

	public ImpactCollisionWrapper(Collision collision3D)
	{
		source3D = collision3D;
		source2D = null;
		ContactCount = collision3D.contactCount;
		PhysicsType = PhysicsType.Physics3D;
	}

	public ImpactCollisionWrapper(Collision2D collision2D)
	{
		source2D = collision2D;
		source3D = null;
		ContactCount = collision2D.contactCount;
		PhysicsType = PhysicsType.Physics2D;
	}

	public ImpactContactPoint GetContact(int index)
	{
		if (PhysicsType == PhysicsType.Physics3D)
		{
			return new ImpactContactPoint(source3D.GetContact(index));
		}
		return new ImpactContactPoint(source2D.GetContact(index));
	}
}
