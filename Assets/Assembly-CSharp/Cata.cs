using UnityEngine;

public class Cata : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("Switch") && base.name.StartsWith("TriggerO"))
		{
			SingletonMonoBehaviour<MoveDirtyBall>.singleton.AmazingTransform();
		}
		if (other.name.StartsWith("Switch") && base.name.StartsWith("TriggerB"))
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
