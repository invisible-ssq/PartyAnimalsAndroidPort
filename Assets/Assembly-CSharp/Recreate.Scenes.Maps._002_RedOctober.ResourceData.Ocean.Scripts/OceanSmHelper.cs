using Recreate.Scripts.Core.Managers;
using UnityEngine;

namespace Recreate.Scenes.Maps._002_RedOctober.ResourceData.Ocean.Scripts;

public class OceanSmHelper
{
	public float smTime;

	public float smDeltaTime;

	public void MyUpdate()
	{
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion && Time.timeScale == 1f)
		{
			smDeltaTime = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed * Time.deltaTime;
			smTime += smDeltaTime;
			if (smTime > Time.time)
			{
				smTime = Time.time;
			}
		}
		else
		{
			smDeltaTime = Time.deltaTime;
			smTime = Time.time;
		}
	}
}
