using System.Collections.Generic;
using UnityEngine;

public class ComponentsDestroyOnServer : MonoBehaviour
{
	public List<Component> Targets;

	private void Awake()
	{
		if (Targets == null || Targets.Count == 0)
		{
			Debug.LogErrorFormat("No target of ComponentsDestroyOnServer is set on {0}", base.name);
		}
		else
		{
			if (!BoltNetwork.isServer)
			{
				return;
			}
			foreach (Component target in Targets)
			{
				Object.Destroy(target);
			}
		}
	}
}
