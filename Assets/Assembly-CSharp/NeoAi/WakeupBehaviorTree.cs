using System;
using BehaviorDesigner.Runtime;
using UnityEngine;

namespace NeoAi;

public class WakeupBehaviorTree : MonoBehaviour
{
	private void Awake()
	{
		SceneContextWrapper componentInChildren = GetComponentInChildren<SceneContextWrapper>();
		if (componentInChildren != null)
		{
			componentInChildren.onSceneContextAssigned = (Action)Delegate.Combine(componentInChildren.onSceneContextAssigned, new Action(OnSceneInit));
		}
	}

	private void OnSceneInit()
	{
		GetComponent<BehaviorDesigner.Runtime.BehaviorTree>().enabled = true;
	}
}
