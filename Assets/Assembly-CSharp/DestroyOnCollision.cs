using UnityEngine;

public class DestroyOnCollision : MonoBehaviour
{
	private void Start()
	{
		if (!BoltNetwork.isServer)
		{
			Object.Destroy(this);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.impulse.magnitude > 150f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
