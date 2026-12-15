using UnityEngine;

public class TentacleGrabing : MonoBehaviour
{
	public float GrabingForce;

	public float TargetVelocity;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenH"))
		{
			TargetVelocity = Vector3.Magnitude(GetComponent<Rigidbody>().velocity);
			if (TargetVelocity > 3f)
			{
				TargetVelocity = 3f;
			}
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(base.transform.position - other.transform.position) * GrabingForce * TargetVelocity, ForceMode.Acceleration);
		}
	}
}
