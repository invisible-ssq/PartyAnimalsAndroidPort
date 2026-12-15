using UnityEngine;

namespace Suyi;

public class HeavyLight : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.ToLower().Contains("main") || other.name.ToLower().Contains("sub"))
		{
			other.GetComponent<IlluminationNode>().SetState(1);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.ToLower().Contains("main") || other.name.ToLower().Contains("sub"))
		{
			other.GetComponent<IlluminationNode>().SetState(0);
		}
	}
}
