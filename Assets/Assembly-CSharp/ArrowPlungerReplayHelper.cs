using System.Collections.Generic;
using Replay;
using UnityEngine;

public class ArrowPlungerReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private ReplayManager m_Manager;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private bool m_IsArrowPlunger;

	private bool[] m_ArrowPlungerAttached;

	private WeaponSoundProjectile m_WeaponSoundProjectile;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	protected void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_IsArrowPlunger = GetComponent<ArrowPlunger>() != null;
		m_IsStarted = m_IsArrowPlunger;
		if (m_IsStarted)
		{
			m_ArrowPlungerAttached = new bool[GlobalVariables.kReplayFixUpdateLength];
			if (m_IsArrowPlunger)
			{
				m_WeaponSoundProjectile = GetComponent<WeaponSoundProjectile>();
			}
		}
	}

	private void GreenFixedUpdate()
	{
		if (m_IsStarted)
		{
			ArrowPlungerLogic();
		}
	}

	private void ArrowPlungerLogic()
	{
		if (!ReplayRecordLogic(m_ArrowPlungerAttached, m_WeaponSoundProjectile.isClientAttachedSync))
		{
			m_WeaponSoundProjectile.isClientAttachedSync = m_ArrowPlungerAttached[m_Manager.replayCurIdx];
		}
	}

	private bool ReplayRecordLogic<T>(IList<T> records, T value)
	{
		if (m_Manager.isReplaying)
		{
			return false;
		}
		records[m_Manager.recordIdx] = value;
		return true;
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
