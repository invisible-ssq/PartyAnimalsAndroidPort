using UnityEngine;

public class SetContinuousSpeculativeExceptClient : MonoBehaviour
{
	public Rigidbody myRigidbody;

	private void Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			myRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
		}
	}
}
