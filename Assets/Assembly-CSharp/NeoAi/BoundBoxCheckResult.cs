using UnityEngine;

namespace NeoAi;

public class BoundBoxCheckResult
{
	public Transform trans;

	public float distance = 0f;

	public Vector3 direction;

	public bool isInSide = false;

	protected Bounds bound = default(Bounds);

	public BoundBoxCheckResult()
	{
	}

	public BoundBoxCheckResult(Transform checkerTrans, Vector3 pos)
	{
		Init(checkerTrans, pos);
	}

	public void Init(Transform checkerTrans, Vector3 pos)
	{
		bound.center = Vector3.zero;
		bound.size = checkerTrans.lossyScale;
		Vector3 vector = Matrix4x4.TRS(checkerTrans.position, checkerTrans.rotation, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
		Vector3 vector2 = bound.ClosestPoint(vector);
		Vector3 vector3 = vector2 - vector;
		direction = (checkerTrans.localToWorldMatrix * new Vector4(vector3.normalized.x, vector3.normalized.y, vector3.normalized.z, 0f)).normalized;
		isInSide = bound.Contains(vector);
		distance = vector3.magnitude;
		trans = checkerTrans;
	}

	public void Init(Vector3 bound_pos, Quaternion bound_rot, Vector3 bound_scale, Vector3 pos)
	{
		bound.center = Vector3.zero;
		bound.size = bound_scale;
		Vector3 vector = Matrix4x4.TRS(bound_pos, bound_rot, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
		Vector3 vector2 = bound.ClosestPoint(vector);
		Vector3 vector3 = vector2 - vector;
		direction = (Matrix4x4.TRS(bound_pos, bound_rot, bound_scale) * new Vector4(vector3.normalized.x, vector3.normalized.y, vector3.normalized.z, 0f)).normalized;
		isInSide = bound.Contains(vector);
		distance = vector3.magnitude;
	}
}
