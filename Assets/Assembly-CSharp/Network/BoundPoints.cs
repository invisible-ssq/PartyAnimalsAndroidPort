using UnityEngine;

namespace Network;

public struct BoundPoints
{
	public Vector3[] points;

	public BoundPoints(Bounds bounds, Transform transform)
	{
		points = new Vector3[8];
		Vector3 extents = bounds.extents;
		points[0] = transform.InverseTransformPoint(bounds.center + new Vector3(0f - extents.x, 0f - extents.y, 0f - extents.z));
		points[1] = transform.InverseTransformPoint(bounds.center + new Vector3(0f - extents.x, 0f - extents.y, extents.z));
		points[2] = transform.InverseTransformPoint(bounds.center + new Vector3(0f - extents.x, extents.y, 0f - extents.z));
		points[3] = transform.InverseTransformPoint(bounds.center + new Vector3(0f - extents.x, extents.y, extents.z));
		points[4] = transform.InverseTransformPoint(bounds.center + new Vector3(extents.x, 0f - extents.y, 0f - extents.z));
		points[5] = transform.InverseTransformPoint(bounds.center + new Vector3(extents.x, 0f - extents.y, extents.z));
		points[6] = transform.InverseTransformPoint(bounds.center + new Vector3(extents.x, extents.y, 0f - extents.z));
		points[7] = transform.InverseTransformPoint(bounds.center + new Vector3(extents.x, extents.y, extents.z));
	}
}
