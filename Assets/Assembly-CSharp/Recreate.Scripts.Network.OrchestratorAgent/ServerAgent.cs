using System;
using System.Collections.Generic;
using Amazon;
using Network.OrchestratorAgent;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent;

public class ServerAgent
{
	public interface IServerAgentCallbacks
	{
		void OnServerIsForcedToEnd();
	}

	private static ServerAgent s_Singleton;

	private HashSet<IServerAgentCallbacks> m_Callbacks = new HashSet<IServerAgentCallbacks>();

	private HeoGameProperty m_HeoGameProperty;

	public static RegionEndpoint region
	{
		get
		{
			string regionNameFromCommandLine = GetRegionNameFromCommandLine();
			Debug.LogFormat("[ServerAgent] regionName = {0}", regionNameFromCommandLine);
			if (string.IsNullOrEmpty(regionNameFromCommandLine))
			{
				Debug.LogErrorFormat("[ServerAgent] No Valid region name specified, fall back to us-east-1");
				return RegionEndpoint.USEast1;
			}
			return RegionEndpoint.GetBySystemName(regionNameFromCommandLine);
		}
	}

	public static StaticGameInfo.Stage stage
	{
		get
		{
			string text = "dev";
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i] == "-stage" && i + 1 < commandLineArgs.Length)
				{
					text = commandLineArgs[i + 1];
				}
			}
			if (text == "dev")
			{
				return StaticGameInfo.Stage.Dev;
			}
			if (text == "test")
			{
				return StaticGameInfo.Stage.Test;
			}
			return StaticGameInfo.Stage.Product;
		}
	}

	public HeoGameProperty heoGameProperty
	{
		get
		{
			return m_HeoGameProperty;
		}
		protected set
		{
			if (m_HeoGameProperty != value)
			{
				if (m_HeoGameProperty != null)
				{
					throw new InvalidOperationException("Do not permit to change reference of heoGameProperty, modify it instead");
				}
				m_HeoGameProperty = value;
				Debug.LogFormat("[ServerAgent] heoGameProperty is set:{0}", m_HeoGameProperty);
			}
		}
	}

	public static ServerAgent singleton
	{
		get
		{
			if (s_Singleton == null)
			{
			}
			return s_Singleton;
		}
	}

	private static string GetRegionNameFromCommandLine()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i] == "-region" && i + 1 < commandLineArgs.Length)
			{
				return commandLineArgs[i + 1];
			}
		}
		return null;
	}

	protected ServerAgent()
	{
	}

	public virtual void OnServerStarted(int port)
	{
	}

	public virtual void TryAddGamer(HeoGamer gamer, Action<bool> callback)
	{
		throw new NotSupportedException("Use derived class instead");
	}

	[Obsolete("Use TryAddGamer(HeoGamer gamer, Action<bool> callback instead")]
	public virtual bool TryAddGamer(HeoGamer gamer)
	{
		throw new NotSupportedException("Use derived class instead");
	}

	public virtual void RemoveGamer(string accountId, string sessionId)
	{
		throw new NotSupportedException("Use derived class instead");
	}

	public virtual void EndServer()
	{
		throw new NotSupportedException("Use derived class instead");
	}

	public virtual void StopBackFill()
	{
		throw new NotSupportedException("Use derived class instead");
	}

	public virtual void MigrateServerRoomMode(Action<HeoGameProperty> callback, bool isToBattle)
	{
		throw new NotSupportedException("Use derived class instead");
	}

	public virtual void MigrateServerForQuickMatch(Action<HeoGameProperty> callback)
	{
		throw new NotImplementedException("Use derived class instead");
	}

	public virtual void CreatePlayerSession(string accountId, Action<string> callback, string gameId = null)
	{
		throw new NotImplementedException("Use derived class instead");
	}

	public virtual void UpdateGameProperty(HeoGameProperty newGameProperty, Action<bool> callback)
	{
		throw new NotImplementedException("Use derived class instead");
	}

	public virtual void UpdateMigratedRoomName(Action<bool> callback)
	{
		throw new NotImplementedException("Use derived class instead");
	}

	public void RegisterServerAgentCallbacks(IServerAgentCallbacks callbacks)
	{
		m_Callbacks.Add(callbacks);
	}

	protected void OnServerIsForcedToEnd()
	{
		foreach (IServerAgentCallbacks callback in m_Callbacks)
		{
			callback.OnServerIsForcedToEnd();
		}
		m_Callbacks.Clear();
	}
}
