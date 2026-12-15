using UnityEngine;

public class PulseBeam : MonoBehaviour
{
	public float ForceTweak = 20f;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			Rigidbody component = other.GetComponent<Rigidbody>();
			if (component != null)
			{
				Vector3 force = base.transform.up * -1f * ForceTweak;
				component.AddForce(force, ForceMode.Impulse);
			}
		}
	}
}
