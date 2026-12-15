using System.Collections.Generic;
using Character;
using UnityEngine;

public class CharacterNetworkEntityManager : AutoCreateSingleton<CharacterNetworkEntityManager>
{
	private const float kTickInterval = 1f;

	private List<CharacterNetworkEntity> m_AllCharacterNetworkEntities = new List<CharacterNetworkEntity>();

	private float m_CurrentTickTime = 0f;

	private int m_CurrentTickIndex = -1;

	public void FixedUpdate()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			foreach (CharacterNetworkEntity allCharacterNetworkEntity in m_AllCharacterNetworkEntities)
			{
				allCharacterNetworkEntity.FixedUpdateClientLogic();
			}
			return;
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			return;
		}
		foreach (CharacterNetworkEntity allCharacterNetworkEntity2 in m_AllCharacterNetworkEntities)
		{
			allCharacterNetworkEntity2.FixedUpdateServerLogic();
		}
	}

	public void Update()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || m_AllCharacterNetworkEntities.Count <= 0)
		{
			return;
		}
		m_CurrentTickTime -= Time.unscaledDeltaTime;
		if (m_CurrentTickTime <= 0f)
		{
			if (++m_CurrentTickIndex >= m_AllCharacterNetworkEntities.Count)
			{
				m_CurrentTickIndex = 0;
			}
			m_CurrentTickTime += 1f / (float)m_AllCharacterNetworkEntities.Count;
			if (m_AllCharacterNetworkEntities[m_CurrentTickIndex] != null)
			{
				m_AllCharacterNetworkEntities[m_CurrentTickIndex].UpdateServerLogic(1f);
			}
		}
	}

	public void AddCharacterNetworkEntity(CharacterNetworkEntity characterNetworkEntity)
	{
		m_AllCharacterNetworkEntities.Add(characterNetworkEntity);
	}

	public void RemoveCharacterNetworkEntity(CharacterNetworkEntity characterNetworkEntity)
	{
		m_AllCharacterNetworkEntities.Remove(characterNetworkEntity);
	}

	public bool GetCharacterAlwaysSyncState(BoltConnection connection)
	{
		bool result = false;
		foreach (CharacterNetworkEntity allCharacterNetworkEntity in m_AllCharacterNetworkEntities)
		{
			if (object.Equals(allCharacterNetworkEntity.entity.controller, connection))
			{
				bool flag = false;
				MainController mainController = allCharacterNetworkEntity.mainController;
				if (mainController != null)
				{
					flag = mainController.GetIsCharacterDead() || !mainController.isInGame;
				}
				if (!flag)
				{
					result = false;
					break;
				}
				result = true;
			}
		}
		return result;
	}
}
