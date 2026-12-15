using System.Collections.Generic;
using Character;
using UnityEngine;

public class FireHarvester : SingletonMonoBehaviour<FireHarvester>
{
	private Dictionary<MainController, int> m_CharaInHarvester = new Dictionary<MainController, int>();

	public float tickDamage = 0.5f;

	public void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing)
		{
			return;
		}
		foreach (KeyValuePair<MainController, int> item in m_CharaInHarvester)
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

	public void OnFire()
	{
		MainController component = base.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			if (!m_CharaInHarvester.ContainsKey(component))
			{
				m_CharaInHarvester.Add(component, 1);
				Debug.LogFormat("[TickHarvester] enter:{0}", component.playerName);
			}
			else
			{
				m_CharaInHarvester[component]++;
			}
		}
	}

	public void OffFire()
	{
		MainController component = base.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			m_CharaInHarvester[component]--;
			if (m_CharaInHarvester[component] == 0)
			{
				m_CharaInHarvester.Remove(component);
				Debug.LogFormat("[TickHarvester] exit:{0}", component.playerName);
			}
		}
	}
}
