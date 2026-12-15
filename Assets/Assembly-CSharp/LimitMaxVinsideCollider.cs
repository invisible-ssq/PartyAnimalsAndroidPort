using UnityEngine;

public class LimitMaxVinsideCollider : MonoBehaviour
{
	private void Start()
	{
		if (GetComponent<Rigidbody>() != null)
		{
			GetComponent<Rigidbody>().maxDepenetrationVelocity = 4f;
		}
	}
}
