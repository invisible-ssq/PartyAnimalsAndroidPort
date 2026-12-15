using UnityEngine;

namespace Pathfinding;

public class NeoPathHeightUtil : MonoBehaviour
{
	protected virtual void Update()
	{
	}

	protected virtual void OnDrawGizmos()
	{
		if (!(AstarPath.active == null) && AstarPath.active.data != null)
		{
			RecastGraph recastGraph = AstarPath.active.data.recastGraph;
			Gizmos.color = Color.black;
			if (recastGraph != null && recastGraph.heightField != null)
			{
				float y = recastGraph.heightField.Height(base.transform.position);
				Gizmos.DrawSphere(new Vector3(base.transform.position.x, y, base.transform.position.z), 0.5f);
			}
		}
	}
}
