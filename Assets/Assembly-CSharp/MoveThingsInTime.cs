using UnityEngine;

public class MoveThingsInTime : MonoBehaviour
{
	public float Time;

	public GameObject cy1;

	public float Des_X;

	public float Des_Y;

	public float Des_Z;

	private void AmazingTransform()
	{
		Vector3 position = cy1.transform.position;
		position.x = Des_X;
		position.y = Des_Y;
		position.z = Des_Z;
		GetComponent<Transform>().position = position;
	}

	public void Awake()
	{
		Invoke("AmazingTransform", Time);
	}
}
