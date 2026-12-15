using System.Collections.Generic;
using Character;
using Replay;
using UnityEngine;

public class TickHarvester : MonoBehaviour
{
	private Dictionary<MainController, HashSet<Collider>> m_CharaInHarvester = new Dictionary<MainController, HashSet<Collider>>();

	public float tickDamage = 0.5f;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) || !(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		MainController component = other.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			if (!m_CharaInHarvester.ContainsKey(component))
			{
				HashSet<Collider> value = new HashSet<Collider> { other };
				m_CharaInHarvester.Add(component, value);
			}
			else
			{
				m_CharaInHarvester[component].Add(other);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) || !(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		MainController component = other.transform.root.GetComponent<MainController>();
		if (component != null && m_CharaInHarvester.ContainsKey(component))
		{
			if (m_CharaInHarvester[component].Contains(other))
			{
				m_CharaInHarvester[component].Remove(other);
			}
			if (m_CharaInHarvester[component].Count == 0)
			{
				m_CharaInHarvester.Remove(component);
				Debug.LogFormat("[TickHarvester] exit:{0}", component.playerName);
			}
		}
	}

	private void Update()
	{
		if ((SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) || SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing)
		{
			return;
		}
		foreach (KeyValuePair<MainController, HashSet<Collider>> item in m_CharaInHarvester)
		{
			if (item.Key != null && item.Key.characterStates != null && !item.Key.GetIsCharacterDead())
			{
				if (item.Key.characterStates.Health <= tickDamage * Time.deltaTime)
				{
					item.Key.InstantKillByHarvester();
				}
				else if (!item.Key.physicCharacterController.characterStates.IsFrozen)
				{
					item.Key.ChangeHealthBy(tickDamage * (0f - Time.deltaTime));
				}
			}
		}
	}
}
