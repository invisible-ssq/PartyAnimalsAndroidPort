using System.Collections.Generic;
using GreenEffect;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
	public interface IPowerUpChangedCallback
	{
		void OnPowerUpChanged(bool isPowerUp);
	}

	public interface IFrozenChangedCallback
	{
		void OnFrozenChanged(bool isFrozen);
	}

	public interface IElectrifiedChangedCallback
	{
		void OnElectrifiedChanged(bool isElectrified);
	}

	private readonly HashSet<IPowerUpChangedCallback> m_PowerUpChangedCbs = new HashSet<IPowerUpChangedCallback>();

	private readonly HashSet<IFrozenChangedCallback> m_frozenChangedCbs = new HashSet<IFrozenChangedCallback>();

	private readonly HashSet<IElectrifiedChangedCallback> m_ElectrifiedChangedCbs = new HashSet<IElectrifiedChangedCallback>();

	private bool m_IsElectrified;

	private bool m_IsFrozen;

	private bool m_IsPowerUp;

	private byte m_buffMask = 0;

	public EffectTarget effectTarget;

	public DynamicBone[] dynamicBones;

	public bool isElectrified
	{
		get
		{
			return m_IsElectrified;
		}
		set
		{
			if (m_IsElectrified != value)
			{
				m_IsElectrified = value;
				BroadcastElectrifiedChangedCbs(m_IsElectrified);
			}
		}
	}

	public bool isFrozen
	{
		get
		{
			return m_IsFrozen;
		}
		set
		{
			if (m_IsFrozen != value)
			{
				m_IsFrozen = value;
				BroadcastFrozenChanged(m_IsFrozen);
			}
		}
	}

	public bool isPowerUp
	{
		get
		{
			return m_IsPowerUp;
		}
		set
		{
			if (m_IsPowerUp != value)
			{
				m_IsPowerUp = value;
				BroadcastPowerUpChanged(m_IsPowerUp);
			}
		}
	}

	public byte buffMask
	{
		set
		{
			if (m_buffMask != value)
			{
				m_buffMask = value;
				SwitchBuffEffect(value);
			}
		}
	}

	public void AddPowerUpChangedCallback(IPowerUpChangedCallback cb)
	{
		m_PowerUpChangedCbs.Add(cb);
	}

	public void RemovePowerUpChangedCallback(IPowerUpChangedCallback cb)
	{
		if (m_PowerUpChangedCbs.Contains(cb))
		{
			m_PowerUpChangedCbs.Remove(cb);
		}
	}

	private void BroadcastPowerUpChanged(bool f)
	{
		foreach (IPowerUpChangedCallback powerUpChangedCb in m_PowerUpChangedCbs)
		{
			powerUpChangedCb.OnPowerUpChanged(f);
		}
	}

	public void AddFrozenChangedCallback(IFrozenChangedCallback cb)
	{
		m_frozenChangedCbs.Add(cb);
	}

	public void RemoveFrozenChangedCallback(IFrozenChangedCallback cb)
	{
		if (m_frozenChangedCbs.Contains(cb))
		{
			m_frozenChangedCbs.Remove(cb);
		}
	}

	private void BroadcastFrozenChanged(bool f)
	{
		foreach (IFrozenChangedCallback frozenChangedCb in m_frozenChangedCbs)
		{
			frozenChangedCb.OnFrozenChanged(f);
		}
	}

	public void AddElectrifiedChangedCallback(IElectrifiedChangedCallback cb)
	{
		m_ElectrifiedChangedCbs.Add(cb);
	}

	public void RemoveElectrifiedChangedCallback(IElectrifiedChangedCallback cb)
	{
		if (m_ElectrifiedChangedCbs.Contains(cb))
		{
			m_ElectrifiedChangedCbs.Remove(cb);
		}
	}

	private void BroadcastElectrifiedChangedCbs(bool e)
	{
		foreach (IElectrifiedChangedCallback electrifiedChangedCb in m_ElectrifiedChangedCbs)
		{
			electrifiedChangedCb.OnElectrifiedChanged(e);
		}
	}

	private void SwitchBuffEffect(byte mask)
	{
		if ((mask & 1) == 1)
		{
			if (effectTarget != null)
			{
				effectTarget.electrifyParam.effectComponent.isPlaying = true;
				isElectrified = true;
			}
			else
			{
				Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
			}
		}
		else if (effectTarget != null)
		{
			effectTarget.electrifyParam.effectComponent.isPlaying = false;
			isElectrified = false;
		}
		else
		{
			Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
		}
		if ((mask & 2) > 1)
		{
			if (effectTarget != null)
			{
				effectTarget.forzenParam.effectComponent.isPlaying = true;
				DynamicBone[] array = dynamicBones;
				foreach (DynamicBone dynamicBone in array)
				{
					dynamicBone.enabled = false;
				}
				isFrozen = true;
			}
			else
			{
				Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
			}
		}
		else if (effectTarget != null)
		{
			effectTarget.forzenParam.effectComponent.isPlaying = false;
			DynamicBone[] array2 = dynamicBones;
			foreach (DynamicBone dynamicBone2 in array2)
			{
				dynamicBone2.enabled = true;
			}
			isFrozen = false;
		}
		else
		{
			Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
		}
		if ((mask & 4) > 1)
		{
			if (effectTarget != null)
			{
				effectTarget.powerUpParam.effectComponent.isPlaying = true;
				isPowerUp = true;
			}
			else
			{
				Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
			}
		}
		else if (effectTarget != null)
		{
			effectTarget.powerUpParam.effectComponent.isPlaying = false;
			isPowerUp = false;
		}
		else
		{
			Debug.LogError(base.gameObject.name + "dont have EffectTarget component!!!!!!!!!!!!! ");
		}
	}
}
