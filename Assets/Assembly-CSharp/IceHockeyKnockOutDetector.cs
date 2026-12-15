using System.Collections.Generic;
using Character;
using UnityEngine;

public class IceHockeyKnockOutDetector : MonoBehaviour
{
	private Dictionary<MainController, bool> m_LastFrameConcious = new Dictionary<MainController, bool>();

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (!m_LastFrameConcious.ContainsKey(allPlayers))
			{
				m_LastFrameConcious.Add(allPlayers, allPlayers.isConscious);
			}
			if (!allPlayers.isConscious && m_LastFrameConcious[allPlayers])
			{
				if (allPlayers.kdaForPlayer.lastCollidersGoList.Count == 0)
				{
					continue;
				}
				MainController mainController = allPlayers.kdaForPlayer.lastCollidersGoList[0].mainController;
				if (mainController != null)
				{
					mainController.maxPowerMultiByDrink = 2f;
					mainController.SetPower(2f);
					mainController.maxPowerMultiByDrinkDuration = 20f;
				}
			}
			m_LastFrameConcious[allPlayers] = allPlayers.isConscious;
		}
	}
}
