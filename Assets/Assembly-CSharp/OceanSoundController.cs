using System.Collections.Generic;
using UnityEngine;

public class OceanSoundController : MonoBehaviour
{
	public List<OceanSoundTrigger> oceanSoundTriggers;

	private void Start()
	{
		for (int i = 0; i < oceanSoundTriggers.Count; i++)
		{
			OceanSoundTrigger oceanSoundTrigger = oceanSoundTriggers[i];
			if (oceanSoundTrigger != null)
			{
				oceanSoundTrigger.PlaySound();
			}
		}
	}

	private void OnDestroy()
	{
		for (int i = 0; i < oceanSoundTriggers.Count; i++)
		{
			OceanSoundTrigger oceanSoundTrigger = oceanSoundTriggers[i];
			if (oceanSoundTrigger != null)
			{
				oceanSoundTrigger.StopSound();
			}
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton == null || Time.frameCount % 2 == 0)
		{
			return;
		}
		float oceanCameraHeightOffset = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanCameraHeightOffset;
		for (int i = 0; i < oceanSoundTriggers.Count; i++)
		{
			OceanSoundTrigger oceanSoundTrigger = oceanSoundTriggers[i];
			if (oceanSoundTrigger != null)
			{
				oceanSoundTrigger.UpdateSoundParameterOceanHeight(oceanCameraHeightOffset);
			}
		}
	}
}
