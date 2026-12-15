using UnityEngine;

namespace Pathfinding;

public class BarrierHint : MonoBehaviour
{
	public delegate Vector3 ActionForPosition(Vector3 v);

	public Vector3 hintDirection = Vector3.one;

	public ActionForPosition actionForPosition = null;

	public Vector3 Position
	{
		get
		{
			if (actionForPosition != null)
			{
				return actionForPosition(base.transform.position);
			}
			return base.transform.position;
		}
	}

	public Vector3 LocalPosition => base.transform.position;

	private void Start()
	{
		hintDirection = hintDirection.normalized;
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		ForGizmo(base.transform.position, hintDirection);
	}

	private static void ForGizmo(Vector3 pos, Vector3 direction, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
	{
		Gizmos.DrawRay(pos, direction);
		Vector3 vector = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Vector3 vector2 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Gizmos.DrawRay(pos + direction, vector * arrowHeadLength);
		Gizmos.DrawRay(pos + direction, vector2 * arrowHeadLength);
	}
}
