using UnityEngine;

public class TestCata : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenHip"))
		{
			SingletonMonoBehaviour<MoveDirtyBall>.singleton.AmazingTransform();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.name.StartsWith("GreenHip") && !other.name.StartsWith("CannonBall"))
		{
		}
	}
}
