using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public class SafeZoneHint : MonoBehaviour
{
	public delegate Vector3 ActionForPosition(Vector3 v);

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

	private void OnDrawGizmos()
	{
		Draw.Gizmos.CircleXZ(base.transform.position, 0.3f, Color.yellow);
		if ((base.transform.position - Position).magnitude > 0.5f)
		{
			Draw.Gizmos.CircleXZ(Position, 0.3f, Color.red);
		}
	}
}
