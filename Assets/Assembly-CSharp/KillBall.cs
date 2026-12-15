using UnityEngine;

public class KillBall : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("CannonBalloM") || other.name.StartsWith("CannonBallbM"))
		{
			other.GetComponent<Rigidbody>().mass = 99f;
		}
	}
}
