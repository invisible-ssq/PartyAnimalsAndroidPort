using System.Collections.Generic;
using AssetBundles;
using UnityEngine;

public class MissileController : SingletonMonoBehaviour<MissileController>
{
	public interface IShouldLaunchCallbacks
	{
		void OnShouldLaunchInvoke();

		void OnCancelLaunchInvoke();
	}

	private List<IShouldLaunchCallbacks> m_ShouldLaunchCallbacks = new List<IShouldLaunchCallbacks>();

	private List<IShouldLaunchCallbacks> m_RegisteredCallbacks = new List<IShouldLaunchCallbacks>();

	private bool m_MissileSystemInLaunch;

	private bool m_StopLaunch;

	private float m_TimePassed;

	public RedOctoberMechanicsConfig config { get; set; }

	[SyncField]
	public bool missileSystemInLaunch
	{
		get
		{
			return m_MissileSystemInLaunch;
		}
		set
		{
			if (m_MissileSystemInLaunch != value)
			{
				m_MissileSystemInLaunch = value;
				Debug.Log($"[MissileController] missileSystemInLaunch:{missileSystemInLaunch}");
			}
		}
	}

	public bool stopLaunch
	{
		get
		{
			return m_StopLaunch;
		}
		set
		{
			if (m_StopLaunch != value)
			{
				m_StopLaunch = value;
				Debug.Log($"[MissileController] stopLaunch:{m_StopLaunch}");
			}
		}
	}

	public void AddShouldLaunchCallbacks(IShouldLaunchCallbacks callbacks)
	{
		if (!m_ShouldLaunchCallbacks.Contains(callbacks))
		{
			m_ShouldLaunchCallbacks.Add(callbacks);
		}
		if (!m_RegisteredCallbacks.Contains(callbacks))
		{
			m_RegisteredCallbacks.Add(callbacks);
		}
	}

	public void RemoveShouldLaunchCallback(IShouldLaunchCallbacks callbacks)
	{
		if (m_ShouldLaunchCallbacks.Contains(callbacks))
		{
			m_ShouldLaunchCallbacks.Remove(callbacks);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			config = AssetBundleManager.LoadAssetFromFile<RedOctoberMechanicsConfig>("mechanicsconfig", "RedOctoberMechanicsConfig");
		}
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && !(SingletonMonoBehaviour<BaseGameController>.singleton == null) && !(SingletonMonoBehaviour<GameStateManager>.singleton == null) && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && !missileSystemInLaunch && !stopLaunch)
		{
			m_TimePassed += Time.deltaTime;
			if (m_TimePassed > 5f && m_TimePassed % config.missileLaunchCd <= Time.deltaTime)
			{
				LaunchRandomMissile();
			}
		}
	}

	public void CancelAllLaunches()
	{
		foreach (IShouldLaunchCallbacks registeredCallback in m_RegisteredCallbacks)
		{
			registeredCallback.OnCancelLaunchInvoke();
		}
	}

	public void LaunchRandomMissile()
	{
		Debug.Log("[MissileController] LaunchRandomMissile");
		if (m_ShouldLaunchCallbacks.Count == 0)
		{
			m_ShouldLaunchCallbacks = new List<IShouldLaunchCallbacks>(m_RegisteredCallbacks);
		}
		int index = Random.Range(0, m_ShouldLaunchCallbacks.Count);
		m_ShouldLaunchCallbacks[index].OnShouldLaunchInvoke();
		m_ShouldLaunchCallbacks.RemoveAt(index);
	}
}
