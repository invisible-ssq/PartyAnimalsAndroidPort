using UnityEngine;

[ExecuteInEditMode]
public class MatrixTest : MonoBehaviour
{
	public Transform hoster;

	public Vector3 transPoint = Vector3.zero;

	public Bounds bound;

	private void Start()
	{
	}

	private void Update()
	{
		if (!(hoster == null))
		{
			bound = new Bounds(Vector3.zero, base.transform.lossyScale);
			Vector3 point = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one).inverse * new Vector4(hoster.transform.position.x, hoster.transform.position.y, hoster.transform.position.z, 1f);
			if (bound.Contains(point))
			{
				Debug.Log("inside 0 !!!!!!!!!!!!!!!!!!!!!");
			}
		}
	}

	private void OnDrawGizmos()
	{
		Vector3[] array = new Vector3[4]
		{
			bound.center + new Vector3(bound.size.x, bound.size.y, bound.size.z) * 0.5f,
			bound.center + new Vector3(bound.size.x, -1f * bound.size.y, bound.size.z) * 0.5f,
			bound.center + new Vector3(bound.size.x, -1f * bound.size.y, -1f * bound.size.z) * 0.5f,
			bound.center + new Vector3(bound.size.x, bound.size.y, -1f * bound.size.z) * 0.5f
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 center = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one) * new Vector4(array[i].x, array[i].y, array[i].z, 1f);
			Gizmos.DrawSphere(center, 1f);
		}
		Vector3 center2 = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one).inverse * new Vector4(base.transform.position.x, base.transform.position.y, base.transform.position.z, 1f);
		Gizmos.DrawSphere(center2, 1f);
	}
}
