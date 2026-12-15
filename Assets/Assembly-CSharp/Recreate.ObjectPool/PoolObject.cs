using UnityEngine;

namespace Recreate.ObjectPool;

public class PoolObject : MonoBehaviour
{
	public string poolTag;

	public string category;

	public virtual bool IsRecyclable()
	{
		return true;
	}

	public virtual void OnBeforeReuse()
	{
	}

	public virtual void OnBeforeRecycleActive()
	{
	}

	public virtual void OnBeforeRecycle()
	{
	}

	protected bool PositionApproximately(Vector3 p1, Vector3 p2)
	{
		return Mathf.Abs(p1.x - p2.x) < 0.01f && Mathf.Abs(p1.y - p2.y) < 0.01f && Mathf.Abs(p1.z - p2.z) < 0.01f;
	}

	protected bool RotationApproximately(Quaternion r1, Quaternion r2)
	{
		return Mathf.Abs(r1.x - r2.x) < 0.01f && Mathf.Abs(r1.y - r2.y) < 0.01f && Mathf.Abs(r1.z - r2.z) < 0.01f && Mathf.Abs(r1.w - r2.w) < 0.01f;
	}
}
