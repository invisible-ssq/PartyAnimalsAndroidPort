using Character;
using UnityEngine;

public class TargetFollower : MonoBehaviour
{
	public float followSpeed = 0.04f;

	public GameObject target;

	public Vector3 posOffset;

	public MainController ThisChara;

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null && target == null && other.name.StartsWith("GreenHip"))
		{
			ThisChara = other.GetComponentInParent<MainController>();
			ThisChara.SetInvincible(InvincibleState.ForceInvincible, isInvincible: true);
			target = other.gameObject;
		}
	}

	private void FixedUpdate()
	{
		if (target != null)
		{
			Vector3 vector = target.gameObject.transform.position + posOffset;
			Vector3 position = base.transform.position;
			Vector3 currentVelocity = Vector3.zero;
			Vector3 position2 = Vector3.SmoothDamp(position, vector, ref currentVelocity, followSpeed);
			base.transform.position = position2;
		}
	}
}
