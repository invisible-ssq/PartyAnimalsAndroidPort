using UnityEngine;

public class PushBack : MonoBehaviour
{
	public Vector3 Push;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Platform"))
		{
			other.GetComponent<Rigidbody>().AddForce(Push);
		}
	}
}
