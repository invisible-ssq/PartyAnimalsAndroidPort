using UnityEngine;

namespace Impact.Utility;

public static class PhysicsUtilities
{
	public static Vector3 CalculateTangentialVelocity(Vector3 point, Vector3 angularVelocity, Vector3 centerOfRotation)
	{
		Vector3 lhs = new Vector3(angularVelocity.x, angularVelocity.y, angularVelocity.z);
		Vector3 rhs = point - centerOfRotation;
		Vector3 vector = Vector3.Cross(lhs, rhs).normalized * lhs.magnitude;
		return vector * Vector3.Distance(point, centerOfRotation);
	}
}
