using UnityEngine;

public class DrawSphereAtPos : MonoBehaviour
{
	public float Radius = 0.06f;

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, Radius);
	}
}
