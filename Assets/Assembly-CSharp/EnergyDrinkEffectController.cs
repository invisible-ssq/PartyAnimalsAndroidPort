using Replay;
using UnityEngine;

public class EnergyDrinkEffectController : MonoBehaviour, EnergyDrink.IOnEffectActivatedCb, EnergyDrink.IOnDrinkResetCallback
{
	public EnergyDrink energyDrink;

	public EnergyDrinkEffectForSync energyDrinkEffectForSync;

	private ReplayManager m_replayManager;

	private void Start()
	{
		energyDrink.AddOnEffectActivatedCallback(this);
		energyDrink.AddOnDrinkResetCallback(this);
		m_replayManager = SingletonMonoBehaviour<ReplayManager>.singleton;
	}

	private void OnDestroy()
	{
		if (energyDrink != null)
		{
			energyDrink.RemoveOnEffectActivatedCallback(this);
			energyDrink.RemoveOnDrinkResetCallback(this);
		}
	}

	public void OnEffectActivated()
	{
		if (!m_replayManager.isReplaying)
		{
			energyDrinkEffectForSync.isOpen = true;
		}
	}

	public void OnDrinkReset()
	{
		if (!m_replayManager.isReplaying)
		{
			energyDrinkEffectForSync.isOpen = false;
		}
	}
}
