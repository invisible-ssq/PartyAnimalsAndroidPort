using NeoAi;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace Pathfinding;

public class ThrowObjHint : MonoBehaviour, IThrowObjContext
{
	public delegate Vector3 ActionForPosition(Vector3 v);

	public Zone zone;

	public ActionForPosition actionForPosition = null;

	public Vector3 throwDirecetion = Vector3.one;

	public float throwGap = 2f;

	protected BoundBoxCheckResult m_Checker = new BoundBoxCheckResult();

	protected PathUtilities.Plane m_Plane;

	[SerializeField]
	protected Transform PlaneCenter;

	public bool isThrowValid(Vector3 pos, Vector3 dir, float mass = 0f)
	{
		if (Vector3.Dot(dir.normalized, throwDirecetion) < 0.5f)
		{
			return false;
		}
		m_Checker.Init(base.transform, pos);
		if (!m_Checker.isInSide)
		{
			return false;
		}
		Vector3 vector = m_Plane.Project(pos);
		if ((vector - pos).magnitude < throwGap - mass)
		{
			return false;
		}
		return true;
	}

	public bool isNeedRetry(Vector3 pos, Vector3 dir, float mass = 0f)
	{
		Vector3 vector = m_Plane.Project(pos);
		if ((vector - pos).magnitude < throwGap - mass)
		{
			return true;
		}
		return false;
	}

	private void Start()
	{
		throwDirecetion = throwDirecetion.normalized;
		m_Plane = new PathUtilities.Plane(PlaneCenter.position, throwDirecetion);
	}

	private void OnDrawGizmos()
	{
		ForGizmo(PlaneCenter.position, throwDirecetion);
	}

	private static void ForGizmo(Vector3 pos, Vector3 direction, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
	{
		Gizmos.DrawRay(pos, direction);
		Vector3 vector = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Vector3 vector2 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Gizmos.DrawRay(pos + direction, vector * arrowHeadLength);
		Gizmos.DrawRay(pos + direction, vector2 * arrowHeadLength);
	}

	Vector3 IThrowObjContext.GetThrowPosition()
	{
		if (actionForPosition != null)
		{
			return actionForPosition(base.transform.position);
		}
		return base.transform.position;
	}

	Vector3 IThrowObjContext.GetThrowDirection()
	{
		return throwDirecetion;
	}

	void IThrowObjContext.GetThrowBoundResult(Vector3 pos, ref bool inside, ref float dis)
	{
		m_Checker.Init(base.transform, pos);
		inside = m_Checker.isInSide;
		dis = m_Checker.distance;
	}

	float IThrowObjContext.GetThrowGap()
	{
		return throwGap;
	}
}
