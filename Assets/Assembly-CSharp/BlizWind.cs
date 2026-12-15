using UnityEngine;

public class BlizWind : MonoBehaviour
{
	public float WindIntensity;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenChest"))
		{
			other.GetComponent<Rigidbody>().AddForce(base.transform.forward * WindIntensity, ForceMode.Force);
		}
	}
}
