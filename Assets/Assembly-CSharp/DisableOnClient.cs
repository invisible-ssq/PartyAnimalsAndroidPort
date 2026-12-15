using UnityEngine;

public class DisableOnClient : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isClient)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
