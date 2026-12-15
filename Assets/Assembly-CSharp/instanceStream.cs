using UnityEngine;

[ExecuteInEditMode]
public class instanceStream : MonoBehaviour
{
	public Vector3[] _vertices;

	public Color[] _colors;

	private Mesh tmpMesh;

	private void Start()
	{
		Apply();
	}

	public void rebuildForTerrain()
	{
		GetComponent<MeshFilter>().sharedMesh.colors = _colors;
	}

	public void Apply()
	{
		if (tmpMesh == null)
		{
			tmpMesh = new Mesh();
		}
		tmpMesh.vertices = _vertices;
		tmpMesh.colors = _colors;
		GetComponent<MeshRenderer>().additionalVertexStreams = tmpMesh;
	}
}
