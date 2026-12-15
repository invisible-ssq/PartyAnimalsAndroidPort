using UnityEngine;

public class PubBuff : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("Green") && !other.name.StartsWith("Mug"))
		{
		}
	}
}
