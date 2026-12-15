using System.Collections.Generic;
using Character;
using UnityEngine;

public class PropGrabMonitor : NetworkBehaviour, IInteractiveObject
{
	protected enum SideState
	{
		Default,
		Left,
		Right,
		All
	}

	protected readonly Dictionary<MainController, SideState> m_GrabbingChars = new Dictionary<MainController, SideState>();

	public bool IsGrabbedBySomeone()
	{
		return m_GrabbingChars.Count > 0;
	}

	protected virtual void OnCharacterGrab(MainController mainController)
	{
	}

	protected virtual void OnCharacterGrabBothHand(MainController mainController)
	{
	}

	protected virtual void OnCharacterUngrab(MainController mainController)
	{
	}

	public void GrabBy(GameObject character, bool isLeft)
	{
		MainController component = character.GetComponent<MainController>();
		if (!m_GrabbingChars.ContainsKey(component))
		{
			OnCharacterGrab(component);
			m_GrabbingChars.Add(component, SideState.Default);
		}
		if (isLeft)
		{
			m_GrabbingChars[component] |= SideState.Left;
		}
		else
		{
			m_GrabbingChars[component] |= SideState.Right;
		}
		if (m_GrabbingChars[component] == SideState.All)
		{
			OnCharacterGrabBothHand(component);
		}
		GrabByImplement(character, isLeft);
	}

	public virtual void GrabByImplement(GameObject character, bool isLeft)
	{
	}

	public void UngrabBy(GameObject character, bool isLeft)
	{
		MainController component = character.GetComponent<MainController>();
		if (m_GrabbingChars.ContainsKey(component))
		{
			if (isLeft)
			{
				m_GrabbingChars[component] &= (SideState)(-2);
			}
			else
			{
				m_GrabbingChars[component] &= (SideState)(-3);
			}
			if (m_GrabbingChars[component] == SideState.Default)
			{
				m_GrabbingChars.Remove(component);
				OnCharacterUngrab(component);
			}
		}
		UngrabByImplement(character, isLeft);
	}

	public virtual void UngrabByImplement(GameObject character, bool isLeft)
	{
	}

	public void HitBy(GameObject ALNFNCOKMKE, AttackType HHBDGMIGEBB, WeaponType GJNLHGOGGMG, Vector3 ICLGIBNBOGF)
	{
		HitByImplement(ALNFNCOKMKE, HHBDGMIGEBB, GJNLHGOGGMG, ICLGIBNBOGF);
	}

	public virtual void HitByImplement(GameObject ALNFNCOKMKE, AttackType HHBDGMIGEBB, WeaponType GJNLHGOGGMG, Vector3 ICLGIBNBOGF)
	{
	}

	public void ThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	public void ReadyToThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}
}
