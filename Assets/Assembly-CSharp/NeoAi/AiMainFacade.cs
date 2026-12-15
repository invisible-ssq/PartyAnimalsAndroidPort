using System;
using System.Collections;
using System.Collections.Generic;
using ConfigData;
using UnityEngine;

namespace NeoAi;

public class AiMainFacade : MonoBehaviour
{
	public enum AiCtrlType
	{
		Unknown,
		HostedAi,
		HostedCtrl,
		Ai,
		Ctrl
	}

	protected delegate void InvokeAiCharacterFreezeCallback(bool flag);

	public Action onAiModulePrefabCreated = null;

	public Action<PlayerAgent> afterAiModuleAwaked = null;

	protected static int s_AiAgentId = 10;

	protected static object s_AiAgentLock = new object();

	[SerializeField]
	protected AiCtrlType m_AiCtrlType = AiCtrlType.Unknown;

	[SerializeField]
	protected Disposition m_AiDisposition = Disposition.DeadMatch_Default;

	[SerializeField]
	protected Difficulty m_AiDifficulty = Difficulty.Hard;

	protected PlayerAgent m_Agent = null;

	protected bool m_Init = false;

	protected int m_CacheCharacterId = -1;

	protected int m_CacheCharacterTeamId = -1;

	public bool aiCtrl => CtrlType != 0 && Agent != null && Agent.IsAi();

	public PlayerAgent Agent => m_Agent;

	public Disposition AiDisposition
	{
		get
		{
			return m_AiDisposition;
		}
		set
		{
			if (!m_Init)
			{
				m_AiDisposition = value;
			}
		}
	}

	public Difficulty AiDifficulty
	{
		get
		{
			return m_AiDifficulty;
		}
		set
		{
			if (!m_Init)
			{
				m_AiDifficulty = value;
			}
		}
	}

	public AiCtrlType CtrlType
	{
		get
		{
			return m_AiCtrlType;
		}
		set
		{
			if (!m_Init && value != 0)
			{
				m_Init = true;
				m_AiCtrlType = value;
				Init();
			}
		}
	}

	protected static event InvokeAiCharacterFreezeCallback s_InvokeAiCharacterFreeze;

