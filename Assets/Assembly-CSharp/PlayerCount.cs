using System.Collections.Generic;
using Character;
using UnityEngine;

public class PlayerCount : MonoBehaviour
{
	public bool isProtoGame = true;

	public GameObject Harvester;

	private List<MainController> m_OnStageCharacter = new List<MainController>();

	private void Start()
	{
		if (Harvester == null)
		{
			Harvester = GameObject.Find("freezingharvester");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			m_OnStageCharacter.Add(component);
			if (Harvester != null)
			{
				Harvester.GetComponent<BoxCollider>().enabled = false;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			if (m_OnStageCharacter.Contains(component))
			{
				m_OnStageCharacter.Remove(component);
			}
			if (component.healthForDisplay > 0)
			{
				CheckWin();
			}
		}
	}

	private void CheckWin()
	{
		if (m_OnStageCharacter.Count == 0)
		{
			return;
		}
		int teamIndex = m_OnStageCharacter[0].teamIndex;
		foreach (MainController item in m_OnStageCharacter)
		{
			if (item.teamIndex != teamIndex)
			{
				return;
			}
		}
		if (isProtoGame)
		{
			ProtoGameController.singleton.AddScoreToTeam(teamIndex, 20);
			{
				foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
				{
					allPlayers.InstantKill();
				}
				return;
			}
		}
		Harvester.GetComponent<BoxCollider>().enabled = true;
	}
}
