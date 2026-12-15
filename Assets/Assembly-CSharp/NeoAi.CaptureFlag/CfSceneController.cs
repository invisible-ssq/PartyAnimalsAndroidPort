using System;
using System.Collections.Generic;
using System.Linq;
using Character;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfSceneController : AiSceneController, ICfSceneContext, GameStateManager.IGamePhaseChangeCallBacks
{
	protected List<ICooperationStrategy> m_CooperationStrategys = new List<ICooperationStrategy>
	{
		new DefaultTeamConfigStrategy()
	};

	protected IPlayerContext m_RedHatchGrabber;

	protected IPlayerContext m_BlueHatchGrabber;

	protected ICooperationStrategy m_CooperationStrategy = null;

	protected const float s_CooperationStrategyCounterGap = 40f;

	protected float m_CooperationStrategyCounterGap = 40f;

	private Profession[] m_ProfessionPriority = new Profession[5]
	{
		Profession.ThrowBoy,
		Profession.DeliverBoy,
		Profession.Gatekeeper,
		Profession.Attacker,
		Profession.None
	};

	protected const float s_AgentsSyncCounterGap = 0.5f;

	protected float m_AgentsSyncCounterGap = 0.5f;

	protected BoundBoxCheckResult m_BoundBoxChecker = new BoundBoxCheckResult();

	protected readonly Zone[] m_RedTransportingZones = new Zone[3]
	{
		Zone.RedTransporting_1,
		Zone.RedTransporting_2,
		Zone.RedTransporting_3
	};

	protected readonly Zone[] m_BlueTransportingZones = new Zone[3]
	{
		Zone.BlueTransporting_1,
		Zone.BlueTransporting_2,
		Zone.BlueTransporting_3
	};

	protected Dictionary<int, ICfPlayerContext> m_CfPlayerContexts = new Dictionary<int, ICfPlayerContext>();

	protected Dictionary<Zone, CfZoneAdministorAgent> m_ZoneAdministors = new Dictionary<Zone, CfZoneAdministorAgent>(new ZoneComparer());

	protected CfBaseCampAgent m_RedBaseCamp = null;

	protected CfBaseCampAgent m_BlueBaseCamp = null;

	protected List<ICfTreasureContext> m_Treasures = new List<ICfTreasureContext>();

	protected ICfOpenHatchContext m_RedOpenHatch;

	protected ICfOpenHatchContext m_BlueOpenHatch;

	protected CfBaseCampAgent RedBaseCamp
	{
		get
		{
			if (m_RedBaseCamp == null && m_ZoneAdministors.ContainsKey(Zone.BaseCampRed))
			{
				m_RedBaseCamp = m_ZoneAdministors[Zone.BaseCampRed] as CfBaseCampAgent;
			}
			return m_RedBaseCamp;
		}
	}

	protected CfBaseCampAgent BlueBaseCamp
	{
		get
		{
			if (m_BlueBaseCamp == null && m_ZoneAdministors.ContainsKey(Zone.BaseCampBlue))
			{
				m_BlueBaseCamp = m_ZoneAdministors[Zone.BaseCampBlue] as CfBaseCampAgent;
			}
			return m_BlueBaseCamp;
		}
	}

	protected override void Start()
	{
		base.Start();
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	protected override void Update()
	{
		base.Update();
		if (m_CooperationStrategyCounterGap > 0f)
		{
			m_CooperationStrategyCounterGap -= Time.deltaTime;
			if (m_CooperationStrategyCounterGap < 0f)
			{
				m_CooperationStrategyCounterGap = 40f;
				HandleCounter_AssignCooperationStrategy();
			}
		}
		if (m_AgentsSyncCounterGap > 0f)
		{
			m_AgentsSyncCounterGap -= Time.deltaTime;
			if (m_AgentsSyncCounterGap < 0f)
			{
				m_AgentsSyncCounterGap = 0.5f;
				HandleCounter_SceneAgentsSync();
			}
		}
	}

	protected void HandleCounter_AssignCooperationStrategy()
	{
		float num = 0f;
		for (int i = 0; i < m_CooperationStrategys.Count; i++)
		{
			float steerDegree = m_CooperationStrategys[i].GetSteerDegree(this);
			if (steerDegree > num)
			{
				num = steerDegree;
				m_CooperationStrategy = m_CooperationStrategys[i];
			}
		}
		for (int j = 0; j < m_AllTeamPlayers.Count; j++)
		{
			List<IPlayerContext> value = m_AllTeamPlayers.ElementAt(j).Value;
			AssignTeamPlayerCooperateProfession(value);
		}
	}

	protected void AssignTeamPlayerCooperateProfession(List<IPlayerContext> players)
	{
		int num = 0;
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i].IsAi())
			{
				num++;
			}
		}
		if (num == 0)
		{
			return;
		}
		int[] proCounts = ArrayPool<int>.Claim(m_ProfessionPriority.Length);
		m_CooperationStrategy.GetProCounts(this, (players[0].GetTeamId() == 1) ? Zone.BaseCampRed : Zone.BaseCampBlue, players.Count, ref proCounts);
		int j = 0;
		foreach (IPlayerContext player in players)
		{
			if (player.IsAi())
			{
				for (; j < proCounts.Length - 1 && proCounts[j] <= 0; j++)
				{
				}
				CfHostedAiAgent cfHostedAiAgent = player as CfHostedAiAgent;
				Profession profession = cfHostedAiAgent.GetProfession();
				if (j >= 0 && j < m_ProfessionPriority.Length)
				{
					profession = m_ProfessionPriority[j];
					cfHostedAiAgent.SetProfession(profession);
				}
				proCounts[j]--;
			}
		}
		ArrayPool<int>.Release(ref proCounts);
	}

	protected void HandleCounter_SceneAgentsSync()
	{
		for (int i = 0; i < m_Treasures.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_Treasures[i];
			cfTreasureContext.Sync();
		}
		if (m_RedOpenHatch != null && m_BlueOpenHatch != null)
		{
			m_RedOpenHatch.Sync();
			m_BlueOpenHatch.Sync();
		}
	}

	public void GetBoundBoxResults(Zone zone, Vector3 hostPos, ref BoundBoxCheckResult coreBound, ref BoundBoxCheckResult rangeBound, ref ICfZoneAdministorContext context)
	{
		CfZoneAdministorAgent value = null;
		if (!m_ZoneAdministors.TryGetValue(zone, out value))
		{
			context = null;
			coreBound = null;
			rangeBound = null;
		}
		else if (coreBound != null && rangeBound != null)
		{
			coreBound.Init(value.BoundsCore.position, value.BoundsCore.rotate, value.BoundsCore.scale, hostPos);
			rangeBound.Init(value.BoundsRange.position, value.BoundsRange.rotate, value.BoundsRange.scale, hostPos);
			context = value;
		}
	}

	public void GetBoundBoxResults(Zone zone, Vector3 hostPos, ref bool inside, ref float dis)
	{
		CfZoneAdministorAgent value = null;
		if (m_ZoneAdministors.TryGetValue(zone, out value))
		{
			m_BoundBoxChecker.Init(value.BoundsCore.position, value.BoundsCore.rotate, value.BoundsCore.scale, hostPos);
			inside = m_BoundBoxChecker.isInSide;
			dis = m_BoundBoxChecker.distance;
		}
	}

	public void GetNearestTransportingResult(Zone campZone, Vector3 hostPos, ref BoundBoxCheckResult coreRe, ref BoundBoxCheckResult coreRange, ref ICfZoneAdministorContext context)
	{
		float num = float.MaxValue;
		CfZoneAdministorAgent cfZoneAdministorAgent = null;
		Zone[] array = ((campZone == Zone.BaseCampRed) ? m_RedTransportingZones : m_BlueTransportingZones);
		for (int i = 0; i < array.Length; i++)
		{
			float dis = float.MaxValue;
			bool inside = false;
			GetBoundBoxResults(array[i], hostPos, ref inside, ref dis);
			if (inside)
			{
				cfZoneAdministorAgent = m_ZoneAdministors[array[i]];
				break;
			}
			if (dis < num)
			{
				cfZoneAdministorAgent = m_ZoneAdministors[array[i]];
				num = dis;
			}
		}
		if (!(cfZoneAdministorAgent == null))
		{
			if (coreRe != null)
			{
				coreRe.Init(cfZoneAdministorAgent.BoundsCore.position, cfZoneAdministorAgent.BoundsCore.rotate, cfZoneAdministorAgent.BoundsCore.scale, hostPos);
			}
			if (coreRange != null)
			{
				coreRange.Init(cfZoneAdministorAgent.BoundsRange.position, cfZoneAdministorAgent.BoundsRange.rotate, cfZoneAdministorAgent.BoundsRange.scale, hostPos);
			}
			context = cfZoneAdministorAgent;
		}
	}

	public ICfZoneAdministorContext GetCampContext(Zone zone)
	{
		if (!m_ZoneAdministors.TryGetValue(zone, out var value))
		{
			return null;
		}
		return value;
	}

	public Zone[] GetTransAreaContexts(Zone campZone)
	{
		return campZone switch
		{
			Zone.BaseCampRed => m_RedTransportingZones, 
			Zone.BaseCampBlue => m_BlueTransportingZones, 
			_ => null, 
		};
	}

	public ICfOpenHatchContext GetOpenHatchByTeamId(int teamId)
	{
		return teamId switch
		{
			1 => m_RedOpenHatch, 
			2 => m_BlueOpenHatch, 
			_ => null, 
		};
	}

	public IThrowObjContext GetMyNearestThrowPos(IPlayerContext checker)
	{
		List<IThrowObjContext> list = null;
		if (checker.GetTeamId() == 1)
		{
			list = m_RedThrowObjHintZones;
		}
		else if (checker.GetTeamId() == 2)
		{
			list = m_BlueThrowObjHintZones;
		}
		float num = float.MaxValue;
		IThrowObjContext result = null;
		foreach (IThrowObjContext item in list)
		{
			float num2 = Vector3.Distance(item.GetThrowPosition(), checker.GetPosition());
			if (num2 < num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	public ISceneContext GetNativeContext()
	{
		return this;
	}

	public IPlayerContext GetHatchGrabberForMe(IPlayerContext playerContext)
	{
		if (playerContext.GetTeamId() == 1)
		{
			if (m_RedHatchGrabber == null)
			{
				m_RedHatchGrabber = playerContext;
			}
			return m_RedHatchGrabber;
		}
		if (playerContext.GetTeamId() == 2)
		{
			if (m_BlueHatchGrabber == null)
			{
				m_BlueHatchGrabber = playerContext;
			}
			return m_BlueHatchGrabber;
		}
		return null;
	}

	public IPlayerContext GetEnemyHatchGrabberForMe(IPlayerContext playerContext)
	{
		foreach (IPlayerContext value in m_PlayerContexts.Values)
		{
			if (value.IsEnemy(playerContext) && m_CfPlayerContexts.ContainsKey(value.GetId()) && m_CfPlayerContexts[value.GetId()].IsOpenHatchGrabbed())
			{
				return value;
			}
		}
		return null;
	}

	public void DoneGrabbingHatch(IPlayerContext playerContext)
	{
		if (playerContext.GetTeamId() == 1)
		{
			if (m_RedHatchGrabber == playerContext)
			{
				m_RedHatchGrabber = null;
			}
		}
		else if (playerContext.GetTeamId() == 2 && m_BlueHatchGrabber == playerContext)
		{
			m_BlueHatchGrabber = null;
		}
	}

	public virtual ICfTreasureContext GetNearestTreasure(ICfPlayerContext checker, bool checkValid = false, ICfTreasureContext exclude = null)
	{
		float num = float.MaxValue;
		ICfTreasureContext result = null;
		for (int i = 0; i < m_Treasures.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_Treasures[i];
			if (cfTreasureContext != null && exclude != null && cfTreasureContext.GetRootBag() == exclude.GetRootBag())
			{
				continue;
			}
			float sqrMagnitude = (cfTreasureContext.GetPosition() - checker.GetMyCampContext().GetZoneAdministorContext().GetPosition()).sqrMagnitude;
			if (!(sqrMagnitude < num))
			{
				continue;
			}
			if (checkValid)
			{
				if (cfTreasureContext.IsGrabbed())
				{
					continue;
				}
				bool flag = checker.GetMyCampContext().GetZoneAdministorContext().IsTreasureHolding(cfTreasureContext);
				Zone[] myTransportingZones = checker.GetMyTransportingZones();
				Zone[] array = myTransportingZones;
				foreach (Zone zone in array)
				{
					bool inside = false;
					float dis = 0f;
					GetBoundBoxResults(zone, cfTreasureContext.GetPosition(), ref inside, ref dis);
					flag = flag || inside;
				}
				if (flag)
				{
					continue;
				}
			}
			result = cfTreasureContext;
			num = sqrMagnitude;
		}
		return result;
	}

	public void GetTreasures(ICfPlayerContext checker, float radius, List<ICfTreasureContext> res)
	{
		for (int i = 0; i < m_Treasures.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_Treasures[i];
			if ((cfTreasureContext.GetPosition() - checker.GetNativeContext().GetPosition()).magnitude < radius)
			{
				res.Add(cfTreasureContext);
			}
		}
	}

	public void GetValidTreasures(ICfPlayerContext checker, float radius, List<ICfTreasureContext> res)
	{
		GetTreasures(checker, radius, res);
		for (int i = res.Count - 1; i > res.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_Treasures[i];
			if (cfTreasureContext.IsGrabbed())
			{
				res.RemoveAt(i);
			}
		}
	}

	public ICfPlayerContext GetCfPlayer(IPlayerContext target)
	{
		if (m_CfPlayerContexts.ContainsKey(target.GetId()))
		{
			return m_CfPlayerContexts[target.GetId()];
		}
		for (int i = 0; i < m_PlayerContexts.Values.Count; i++)
		{
			IPlayerContext playerContext = m_PlayerContexts.Values.ElementAt(i);
			if (playerContext.GetId() == target.GetId())
			{
				ICfPlayerContext cfPlayerContext = playerContext as ICfPlayerContext;
				m_CfPlayerContexts[target.GetId()] = cfPlayerContext;
				return cfPlayerContext;
			}
		}
		return null;
	}

	public bool OnZoneAdministorAgentEnter(Zone zone, CfZoneAdministorAgent agent)
	{
		if (m_ZoneAdministors.TryGetValue(zone, out var _))
		{
			return false;
		}
		m_ZoneAdministors[zone] = agent;
		return true;
	}

	public bool OnZoneAdministorAgentExit(Zone zone, CfZoneAdministorAgent agent)
	{
		if (!m_ZoneAdministors.TryGetValue(zone, out var _))
		{
			return false;
		}
		m_ZoneAdministors.Remove(zone);
		return true;
	}

	public bool OnTreasureAgentEnter(CfTreasureAgent agent)
	{
		if (agent == null)
		{
			return false;
		}
		if (m_Treasures.Contains(agent))
		{
			return false;
		}
		m_Treasures.Add(agent);
		for (int i = 0; i < m_ZoneAdministors.Values.Count; i++)
		{
			CfZoneAdministorAgent cfZoneAdministorAgent = m_ZoneAdministors.Values.ElementAt(i);
			cfZoneAdministorAgent.OnRefreshScene_Treasures(m_Treasures.ToArray());
		}
		return true;
	}

	public bool OnTreasureAgentExit(CfTreasureAgent agent)
	{
		if (agent == null)
		{
			return false;
		}
		if (!m_Treasures.Contains(agent))
		{
			return false;
		}
		m_Treasures.Remove(agent);
		for (int i = 0; i < m_ZoneAdministors.Values.Count; i++)
		{
			CfZoneAdministorAgent cfZoneAdministorAgent = m_ZoneAdministors.Values.ElementAt(i);
			cfZoneAdministorAgent.OnRefreshScene_Treasures(m_Treasures.ToArray());
		}
		return true;
	}

	public bool OnOpenHatchAgentEnter(CfOpenHatchAgent hatch, int teamIndex)
	{
		if (hatch == null)
		{
			return false;
		}
		switch (teamIndex)
		{
		case 1:
			m_RedOpenHatch = hatch;
			break;
		case 2:
			m_BlueOpenHatch = hatch;
			break;
		}
		return true;
	}

	public override void OnCharacterAdded(MainController mainController)
	{
		if (m_Desc == null)
		{
			throw new NullReferenceException("SceneDescriptor null");
		}
		if (mainController == null)
		{
			throw new NullReferenceException("MainController null");
		}
		MainController characterMainController = mainController;
		AiMainFacade aiFacade = mainController.aiFacade;
		if (aiFacade != null)
		{
			aiFacade.onAiModulePrefabCreated = delegate
			{
				PlayerAgent agent = characterMainController.aiFacade.Agent;
				agent.EnterScene(characterMainController, this, m_CallbackAfterEnterScene);
				if (m_PlayerContexts.Keys.Contains(agent.GetDesc().Id))
				{
					throw new Exception("agent error for same id = " + agent.GetDesc().Id);
				}
				m_PlayerContexts.Add(agent.GetDesc().Id, agent);
				if (!m_AllTeamPlayers.TryGetValue(agent.GetTeamId(), out var value))
				{
					value = new List<IPlayerContext>();
					m_AllTeamPlayers.Add(agent.GetTeamId(), value);
				}
				value.Add(agent);
				for (int i = 0; i < m_ZoneAdministors.Values.Count; i++)
				{
					CfZoneAdministorAgent cfZoneAdministorAgent = m_ZoneAdministors.Values.ElementAt(i);
					cfZoneAdministorAgent.OnRefreshScene_Players(m_PlayerContexts.Values.ToArray());
				}
			};
		}
		m_CooperationStrategyCounterGap = 3f;
	}

	public override void OnCharacterRemoved(MainController mainController)
	{
		base.OnCharacterRemoved(mainController);
		for (int i = 0; i < m_ZoneAdministors.Values.Count; i++)
		{
			CfZoneAdministorAgent cfZoneAdministorAgent = m_ZoneAdministors.Values.ElementAt(i);
			cfZoneAdministorAgent.OnRefreshScene_Players(m_PlayerContexts.Values.ToArray());
		}
	}

	public static Zone GetCampZoneByTeamId(int teamid)
	{
		return teamid switch
		{
			1 => Zone.BaseCampRed, 
			2 => Zone.BaseCampBlue, 
			_ => Zone.None, 
		};
	}

	public static Zone GetOtherCampZoneByMyZone(Zone zone)
	{
		return zone switch
		{
			Zone.BaseCampBlue => Zone.BaseCampRed, 
			Zone.BaseCampRed => Zone.BaseCampBlue, 
			_ => Zone.None, 
		};
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState != GameStateManager.GameState.Ending)
		{
			return;
		}
		foreach (List<IPlayerContext> value in m_AllTeamPlayers.Values)
		{
			foreach (IPlayerContext item in value)
			{
				if (item.IsAi())
				{
					CfHostedAiAgent cfHostedAiAgent = item as CfHostedAiAgent;
					cfHostedAiAgent.SetProfession(Profession.None);
				}
			}
		}
	}
}
