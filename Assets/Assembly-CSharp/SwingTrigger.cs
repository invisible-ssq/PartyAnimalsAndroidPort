using System.Collections.Generic;
using UnityEngine;

public class SwingTrigger : MonoBehaviour
{
	public List<GameObject> bricks;

	public List<Vector3> oriPositions;

	private void Start()
	{
		for (int i = 0; i < 4; i++)
		{
			oriPositions.Add(bricks[i].GetComponent<Transform>().position);
		}
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("Brick1"))
		{
			other.transform.position = oriPositions[0];
		}
		if (other.name.StartsWith("Brick2"))
		{
			other.transform.position = oriPositions[1];
		}
		if (other.name.StartsWith("Brick3"))
		{
			other.transform.position = oriPositions[2];
		}
		if (other.name.StartsWith("Brick4"))
		{
			other.transform.position = oriPositions[3];
		}
	}
}
