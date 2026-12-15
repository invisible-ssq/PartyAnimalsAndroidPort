using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class FirecrackerRopeBurn : MonoBehaviour
{
	public LineRenderer line;

	public List<Transform> points;

	public ParticleSystem spark;

	private int defaultSize;

	private void Start()
	{
		defaultSize = line.positionCount;
	}

	public void SetLength(float l)
	{
	}

	private void Update()
	{
		for (int i = 0; i < points.Count; i++)
		{
			if (points[i] == null)
			{
				points.RemoveAt(i);
			}
			else
			{
				line.SetPosition(i, points[i].position);
			}
		}
	}
}
