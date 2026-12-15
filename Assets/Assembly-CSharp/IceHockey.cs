using System.Collections.Generic;
using UnityEngine;

public class IceHockey : Treasure, GreenBehaviour.IGreenBehaviour
{
	private Rigidbody m_Rb;

	private HashSet<CharacterStates> m_WillFreeze = new HashSet<CharacterStates>();

	private CharacterStates m_Hitter;

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
			return;
		}
		m_Rb = GetComponent<Rigidbody>();
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		foreach (CharacterStates cState in m_WillFreeze)
		{
			cState.IsFrozen = true;
			SingletonMonoBehaviour<BaseGameController>.singleton?.AddJob(3f, delegate
			{
				cState.IsFrozen = false;
			});
		}
		m_WillFreeze.Clear();
	}

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.name.Contains("Green") && m_Rb.velocity.magnitude > 8f)
		{
			CharacterStates component = other.transform.parent.GetComponent<CharacterStates>();
			if (!(m_Hitter == component))
			{
				m_WillFreeze.Add(component);
			}
		}
	}

	public override void HitByImplement(GameObject JBONLOIBMHG, AttackType NIJADKPHCFE, WeaponType CLDGDOCLNFK, Vector3 JBNBMNDJNIP)
	{
		base.HitByImplement(JBONLOIBMHG, NIJADKPHCFE, CLDGDOCLNFK, JBNBMNDJNIP);
		CharacterStates component = JBONLOIBMHG.GetComponent<CharacterStates>();
		if (m_WillFreeze.Contains(component))
		{
			m_WillFreeze.Remove(component);
		}
		m_Hitter = component;
		SingletonMonoBehaviour<BaseGameController>.singleton?.AddJob(0.1f, delegate
		{
			m_Hitter = null;
		});
	}
}
