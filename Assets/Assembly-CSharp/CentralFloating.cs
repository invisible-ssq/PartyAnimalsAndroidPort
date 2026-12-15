using UnityEngine;

public class CentralFloating : MonoBehaviour
{
	public float InitialHeight = 21f;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Energy"))
		{
			other.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * (InitialHeight - other.gameObject.transform.position.y), ForceMode.Acceleration);
		}
	}
}
