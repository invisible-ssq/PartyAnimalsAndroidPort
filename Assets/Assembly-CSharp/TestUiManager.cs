using System.Collections.Generic;
using UnityEngine;

public class TestUiManager : MonoBehaviour
{
	public static readonly List<CustomBehaviour> s_AllCustomBehaviour = new List<CustomBehaviour>();

	private void FixedUpdate()
	{
		foreach (CustomBehaviour item in s_AllCustomBehaviour)
		{
			item.CustomFixedUpdate();
		}
		Physics.Simulate(0.01f);
		foreach (CustomBehaviour item2 in s_AllCustomBehaviour)
		{
			item2.CustomFixedUpdate();
		}
		Physics.Simulate(0.01f);
		SingletonMonoBehaviour<MotionSmootherManager>.singleton.FixedUpdateLogic();
	}
}
