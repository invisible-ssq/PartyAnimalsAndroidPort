using UnityEngine;

public class Abzar_Fan_Force : MonoBehaviour
{
	public float windForce = 1500f;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			other.GetComponent<Rigidbody>().AddForce(new Vector3(0f, windForce, 0f), ForceMode.Force);
			Debug.Log(other);
		}
	}
}
