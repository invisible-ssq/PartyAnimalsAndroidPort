using UnityEngine;

public class ConnectorFollowDoor : MonoBehaviour
{
	private Rigidbody rb;

	public GameObject door;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		if (!(rb == null) && !(door == null))
		{
			rb.MovePosition(new Vector3(rb.transform.position.x, rb.transform.position.y, door.transform.position.z));
		}
	}
}
