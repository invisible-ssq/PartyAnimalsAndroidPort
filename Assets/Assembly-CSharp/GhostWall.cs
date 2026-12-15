using UnityEngine;

public class GhostWall : MonoBehaviour
{
	public Material GhostHit;

	public Material Default;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("Ghost0"))
		{
			GetComponent<MeshRenderer>().material = GhostHit;
			GetComponentInChildren<Light>().enabled = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("Ghost0"))
		{
			GetComponent<MeshRenderer>().material = Default;
			GetComponentInChildren<Light>().enabled = false;
		}
	}
}
