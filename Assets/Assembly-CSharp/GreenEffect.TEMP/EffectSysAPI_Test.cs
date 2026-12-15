using UnityEngine;

namespace GreenEffect.TEMP;

public class EffectSysAPI_Test : MonoBehaviour
{
	public GameObject effectTarget;

	[ContextMenu("PlayFrozen")]
	public void PlayFrozen()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryPlayEffect<FrozenEffectTarget>(effectTarget);
		}
	}

	[ContextMenu("PlayElectrify")]
	public void PlayElectrify()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryPlayEffect<ElectricEffectTarget>(effectTarget);
		}
	}

	[ContextMenu("PlayPowerUp")]
	public void PlayPowerUp()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryPlayEffect<PowerUpEffectTarget>(effectTarget);
		}
	}

	[ContextMenu("StopFrozen")]
	public void StopFrozen()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryStopEffect<FrozenEffectTarget>(effectTarget);
		}
	}

	[ContextMenu("StopElectrify")]
	public void StopElectrify()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryStopEffect<ElectricEffectTarget>(effectTarget);
		}
	}

	[ContextMenu("StopPowerUp")]
	public void StopPowerUp()
	{
		if (Application.isPlaying)
		{
			AutoCreateSingleton<EffectSystem>.singleton.TryStopEffect<PowerUpEffectTarget>(effectTarget);
		}
	}

	public void SetFrozen(bool playOrStop)
	{
		if (playOrStop)
		{
			PlayFrozen();
		}
		else
		{
			StopFrozen();
		}
	}

	public void SetElectrify(bool playOrStop)
	{
		if (playOrStop)
		{
			PlayElectrify();
		}
		else
		{
			StopElectrify();
		}
	}

	public void SetPowerUp(bool playOrStop)
	{
		if (playOrStop)
		{
			PlayPowerUp();
		}
		else
		{
			StopPowerUp();
		}
	}
}