	private void Init()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton == null || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene == null)
		{
			return;
		}
		string sceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene.sceneName;
		string text = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType.ToString();
		AiSceneAotLoadData aiSceneAotLoadData = new AiSceneAotLoadData();
		Dictionary<int, AiSceneAotLoadData> allAiSceneAotLoadData = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAiSceneAotLoadData();
		foreach (AiSceneAotLoadData value in allAiSceneAotLoadData.Values)
		{
			if (value.map.ToLower().Contains(sceneName.ToLower()) && value.gameType.ToLower().Contains(text.ToLower()))
			{
				aiSceneAotLoadData = value;
				break;
			}
		}
		if (string.IsNullOrEmpty(aiSceneAotLoadData.map))
		{
			Debug.LogError("AiMainFacade find ai moudle's aot data failed in " + sceneName);
			return;
		}
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("aimodule", aiSceneAotLoadData.aiModule, "AiModule", base.transform);
		PlayerAgent playerAgent = null;
		Dictionary<AiCtrlType, string> dictionary = new Dictionary<AiCtrlType, string>();
		dictionary.Add(AiCtrlType.Ai, aiSceneAotLoadData.aiCtrlType_Ai);
		dictionary.Add(AiCtrlType.Ctrl, aiSceneAotLoadData.aiCtrlType_Ctrl);
		dictionary.Add(AiCtrlType.HostedAi, aiSceneAotLoadData.aiCtrlType_HostedAi);
		dictionary.Add(AiCtrlType.HostedCtrl, aiSceneAotLoadData.aiCtrlType_HostedCtrl);
		string text2 = dictionary[m_AiCtrlType];
		Type type = null;
		type = ((!BoltNetwork.isServer || m_AiCtrlType != AiCtrlType.Ctrl) ? Type.GetType(text2) : Type.GetType(aiSceneAotLoadData.aiCtrlType_HostedCtrl));
		if (type == null)
		{
			Debug.LogError("AiAgent type can't find which is " + text2);
			return;
		}
		playerAgent = gameObject.AddComponent(type) as PlayerAgent;
		playerAgent.Difficulty = AiDifficulty;
		playerAgent.Disposition = AiDisposition;
		s_InvokeAiCharacterFreeze += OnAiCharacterFreeze;
		lock (s_AiAgentLock)
		{
			playerAgent.GetDesc().Id = new AgentId(s_AiAgentId);
			playerAgent.GetDesc().TeamId = playerAgent.GetDesc().Id;
			s_AiAgentId++;
		}
		if (m_CacheCharacterId >= 0)
		{
			playerAgent.GetDesc().Id = new AgentId(m_CacheCharacterId);
		}
		if (m_CacheCharacterTeamId >= 0)
		{
			playerAgent.GetDesc().TeamId = m_CacheCharacterTeamId;
		}
		GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("aimodule", "DefaultUtilityCurves", "DefaultUtilityCurves", base.transform);
		UntilityCurves component = gameObject2.GetComponent<UntilityCurves>();
		if (component != null)
		{
			playerAgent.AfkCurve = component.AfkCurve;
			playerAgent.ScoreCurve = component.ScoreCurve;
			playerAgent.DistanceCurve = component.DistanceCurve;
			playerAgent.VelocityCurve = component.VelocityCurve;
			playerAgent.HpCurve = component.HpCurve;
			playerAgent.PowerCurve = component.PowerCurve;
			playerAgent.TowardsCurve = component.TowardsCurve;
			playerAgent.DeadCornerCurve = component.DeadCornerCurve;
			playerAgent.SafeZoneCurve = component.SafeZoneCurve;
			playerAgent.BehaviorDurationCurve = component.DurationCurve;
			playerAgent.JumpKickDurCurve = component.JumpKickDurCurve;
			playerAgent.DirectThrowDisCurve = component.DirThrowDisCurve;
			playerAgent.PinwheelThowDisCurve = component.PinwheelThrowDisCurve;
		}
		m_Agent = playerAgent;
		Debug.Log("Character name = " + base.transform.parent.gameObject.name + " Id = " + playerAgent.GetDesc().Id.Id + " TeamId = " + playerAgent.GetDesc().TeamId);
		if (afterAiModuleAwaked != null)
		{
			afterAiModuleAwaked(m_Agent);
		}
		StartCoroutine(OnAiModuleCreated());
	}

	private IEnumerator OnAiModuleCreated()
	{
		yield return new WaitForSeconds(0.1f);
		if (onAiModulePrefabCreated != null)
		{
			onAiModulePrefabCreated();
		}
	}

	private void OnDestroy()
	{
		if (CtrlType != 0)
		{
			s_InvokeAiCharacterFreeze -= OnAiCharacterFreeze;
		}
	}

	protected void OnAiCharacterFreeze(bool flag)
	{
		if (Agent != null && Agent.IsAi())
		{
			HostedAiPlayerAgent hostedAiPlayerAgent = Agent as HostedAiPlayerAgent;
			if ((bool)hostedAiPlayerAgent)
			{
				hostedAiPlayerAgent.Freeze = flag;
			}
		}
	}

	public static void InvokeAiCharacterFreeze(bool flag)
	{
		if (AiMainFacade.s_InvokeAiCharacterFreeze != null)
		{
			AiMainFacade.s_InvokeAiCharacterFreeze(flag);
		}
	}

	public void RegisterCharacterIndexChange(ref Action<int> onCharacterIndexChanged, ref Action<int> onCharacterTeamIndexChanged)
	{
		onCharacterIndexChanged = (Action<int>)Delegate.Combine(onCharacterIndexChanged, new Action<int>(OnCharacterIndexChanged));
		onCharacterTeamIndexChanged = (Action<int>)Delegate.Combine(onCharacterTeamIndexChanged, new Action<int>(OnCharacterTeamIndexChanged));
	}

	protected void OnCharacterIndexChanged(int newIndex)
	{
		if (Agent == null)
		{
			m_CacheCharacterId = newIndex;
		}
		else
		{
			Agent.GetDesc().Id = new AgentId(newIndex);
		}
	}

	protected void OnCharacterTeamIndexChanged(int newIndex)
	{
		if (Agent == null)
		{
			m_CacheCharacterTeamId = newIndex;
		}
		else
		{
			Agent.GetDesc().TeamId = newIndex;
		}
	}

	static AiMainFacade()
	{
		AiMainFacade.s_InvokeAiCharacterFreeze = null;
	}
}
