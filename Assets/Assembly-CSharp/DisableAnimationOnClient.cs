using UnityEngine;

public class DisableAnimationOnClient : MonoBehaviour
{
	private void Start()
	{
		if (BoltNetwork.isClient)
		{
			Object.Destroy(GetComponent<Animation>());
		}
	}
}
