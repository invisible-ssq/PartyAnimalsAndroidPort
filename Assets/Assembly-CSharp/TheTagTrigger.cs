using UnityEngine;

public class TheTagTrigger : MonoBehaviour
{
	public GameObject TaggedPlayer;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenChest"))
		{
			TaggedPlayer = other.gameObject;
		}
	}
}
