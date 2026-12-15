using UnityEngine;

public class TestCata2 : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenHip"))
		{
			SingletonMonoBehaviour<MoveDirtyBallB>.singleton.AmazingTransform();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.name.StartsWith("GreenHip") && !other.name.StartsWith("CannonBall"))
		{
		}
	}
}
