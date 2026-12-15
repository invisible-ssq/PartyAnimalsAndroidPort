using UnityEngine;

public class DisableColliderOnClient : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isClient)
		{
			base.gameObject.GetComponent<CapsuleCollider>().isTrigger = true;
		}
	}
}
