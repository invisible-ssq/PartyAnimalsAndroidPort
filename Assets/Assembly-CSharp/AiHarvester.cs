using Character;
using NeoAi;
using UnityEngine;

public class AiHarvester : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character"))
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			if (component.gamerInfo.aiCtrlType == AiMainFacade.AiCtrlType.HostedAi)
			{
				component.InstantKill();
			}
		}
	}
}
