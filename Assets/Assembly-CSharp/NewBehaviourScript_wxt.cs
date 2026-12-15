using NeoAi;
using UnityEngine;

public class NewBehaviourScript_wxt : MonoBehaviour
{
	private void Start()
	{
		AiMainFacade component = GetComponent<AiMainFacade>();
		component.CtrlType = AiMainFacade.AiCtrlType.HostedCtrl;
	}

	private void Update()
	{
	}
}
