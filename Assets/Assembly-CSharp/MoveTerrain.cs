using UnityEngine;

public class MoveTerrain : MonoBehaviour
{
	public float speed;

	private void Update()
	{
		base.transform.position -= new Vector3(speed, 0f, 0f);
		if (base.transform.position.x < -50000f)
		{
			base.transform.position = new Vector3(50000f, base.transform.position.y, 0f);
		}
	}
}
