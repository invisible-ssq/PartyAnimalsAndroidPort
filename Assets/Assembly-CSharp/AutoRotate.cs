using UnityEngine;

public class AutoRotate : MonoBehaviour
{
	public float speed = -10f;

	private void Update()
	{
		base.transform.Rotate(new Vector3(0f, 0f, 1f), speed);
	}
}
