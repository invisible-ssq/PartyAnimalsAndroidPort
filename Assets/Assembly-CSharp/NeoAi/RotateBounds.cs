using UnityEngine;

namespace NeoAi;

public struct RotateBounds
{
	public Vector3 position;

	public Vector3 scale;

	public Quaternion rotate;

	public float MaxExtend => Mathf.Max(scale.x / 2f, Mathf.Max(scale.y / 2f, scale.z / 2f));
}
