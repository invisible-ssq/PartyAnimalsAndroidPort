using System.Collections.Generic;
using Recreate.Scripts.Core.Managers;
using Recreate.Scripts.Network.Helpers;
using UnityEngine;

namespace DefaultNamespace;

public class WeaponSmHelper : MonoBehaviour
{
	private AttackEffectNetworkHelper m_Helper;

	private WeaponController m_Weapon;

	private HeoSlowMotionManager m_Manager;

	private int m_AttackCount;

	private List<int> m_AttackCountBuf = new List<int>();

	private void Awake()
	{
		if (!BoltNetwork.isClient || SingletonMonoBehaviour<HeoSlowMotionManager>.singleton == null)
		{
			Object.Destroy(this);
		}
		m_Manager = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton;
		m_Helper = GetComponent<AttackEffectNetworkHelper>();
		m_Weapon = GetComponent<WeaponController>();
	}

	private void FixedUpdate()
	{
		if (m_Manager.isJustSwitched)
		{
			OnSlowMotionSwitched();
		}
		if (!m_Manager.isSlowMotion)
		{
			return;
		}
		if (m_AttackCountBuf.Count == 0)
		{
			for (int i = 0; (float)i <= m_Manager.smPlayCount; i++)
			{
				m_AttackCountBuf.Add(m_AttackCount);
			}
		}
		m_AttackCountBuf.Add(m_AttackCount);
		int playIdx = m_Manager.playIdx;
		if (playIdx < m_AttackCountBuf.Count - 1 && playIdx > 0 && m_AttackCountBuf[playIdx - 1] < m_AttackCountBuf[playIdx])
		{
			m_Weapon.PlayWeaponAnimation();
		}
	}

	private void OnSlowMotionSwitched()
	{
		if (m_Manager.isSlowMotion)
		{
			m_AttackCount = 0;
			m_Helper.attackOnClientDelegate = OnAttackInSlowMotion;
		}
		else
		{
			m_Helper.attackOnClientDelegate = null;
		}
	}

	private void OnAttackInSlowMotion()
	{
		m_AttackCount++;
	}
}
