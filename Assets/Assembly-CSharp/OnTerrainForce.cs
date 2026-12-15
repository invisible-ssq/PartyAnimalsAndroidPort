using Character;
using Replay;
using UnityEngine;

public class OnTerrainForce : MonoBehaviour
{
	public Vector3 force;

	public Vector3 torque;

	private void OnCollisionEnter(Collision collision)
	{
		if ((!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) && collision.collider.name.Contains("Green"))
		{
			MainController componentInParent = collision.collider.GetComponentInParent<MainController>();
			if (componentInParent.healthForDisplay > 0)
			{
				componentInParent.hipRigidbody.AddTorque(torque);
				componentInParent.hipRigidbody.AddForce(force);
				componentInParent.InstantKnockOut();
			}
		}
	}
}
