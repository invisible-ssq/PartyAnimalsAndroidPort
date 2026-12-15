using UnityEngine;

namespace Impact;

public struct VelocityData
{
	public Vector3 LinearVelocity;

	public Vector3 TangentialVelocity;

	public Vector3 TotalPointVelocity => LinearVelocity + TangentialVelocity;

	public VelocityData(Vector3 linearVelocity, Vector3 tangentialVelocity)
	{
		LinearVelocity = linearVelocity;
		TangentialVelocity = tangentialVelocity;
	}

	public override string ToString()
	{
		return string.Concat("[Linear Velocity=", LinearVelocity, "] [TangentialVelocity=", TangentialVelocity, "] [Total=", TotalPointVelocity, "]");
	}
}
