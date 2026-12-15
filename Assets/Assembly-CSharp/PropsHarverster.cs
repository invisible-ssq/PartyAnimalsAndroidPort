using UnityEngine;

public class PropsHarverster : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Barrel"))
		{
			if (BoltNetwork.isRunning)
			{
				BoltNetwork.Destroy(other.gameObject);
			}
			else
			{
				Object.Destroy(other.gameObject);
			}
		}
	}
}
