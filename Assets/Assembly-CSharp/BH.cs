using Character;
using UnityEngine;

public class BH : MonoBehaviour
{
	public float forcetweak;

	public SphereCollider col;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(base.transform.position - other.transform.position) * forcetweak, ForceMode.Acceleration);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			other.GetComponentInParent<MainController>().ResetPosition(new Vector3(0f, 10f, 0f));
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
