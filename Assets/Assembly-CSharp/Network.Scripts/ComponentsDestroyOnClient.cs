using System.Collections.Generic;
using UnityEngine;

namespace Network.Scripts;

public class ComponentsDestroyOnClient : MonoBehaviour
{
	public List<Component> targets;

	private void Awake()
	{
		if (targets == null || targets.Count == 0)
		{
			Debug.LogErrorFormat("No target of ComponentDisableOnClient is set on {0}", base.name);
		}
		else
		{
			if (!BoltNetwork.isClient)
			{
				return;
			}
			foreach (Component target in targets)
			{
				Object.Destroy(target);
			}
		}
	}
}
