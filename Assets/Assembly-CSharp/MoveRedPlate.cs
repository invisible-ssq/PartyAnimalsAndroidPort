using UnityEngine;

public class MoveRedPlate : MonoBehaviour
{
	public float Time;

	public GameObject cy1;

	private void AmazingTransform()
	{
		Vector3 position = cy1.transform.position;
		position.x = 38f;
		position.y = 13f;
		position.z = -25f;
		GetComponent<Transform>().position = position;
	}

	public void Awake()
	{
		Invoke("AmazingTransform", Time);
	}
}
