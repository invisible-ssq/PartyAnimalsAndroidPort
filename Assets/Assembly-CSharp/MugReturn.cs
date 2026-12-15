using UnityEngine;

public class MugReturn : MonoBehaviour
{
	private int zPosition;

	private Vector3 Position;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Mug"))
		{
			zPosition = Random.Range(-1, 5);
			Position = new Vector3(-4.09f, 1.39f, zPosition);
			other.GetComponent<Rigidbody>().MovePosition(Position);
		}
	}
}
