using System.Collections.Generic;
using Character;

public class EnergyDrink : EnergyDrinkBase
{
	public interface IOnEffectActivatedCb
	{
		void OnEffectActivated();
	}

	public interface IOnDrinkResetCallback
	{
		void OnDrinkReset();
	}

	private readonly HashSet<IOnEffectActivatedCb> m_OnEffectActivatedCbs = new HashSet<IOnEffectActivatedCb>();

	private readonly HashSet<IOnDrinkResetCallback> m_OnDrinkResetCbs = new HashSet<IOnDrinkResetCallback>();

	public bool setMaxPower = false;

	public float maxPowerMul;

	public float setMaxPowerDuration;

	public bool setPowerRegenSpeed = false;

	public float powerRegenSpeedMul;

	public float setPowerRegenSpeedDuration;

	public bool setPowerConsumptionSpeed = false;

	public float powerConsumptionSpeedMul;

	public float setPowerConsumptionSpeedDuration;

	public void AddOnEffectActivatedCallback(IOnEffectActivatedCb cb)
	{
		m_OnEffectActivatedCbs.Add(cb);
	}

	public void RemoveOnEffectActivatedCallback(IOnEffectActivatedCb cb)
	{
		if (m_OnEffectActivatedCbs.Contains(cb))
		{
			m_OnEffectActivatedCbs.Remove(cb);
		}
	}

	private void BroadcastEffectActivated()
	{
		foreach (IOnEffectActivatedCb onEffectActivatedCb in m_OnEffectActivatedCbs)
		{
			onEffectActivatedCb.OnEffectActivated();
		}
	}

	public void AddOnDrinkResetCallback(IOnDrinkResetCallback cb)
	{
		m_OnDrinkResetCbs.Add(cb);
	}

	public void RemoveOnDrinkResetCallback(IOnDrinkResetCallback cb)
	{
		if (m_OnDrinkResetCbs.Contains(cb))
		{
			m_OnDrinkResetCbs.Remove(cb);
		}
	}

	private void BroadcastDrinkReset()
	{
		foreach (IOnDrinkResetCallback onDrinkResetCb in m_OnDrinkResetCbs)
		{
			onDrinkResetCb.OnDrinkReset();
		}
	}

	public override void ActivateDrinkEffect(PhysicCharacterController pcc)
	{
		MainController component = pcc.gameObject.GetComponent<MainController>();
		if (setMaxPower)
		{
			component.maxPowerMultiByDrink = maxPowerMul;
			component.maxPowerMultiByDrinkDuration = setMaxPowerDuration;
			component.SetPower(component.physicCharacterController.characterStates.MaxPower);
		}
		if (setPowerRegenSpeed)
		{
			component.PowerRegenSpeedMultiByDrink = powerRegenSpeedMul;
			component.powerRegenSpeedMultiByDrinkDuration = setPowerRegenSpeedDuration;
		}
		if (setPowerConsumptionSpeed)
		{
			component.PowerConsumptionSpeedMultiByDrink = powerConsumptionSpeedMul;
			component.powerConsumptionSpeedMultiByDrinkDuration = setPowerConsumptionSpeedDuration;
		}
		BroadcastEffectActivated();
	}

	public override void ResetDrink()
	{
		BroadcastDrinkReset();
	}
}
