using UnityEngine;

public class ObjWaterFlowForce : MonoBehaviour
{
	public Rigidbody rb;

	public Vector3 waterFlowForce = new Vector3(0f, 0f, 0f);

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & (other.GetComponent<Rigidbody>() != null) & !other.name.StartsWith("GreenChest"))
		{
			rb = other.GetComponent<Rigidbody>();
			rb.AddForce(waterFlowForce, ForceMode.Impulse);
		}
	}
}
