using System;
using System.Collections.Generic;
using Pathfinding;

namespace NeoAi;

public class SceneDescriptor : iDescriptor
{
	private Dictionary<AgentId, PlayerDescriptor> m_ScenePlayers = new Dictionary<AgentId, PlayerDescriptor>();

	private PlayerDescriptor m_HostPlayer = null;

	private HeightField m_HeightField;

	public HeightField HeightField
	{
		get
		{
			return m_HeightField;
		}
		set
		{
			m_HeightField = value;
		}
	}

	public PlayerDescriptor HostPlayer => m_HostPlayer;

	public SceneDescriptor(Action<PlayerDescriptor> onPlayerEnterScene, Action<PlayerDescriptor> onPlayerExitScene)
	{
		onPlayerEnterScene = (Action<PlayerDescriptor>)Delegate.Combine(onPlayerEnterScene, new Action<PlayerDescriptor>(OnPlayerEnterScene));
		onPlayerExitScene = (Action<PlayerDescriptor>)Delegate.Combine(onPlayerExitScene, new Action<PlayerDescriptor>(OnPlayerExitScene));
	}

	private bool AddPlayer(PlayerDescriptor playerDesc)
	{
		if (m_ScenePlayers.ContainsKey(playerDesc.Id))
		{
			return false;
		}
		m_ScenePlayers.Add(playerDesc.Id, playerDesc);
		return true;
	}

	private bool RemovePlayer(PlayerDescriptor playerDesc)
	{
		if (!m_ScenePlayers.ContainsKey(playerDesc.Id))
		{
			return false;
		}
		m_ScenePlayers.Remove(playerDesc.Id);
		return true;
	}

	protected void OnPlayerEnterScene(PlayerDescriptor playerDesc)
	{
		AddPlayer(playerDesc);
	}

	protected void OnPlayerExitScene(PlayerDescriptor playerDesc)
	{
		RemovePlayer(playerDesc);
	}

	public PlayerDescriptor GetPlayerDesc(int id)
	{
		return GetPlayerDesc(new AgentId(id));
	}

	public PlayerDescriptor GetPlayerDesc(AgentId agent)
	{
		PlayerDescriptor value = null;
		if (m_ScenePlayers.TryGetValue(agent, out value))
		{
			return value;
		}
		return null;
	}
}
