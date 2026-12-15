using System;
using System.Collections.Generic;
using System.Linq;
using Character;
using ConfigData;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using NeoAi.CaptureFlag;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public class AiSceneController : MonoBehaviour, ISceneContext, CharacterListManager.ICharacterCallbacks, IWeaponAgentCallbacks, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks, MainController.ICharacterTeamIndexChangedCallbacks
{
	protected struct NavNodeFinder
	{
		public Vector3 p;
	}

	internal class NavNodeFinderComparer : IEqualityComparer<NavNodeFinder>
	{
		private float m_Threshold = 1f;

		internal NavNodeFinderComparer(float threshold)
		{
			m_Threshold = threshold;
		}

		bool IEqualityComparer<NavNodeFinder>.Equals(NavNodeFinder x, NavNodeFinder y)
		{
			float num = (x.p.x - y.p.x) * (x.p.x - y.p.x);
			float num2 = (x.p.z - y.p.z) * (x.p.z - y.p.z);
			return num + num2 < m_Threshold * m_Threshold;
		}

		int IEqualityComparer<NavNodeFinder>.GetHashCode(NavNodeFinder obj)
		{
			obj.p.y = 0f;
			return (int)obj.p.magnitude / 5;
		}
	}

	protected bool m_sntObjsDirty = true;

	protected bool m_Registered;

	protected Dictionary<NavMeshTag, ZoneInfo[]> m_SceneNavTagObjs = new Dictionary<NavMeshTag, ZoneInfo[]>(new NavMeshTagComparer());

	protected List<SafeZoneHint> m_SceneSafeZones = new List<SafeZoneHint>();

	protected List<IThrowObjContext> m_RedThrowObjHintZones = new List<IThrowObjContext>();

	protected List<IThrowObjContext> m_BlueThrowObjHintZones = new List<IThrowObjContext>();

	protected Dictionary<AgentId, IPlayerContext> m_PlayerContexts = new Dictionary<AgentId, IPlayerContext>();

	protected Dictionary<int, List<IPlayerContext>> m_AllTeamPlayers = new Dictionary<int, List<IPlayerContext>>();

	protected Dictionary<AgentId, IWeaponContext> m_WeaponContexts = new Dictionary<AgentId, IWeaponContext>();

	protected Dictionary<NavNodeFinder, GraphNode> m_SceneNavNodeFinders = new Dictionary<NavNodeFinder, GraphNode>(new NavNodeFinderComparer(0.9f));

	protected SceneDescriptor m_Desc;

	protected Action<PlayerDescriptor> m_CallbackAfterEnterScene;

	protected Action<PlayerDescriptor> m_CallbackAfterExitScene;

	private const float s_DeadZoneDirGap = 0.5f;

	private float m_DeadZoneDirGap = 0.5f;

	private const float kBarrierZoneGap = 0.5f;

	private float m_BarrierZoneGap = 0.5f;

	private const float kDangerZoneGap = 0.5f;

	private float m_DangerZongGap = 0.5f;

	protected const float s_ActionMapCollect = 0.1f;

	protected float m_ActionMapCollect = 0.1f;

	protected readonly int forecastNavMeshTag = 3;

	private bool m_GizmosTowards = false;

	private bool m_GizmosDeadZone = true;

	private bool m_GizmosVelocity = false;

	private bool m_GizmosAfk = false;

	private Dictionary<Type, Dictionary<string, Delegate>> eventTable;

	protected Dictionary<BehaviorType, int> m_SceneActionMap = new Dictionary<BehaviorType, int>(new BehaviorTypeComparer());

	protected static Dictionary<BehaviorType, int> s_SceneActionMap = new Dictionary<BehaviorType, int>(new BehaviorTypeComparer())
	{
		{
			BehaviorType.FleeSelector,
			3
		},
		{
			BehaviorType.Flee,
			3
		},
		{
			BehaviorType.GrabWeapon,
			3
		},
		{
			BehaviorType.Punch,
			3
		},
		{
			BehaviorType.HeadPunch,
			3
		},
		{
			BehaviorType.AttackSelector,
			4
		}
	};

	public SelectableScene SelectableScene => SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene;

	public GlobalVariables.GameModeType SelcetableSceneGameMode => SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType;

	protected AiSceneController()
	{
		m_Desc = new SceneDescriptor(m_CallbackAfterEnterScene, m_CallbackAfterExitScene);
	}

	protected virtual void Awake()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
			foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
			{
				PlayerAgent agent = allPlayers.aiFacade.Agent;
				m_PlayerContexts.Add(agent.GetDesc().Id, agent);
				allPlayers.AddCharacterTeamIndexChangeCallback(this);
			}
			foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
			{
				GenerateEnemies(playerContext.Value);
			}
		}
		WeaponAgent.AddWeaponAgentCallback(this);
		NeoMeshTagModifier.onNavMeshTagChanged = (Action<NavMeshTag>)Delegate.Combine(NeoMeshTagModifier.onNavMeshTagChanged, new Action<NavMeshTag>(OnNavMeshTagChanged));
	}

	protected virtual void Start()
	{
		RefreshScene();
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
	}

	protected virtual void OnDisable()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
		}
		WeaponAgent.RemoveWeaponAgentCallback(this);
		if (eventTable != null)
		{
			eventTable.Clear();
		}
	}

	private void OnDestroy()
	{
		NeoMeshTagModifier.onNavMeshTagChanged = (Action<NavMeshTag>)Delegate.Remove(NeoMeshTagModifier.onNavMeshTagChanged, new Action<NavMeshTag>(OnNavMeshTagChanged));
	}

	protected virtual void RefreshScene()
	{
		SafeZoneHint[] source = UnityEngine.Object.FindObjectsOfType<SafeZoneHint>();
		m_SceneSafeZones = source.ToList();
		ThrowObjHint[] array = UnityEngine.Object.FindObjectsOfType<ThrowObjHint>();
		m_RedThrowObjHintZones.Clear();
		m_BlueThrowObjHintZones.Clear();
		ThrowObjHint[] array2 = array;
		foreach (ThrowObjHint throwObjHint in array2)
		{
			if (throwObjHint.zone == Zone.BaseCampRed)
			{
				m_RedThrowObjHintZones.Add(throwObjHint);
			}
			else if (throwObjHint.zone == Zone.BaseCampBlue)
			{
				m_BlueThrowObjHintZones.Add(throwObjHint);
			}
		}
		lock (m_SceneNavTagObjs)
		{
			UpdateNavMeshTags();
		}
	}

	protected virtual void UpdateNavMeshTags()
	{
		m_SceneNavTagObjs.Clear();
		NavMeshTag[] array = new NavMeshTag[2]
		{
			NavMeshTag.DeadZone,
			NavMeshTag.Corner
		};
		NavMeshTag[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			NavMeshTag key = array2[i];
			GameObject[] array3 = GameObject.FindGameObjectsWithTag(key.ToString());
			if (array3 != null && array3.Length != 0)
			{
				ZoneInfo[] array4 = new ZoneInfo[array3.Length];
				for (int j = 0; j < array3.Length; j++)
				{
					ZoneInfo zoneInfo = new ZoneInfo
					{
						go = array3[j]
					};
					array4[j] = zoneInfo;
				}
				m_SceneNavTagObjs.Add(key, array4);
			}
			else
			{
				m_SceneNavTagObjs.Add(key, new ZoneInfo[0]);
			}
		}
		m_sntObjsDirty = false;
	}

	public IPlayerContext GetPlayer(AgentId id)
	{
		if (!m_PlayerContexts.ContainsKey(id))
		{
			return null;
		}
		return m_PlayerContexts[id];
	}

	IPlayerContext ISceneContext.GetNearestPlayer(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return null;
		}
		IPlayerContext result = null;
		float num = float.MaxValue;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (player != value)
			{
				float num2 = Vector3.Magnitude(value.GetPosition() - player.GetPosition());
				if (num2 < num)
				{
					num = num2;
					result = value;
				}
			}
		}
		return result;
	}

	IPlayerContext ISceneContext.GetNearestEnemy(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		IPlayerContext result = null;
		if (player == null)
		{
			return null;
		}
		float num = float.MaxValue;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (player != value && IsEnemy(value, player))
			{
				float num2 = Vector3.Magnitude(value.GetPosition() - player.GetPosition());
				if (num2 < num)
				{
					num = num2;
					result = value;
				}
			}
		}
		return result;
	}

	IPlayerContext ISceneContext.GetGrabbingPlayer(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return null;
		}
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (player == value || !value.IsGrabbing(player))
			{
				continue;
			}
			return value;
		}
		return null;
	}

	Vector3 ISceneContext.GetNearestSafeZone(IPlayerContext checker)
	{
		if (m_SceneSafeZones.Count <= 0)
		{
			return Vector3.zero;
		}
		SafeZoneHint safeZoneHint = null;
		float num = float.MaxValue;
		for (int i = 0; i < m_SceneSafeZones.Count; i++)
		{
			if (!UtilityMovement.IntoDeadZone(this, m_SceneSafeZones[i].Position))
			{
				SafeZoneHint safeZoneHint2 = m_SceneSafeZones[i];
				float magnitude = (checker.GetPosition() - safeZoneHint2.transform.position).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					safeZoneHint = safeZoneHint2;
				}
			}
		}
		if (safeZoneHint != null)
		{
			return safeZoneHint.transform.position;
		}
		return Vector3.zero;
	}

	Vector3 ISceneContext.GetSafeZone<T>(IPlayerContext checker, Func<SafeZoneHint, T> keySelector)
	{
		if (m_SceneSafeZones.Count > 0)
		{
			SafeZoneHint safeZoneHint = m_SceneSafeZones[0];
			T val = keySelector(safeZoneHint);
			for (int i = 1; i < m_SceneSafeZones.Count; i++)
			{
				if (!UtilityMovement.IntoDeadZone(this, m_SceneSafeZones[i].Position))
				{
					T val2 = keySelector(m_SceneSafeZones[i]);
					if (val2.CompareTo(val) > 0)
					{
						safeZoneHint = m_SceneSafeZones[i];
						val = val2;
					}
				}
			}
			return safeZoneHint.Position;
		}
		return Vector3.zero;
	}

	Dictionary<AgentId, IPlayerContext> ISceneContext.GetPlayers()
	{
		return m_PlayerContexts;
	}

	void ISceneContext.GetPlayers(IPlayerContext checker, Func<IPlayerContext, IPlayerContext, bool> func, List<IPlayerContext> res)
	{
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (func(checker, value))
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetAttackingMembers(IPlayerContext checker, List<IPlayerContext> res)
	{
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			IHostedCtrlPlayer hostedCtrlPlayer = value as IHostedCtrlPlayer;
			if (IsEnemy(checker, value) && hostedCtrlPlayer.GetAttackTarget() != null && hostedCtrlPlayer.GetAttackTarget().GetId() == checker.GetId())
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetOpponentMembers(Vector3 pos, int teamId, float radius, List<IPlayerContext> res)
	{
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (value.GetTeamId() != teamId && (value.GetPosition() - pos).magnitude < radius)
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetValidWeapons(List<IWeaponContext> res)
	{
		foreach (KeyValuePair<AgentId, IWeaponContext> weaponContext in m_WeaponContexts)
		{
			IWeaponContext value = weaponContext.Value;
			if (!value.IsGrabbed())
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetValidWeapons(Vector3 pos, float radius, List<IWeaponContext> res)
	{
		foreach (KeyValuePair<AgentId, IWeaponContext> weaponContext in m_WeaponContexts)
		{
			IWeaponContext value = weaponContext.Value;
			if (!value.IsGrabbed() && (value.GetPosition() - pos).magnitude < radius)
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetWeapons(Vector3 pos, float radius, List<IWeaponContext> res)
	{
		foreach (KeyValuePair<AgentId, IWeaponContext> weaponContext in m_WeaponContexts)
		{
			IWeaponContext value = weaponContext.Value;
			if ((value.GetPosition() - pos).magnitude < radius)
			{
				res.Add(value);
			}
		}
	}

	void ISceneContext.GetWeapons(List<IWeaponContext> res)
	{
		foreach (KeyValuePair<AgentId, IWeaponContext> weaponContext in m_WeaponContexts)
		{
			res.Add(weaponContext.Value);
		}
	}

	int ISceneContext.GetTeamCount(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (!value.IsEnemy(player))
			{
				num++;
			}
		}
		return num;
	}

	int ISceneContext.GetOpponentCount(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (value.IsEnemy(player))
			{
				num++;
			}
		}
		return num;
	}

	int ISceneContext.GetTeamAliveCount(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (!value.IsEnemy(player) && value.IsAlive())
			{
				num++;
			}
		}
		return num;
	}

	int ISceneContext.GetOpponentAliveCount(AgentId id)
	{
		IPlayerContext player = GetPlayer(id);
		if (player == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (value.IsEnemy(player) && value.IsAlive())
			{
				num++;
			}
		}
		return num;
	}

	int ISceneContext.GetPlayerLayer(AgentId id)
	{
		throw new NotImplementedException();
	}

	public virtual float GetSceneHeight(Vector3 point)
	{
		return m_Desc.HeightField.Height(point);
	}

	NavMeshTag ISceneContext.GetSceneMeshTag(Vector3 point)
	{
		AstarPath active = AstarPath.active;
		if (active == null)
		{
			return NavMeshTag.Error;
		}
		if (!(active.graphs[0] is RecastGraph recastGraph))
		{
			return NavMeshTag.Error;
		}
		NavmeshTile navmeshTile = recastGraph.GetTiles()[0];
		if (navmeshTile == null)
		{
			return NavMeshTag.Error;
		}
		NNInfo nearest = active.GetNearest(point);
		if (nearest.node == null)
		{
			return NavMeshTag.Error;
		}
		return (NavMeshTag)Enum.ToObject(typeof(NavMeshTag), nearest.node.Tag);
	}

	TriangleMeshNode ISceneContext.GetSceneMeshNode(Vector3 point)
	{
		AstarPath active = AstarPath.active;
		if (active == null)
		{
			return null;
		}
		if (!(active.graphs[0] is RecastGraph recastGraph))
		{
			return null;
		}
		NavmeshTile navmeshTile = recastGraph.GetTiles()[0];
		if (navmeshTile == null)
		{
			return null;
		}
		NNInfo nearest = active.GetNearest(point);
		if (nearest.node == null)
		{
			return null;
		}
		return nearest.node as TriangleMeshNode;
	}

	public bool IsPathPossible(Vector3 worldPos)
	{
		TriangleMeshNode node = null;
		return IsPathPossible(worldPos, ref node);
	}

	public virtual bool IsPathPossible(Vector3 worldPos, ref TriangleMeshNode node)
	{
		NavNodeFinder key = default(NavNodeFinder);
		key.p = worldPos;
		if (m_SceneNavNodeFinders.ContainsKey(key))
		{
			GraphNode graphNode = m_SceneNavNodeFinders[key];
			node = graphNode as TriangleMeshNode;
			if (node != null)
			{
				return true;
			}
			if (graphNode is PointNode)
			{
				return true;
			}
			return false;
		}
		bool result = PathUtilities.IsNeoPathPossible(worldPos, ref node);
		m_SceneNavNodeFinders.Add(key, node);
		return result;
	}

	IEnumerable<TriangleMeshNode> ISceneContext.GetSceneNavMeshNodes(Bounds boundBox)
	{
		AstarPath active = AstarPath.active;
		if (active == null)
		{
			return null;
		}
		if (!(active.graphs[0] is RecastGraph recastGraph))
		{
			return null;
		}
		NavmeshTile navmeshTile = recastGraph.GetTiles()[0];
		if (navmeshTile == null)
		{
			return null;
		}
		GraphExtractorObject graphExtractorObject = new GraphExtractorObject(boundBox);
		graphExtractorObject.modifyTag = false;
		graphExtractorObject.setTag = forecastNavMeshTag;
		graphExtractorObject.updatePhysics = false;
		graphExtractorObject.trackChangedNodes = true;
		NavMeshGraph.UpdateArea(graphExtractorObject, navmeshTile);
		if (graphExtractorObject.changedNodes == null)
		{
			return null;
		}
		return graphExtractorObject.changedNodes.Cast<TriangleMeshNode>();
	}

	public bool IsEnemy(IPlayerContext a, IPlayerContext b)
	{
		return a.GetTeamId() != b.GetTeamId();
	}

	public virtual IEnumerable<BoundBoxCheckResult> GetBoundBoxResults(NavMeshTag navMeshTag, Vector3 hostPos, float radius)
	{
		List<BoundBoxCheckResult> list = new List<BoundBoxCheckResult>();
		int validlen = 0;
		((ISceneContext)this).GetBoundBoxResults(navMeshTag, hostPos, list, ref validlen);
		return list;
	}

	private ZoneInfo[] GetObjectsWithNavMeshTag(NavMeshTag navMeshTag)
	{
		lock (m_SceneNavTagObjs)
		{
			if (m_SceneNavTagObjs.ContainsKey(navMeshTag) && m_sntObjsDirty)
			{
				m_SceneNavTagObjs.Remove(navMeshTag);
			}
			if (!m_SceneNavTagObjs.ContainsKey(navMeshTag))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(navMeshTag.ToString());
				if (array != null && array.Length != 0)
				{
					ZoneInfo[] array2 = new ZoneInfo[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						ZoneInfo zoneInfo = new ZoneInfo
						{
							go = array[i]
						};
						array2[i] = zoneInfo;
					}
					m_SceneNavTagObjs.Add(navMeshTag, array2);
				}
				else
				{
					m_SceneNavTagObjs.Add(navMeshTag, new ZoneInfo[0]);
				}
			}
			m_sntObjsDirty = false;
		}
		return m_SceneNavTagObjs[navMeshTag];
	}

	void ISceneContext.GetBoundBoxResults(NavMeshTag navMeshTag, Vector3 hostPos, List<BoundBoxCheckResult> res, ref int validlen)
	{
		ZoneInfo[] objectsWithNavMeshTag = GetObjectsWithNavMeshTag(navMeshTag);
		if (res.Count < objectsWithNavMeshTag.Length)
		{
			res.Resize(objectsWithNavMeshTag.Length);
		}
		validlen = 0;
		for (int i = 0; i < objectsWithNavMeshTag.Length; i++)
		{
			GameObject go = objectsWithNavMeshTag[i].go;
			if (!(go == null) && !(go.transform == null))
			{
				res.ElementAt(validlen++).Init(go.transform, hostPos);
			}
		}
	}

	bool ISceneContext.GetDeadZoneInfo(Vector3 pos, ref float distance, ref Vector3 direction)
	{
		distance = float.MaxValue;
		direction = Vector3.zero;
		ZoneInfo[] objectsWithNavMeshTag = GetObjectsWithNavMeshTag(NavMeshTag.DeadZone);
		for (int i = 0; i < objectsWithNavMeshTag.Length; i++)
		{
			GameObject go = objectsWithNavMeshTag[i].go;
			if (go != null)
			{
				Transform transform = go.transform;
				Bounds bounds = default(Bounds);
				bounds.center = Vector3.zero;
				bounds.size = transform.lossyScale;
				Bounds bounds2 = bounds;
				Vector3 vector = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
				if (bounds2.Contains(vector))
				{
					return true;
				}
				Vector3 vector2 = bounds2.ClosestPoint(vector);
				Vector3 vector3 = vector2 - vector;
				float magnitude = vector3.magnitude;
				if (magnitude < distance)
				{
					distance = magnitude;
					Vector3 vector4 = (transform.localToWorldMatrix * new Vector4(vector3.normalized.x, vector3.normalized.y, vector3.normalized.z, 0f)).normalized;
					direction = vector4;
				}
			}
		}
		return false;
	}

	bool ISceneContext.GetBarrierZoneInfo(Vector3 pos, Vector3 towards, ref float intensity)
	{
		float num = float.MaxValue;
		BarrierHint barrierHint = null;
		ZoneInfo[] objectsWithNavMeshTag = GetObjectsWithNavMeshTag(NavMeshTag.Barrier);
		for (int i = 0; i < objectsWithNavMeshTag.Length; i++)
		{
			GameObject go = objectsWithNavMeshTag[i].go;
			if (!(go != null))
			{
				continue;
			}
			Transform transform = go.transform;
			Bounds bounds = default(Bounds);
			bounds.center = Vector3.zero;
			bounds.size = transform.lossyScale;
			Bounds bounds2 = bounds;
			Vector3 vector = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
			BarrierHint component = go.GetComponent<BarrierHint>();
			if (bounds2.Contains(vector))
			{
				if (component != null)
				{
					intensity = Vector3.Dot(component.hintDirection, towards.normalized);
					intensity *= -1f;
				}
				return true;
			}
			Vector3 vector2 = bounds2.ClosestPoint(vector);
			float magnitude = (vector2 - vector).magnitude;
			if (magnitude < num)
			{
				num = magnitude;
				barrierHint = component;
			}
		}
		if (barrierHint == null)
		{
			return false;
		}
		intensity = Vector3.Dot(barrierHint.hintDirection, towards.normalized);
		intensity *= -1f;
		return false;
	}

	bool ISceneContext.GetDangerZoneInfo(Vector3 pos)
	{
		ZoneInfo[] objectsWithNavMeshTag = GetObjectsWithNavMeshTag(NavMeshTag.MiddleDangerZone);
		for (int i = 0; i < objectsWithNavMeshTag.Length; i++)
		{
			GameObject go = objectsWithNavMeshTag[i].go;
			if (!(go == null))
			{
				Transform transform = go.transform;
				Bounds bounds = default(Bounds);
				bounds.center = Vector3.zero;
				bounds.size = transform.lossyScale;
				Bounds bounds2 = bounds;
				Vector3 point = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
				if (bounds2.Contains(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	bool ISceneContext.IsInZone(NavMeshTag navMeshTag, Vector3 pos)
	{
		ZoneInfo[] objectsWithNavMeshTag = GetObjectsWithNavMeshTag(navMeshTag);
		if (objectsWithNavMeshTag == null)
		{
			return false;
		}
		for (int i = 0; i < objectsWithNavMeshTag.Length; i++)
		{
			GameObject go = objectsWithNavMeshTag[i].go;
			if (!(go == null))
			{
				Transform transform = go.transform;
				Bounds bounds = default(Bounds);
				bounds.center = Vector3.zero;
				bounds.size = transform.lossyScale;
				Bounds bounds2 = bounds;
				Vector3 point = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse * new Vector4(pos.x, pos.y, pos.z, 1f);
				if (bounds2.Contains(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual void OnCharacterAdded(MainController mainController)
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
		if (!(aiFacade != null))
		{
			return;
		}
		aiFacade.onAiModulePrefabCreated = delegate
		{
			PlayerAgent agent = characterMainController.aiFacade.Agent;
			agent.EnterScene(characterMainController, this, m_CallbackAfterEnterScene);
			if (m_PlayerContexts.Keys.Contains(agent.GetDesc().Id))
			{
				throw new Exception("agent error for same id = " + agent.GetDesc().Id);
			}
			m_PlayerContexts.Add(agent.GetDesc().Id, agent);
			GenerateEnemies(agent);
			ApplyMainControllerToEnemies(mainController);
			mainController.AddCharacterTeamIndexChangeCallback(this);
			if (!m_AllTeamPlayers.TryGetValue(agent.GetTeamId(), out var value))
			{
				value = new List<IPlayerContext>();
				m_AllTeamPlayers.Add(agent.GetTeamId(), value);
			}
			value.Add(agent);
		};
	}

	public virtual void OnCharacterRemoved(MainController mainController)
	{
		if (m_Desc == null)
		{
			throw new NullReferenceException("SceneDescriptor null");
		}
		if (mainController == null)
		{
			throw new NullReferenceException("MainController null");
		}
		if (mainController.aiFacade == null)
		{
			return;
		}
		PlayerAgent agent = mainController.aiFacade.Agent;
		if (agent == null)
		{
			return;
		}
		if (agent != null)
		{
			agent.ExitScene(mainController, this, m_CallbackAfterExitScene);
		}
		PlayerDescriptor desc = agent.GetDesc();
		AgentId id = desc.Id;
		m_PlayerContexts.Remove(id);
		if (m_AllTeamPlayers.TryGetValue(agent.GetTeamId(), out var value))
		{
			value.Remove(agent);
		}
		IPlayerContext player = GetPlayer(id);
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			playerContext.Value.RemoveEnemy(player);
		}
		mainController.RemoveCharacterTeamIndexChangeCallback(this);
	}

	protected virtual void Update()
	{
		if (SingletonMonoBehaviour<BaseGameController>.singleton == null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode)
		{
			return;
		}
		if (AstarPath.active != null && AstarPath.active.data != null && AstarPath.active.data.recastGraph != null && AstarPath.active.data.recastGraph.heightField != null && m_Desc != null)
		{
			m_Desc.HeightField = AstarPath.active.data.recastGraph.heightField;
		}
		if (m_DeadZoneDirGap > 0f)
		{
			m_DeadZoneDirGap -= Time.deltaTime;
			if (m_DeadZoneDirGap < 0f)
			{
				m_DeadZoneDirGap = 0.5f;
				HandleCounter_CalcualteDeadZone();
			}
		}
		if (m_BarrierZoneGap > 0f)
		{
			m_BarrierZoneGap -= Time.deltaTime;
			if (m_BarrierZoneGap < 0f)
			{
				m_BarrierZoneGap = 0.5f;
				HandleCounter_CalcualteBarrierZone();
			}
		}
		if (m_DangerZongGap > 0f)
		{
			m_DangerZongGap -= Time.deltaTime;
			if (m_DangerZongGap < 0f)
			{
				m_DangerZongGap = 0.5f;
				HandleCounter_CalcualteMiddleDangerZone();
			}
		}
		if (m_ActionMapCollect > 0f)
		{
			m_ActionMapCollect -= Time.deltaTime;
			if (m_ActionMapCollect < 0f)
			{
				m_ActionMapCollect = 0.1f;
				HandleCounter_CalcualteActionMap();
			}
		}
	}

	private void HandleCounter_CalcualteDeadZone()
	{
		Dictionary<AgentId, IPlayerContext> players = ((ISceneContext)this).GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players.Where((KeyValuePair<AgentId, IPlayerContext> keyValuePair) => keyValuePair.Value.IsAlive()))
		{
			item.Value.CalcaulteDeadZoneInfo(this);
		}
	}

	private void HandleCounter_CalcualteBarrierZone()
	{
		Dictionary<AgentId, IPlayerContext> players = ((ISceneContext)this).GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players.Where((KeyValuePair<AgentId, IPlayerContext> keyValuePair) => keyValuePair.Value.IsAlive()))
		{
			item.Value.CalcaulteBarrierZoneInfo(this);
		}
	}

	private void HandleCounter_CalcualteMiddleDangerZone()
	{
		Dictionary<AgentId, IPlayerContext> players = ((ISceneContext)this).GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players.Where((KeyValuePair<AgentId, IPlayerContext> keyValuePair) => keyValuePair.Value.IsAlive()))
		{
			item.Value.CalcaulteDangerZoneInfo(this);
		}
	}

	void IWeaponAgentCallbacks.OnWeaponAgentEnter(WeaponAgent weapon)
	{
		if (m_WeaponContexts.ContainsKey(weapon.Desc.Id))
		{
			throw new Exception("Repeat weapon id");
		}
		m_WeaponContexts.Add(weapon.Desc.Id, weapon);
	}

	void IWeaponAgentCallbacks.OnWeaponAgentExit(WeaponAgent weapon)
	{
		if (m_WeaponContexts.ContainsKey(weapon.Desc.Id))
		{
			m_WeaponContexts.Remove(weapon.Desc.Id);
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		RefreshScene();
	}

	public virtual bool IsSceneReachable(PlayerAgent src, PlayerAgent target)
	{
		return !target.IsDeadZone();
	}

	public virtual bool IsSceneReachable(PlayerAgent src, WeaponAgent target)
	{
		Vector3 dir = Vector3.one;
		float dis = 0f;
		bool flag = UtilityMovement.IntoDeadZone(this, target.GetPosition(), ref dis, ref dir);
		bool flag2 = UtilityMovement.IntoDangerZone(NavMeshTag.MiddleDangerZone, this, target.GetPosition());
		return !flag && !flag2;
	}

	public virtual bool IsSceneDangerZone(IPlayerContext player, NavMeshTag dangerTag)
	{
		return UtilityMovement.IntoDangerZone(dangerTag, this, player.GetPosition());
	}

	public virtual bool IsSceneBarrierZone(Vector3 worldPos)
	{
		float intensity = 0f;
		return UtilityMovement.IntoBarrierZone(this, worldPos, Vector3.one, ref intensity);
	}

	protected void OnNavMeshTagChanged(NavMeshTag tag)
	{
		m_sntObjsDirty = true;
	}

	public static Map SceneEnum(string sceneName = "")
	{
		string text = PathUtilities.AssetBoundSceneFixPath(sceneName);
		if (text.Contains("ichiban"))
		{
			return Map.Ichiban;
		}
		if (text.Contains("subway"))
		{
			return Map.Subway;
		}
		if (text.Contains("submarine"))
		{
			return Map.RedOctober;
		}
		if (text.Contains("brokenarrow"))
		{
			return Map.XYB35;
		}
		if (text.Contains("shockwave"))
		{
			return Map.ShockWave;
		}
		if (text.Contains("steamtrainrush"))
		{
			return Map.SteamTrain;
		}
		return Map.Unknown;
	}

	public virtual void OnDrawGizmos()
	{
	}

	private void GenerateEnemies(IPlayerContext playerContext)
	{
		if (playerContext == null)
		{
			return;
		}
		int teamId = playerContext.GetTeamId();
		if (teamId == 0)
		{
			return;
		}
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext2 in m_PlayerContexts)
		{
			IPlayerContext value = playerContext2.Value;
			if (value != playerContext)
			{
				int teamId2 = value.GetTeamId();
				if (teamId2 != 0 && teamId2 != teamId)
				{
					playerContext.AddEnemy(playerContext2.Value);
				}
			}
		}
	}

	private void ApplyMainControllerToEnemies(MainController mainController)
	{
		int teamIndex = mainController.teamIndex;
		if (teamIndex == 0)
		{
			return;
		}
		IPlayerContext player = GetPlayer(mainController.aiFacade.Agent.GetDesc().Id);
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			if (value != player)
			{
				int teamId = value.GetTeamId();
				if (teamId != 0 && teamId != teamIndex)
				{
					value.AddEnemy(player);
				}
			}
		}
	}

	private void RegisterEvent(string name, Delegate handler)
	{
		if (eventTable == null)
		{
			eventTable = new Dictionary<Type, Dictionary<string, Delegate>>();
		}
		if (!eventTable.TryGetValue(handler.GetType(), out var value))
		{
			value = new Dictionary<string, Delegate>();
			eventTable.Add(handler.GetType(), value);
		}
		if (value.TryGetValue(name, out var value2))
		{
			value[name] = Delegate.Combine(value2, handler);
		}
		else
		{
			value.Add(name, handler);
		}
	}

	public void RegisterEvent(string name, Action handler)
	{
		RegisterEvent(name, (Delegate)handler);
	}

	public void RegisterEvent<T>(string name, Action<T> handler)
	{
		RegisterEvent(name, (Delegate)handler);
	}

	public void RegisterEvent<T, U>(string name, Action<T, U> handler)
	{
		RegisterEvent(name, (Delegate)handler);
	}

	public void RegisterEvent<T, U, V>(string name, Action<T, U, V> handler)
	{
		RegisterEvent(name, (Delegate)handler);
	}

	private Delegate GetDelegate(string name, Type type)
	{
		if (eventTable != null && eventTable.TryGetValue(type, out var value) && value.TryGetValue(name, out var value2))
		{
			return value2;
		}
		return null;
	}

	public void SendEvent(string name)
	{
		if (GetDelegate(name, typeof(Action)) is Action action)
		{
			action();
		}
	}

	public void SendEvent<T>(string name, T arg1)
	{
		if (GetDelegate(name, typeof(Action<T>)) is Action<T> action)
		{
			action(arg1);
		}
	}

	public void SendEvent<T, U>(string name, T arg1, U arg2)
	{
		if (GetDelegate(name, typeof(Action<T, U>)) is Action<T, U> action)
		{
			action(arg1, arg2);
		}
	}

	public void SendEvent<T, U, V>(string name, T arg1, U arg2, V arg3)
	{
		if (GetDelegate(name, typeof(Action<T, U, V>)) is Action<T, U, V> action)
		{
			action(arg1, arg2, arg3);
		}
	}

	private void UnregisterEvent(string name, Delegate handler)
	{
		if (eventTable != null && eventTable.TryGetValue(handler.GetType(), out var value) && value.TryGetValue(name, out var value2))
		{
			value[name] = Delegate.Remove(value2, handler);
		}
	}

	public void UnregisterEvent(string name, Action handler)
	{
		UnregisterEvent(name, (Delegate)handler);
	}

	public void UnregisterEvent<T>(string name, Action<T> handler)
	{
		UnregisterEvent(name, (Delegate)handler);
	}

	public void UnregisterEvent<T, U>(string name, Action<T, U> handler)
	{
		UnregisterEvent(name, (Delegate)handler);
	}

	public void UnregisterEvent<T, U, V>(string name, Action<T, U, V> handler)
	{
		UnregisterEvent(name, (Delegate)handler);
	}

	protected bool IsBehaviorSensitiveInActionMap(BehaviorType behavior)
	{
		return s_SceneActionMap.ContainsKey(behavior);
	}

	private void ActiveBehaviorActionMap(BehaviorType behavior)
	{
		if (IsBehaviorSensitiveInActionMap(behavior))
		{
			if (!m_SceneActionMap.ContainsKey(behavior))
			{
				m_SceneActionMap.Add(behavior, 0);
			}
			m_SceneActionMap[behavior] += 1;
		}
	}

	private void ResetBehaviorActionMap(BehaviorType behavior)
	{
		if (IsBehaviorSensitiveInActionMap(behavior))
		{
			if (!m_SceneActionMap.ContainsKey(behavior))
			{
				m_SceneActionMap.Add(behavior, 0);
			}
			m_SceneActionMap[behavior] = 0;
		}
	}

	bool ISceneContext.IsBehaviorValidInActionMap(IPlayerContext agent, BehaviorType behavior)
	{
		if (!IsBehaviorSensitiveInActionMap(behavior))
		{
			return true;
		}
		if (!m_SceneActionMap.ContainsKey(behavior))
		{
			m_SceneActionMap.Add(behavior, 0);
		}
		if (agent.IsBehaviorUsing(behavior))
		{
			PlayerAgent playerAgent = agent as PlayerAgent;
			bool isUsing = false;
			float num = playerAgent.DurationUtility(behavior, ref isUsing);
			float num2 = -100f;
			int num3 = 0;
			foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
			{
				PlayerAgent playerAgent2 = playerContext.Value as PlayerAgent;
				if (playerAgent.GetId() == playerAgent2.GetId())
				{
					continue;
				}
				isUsing = false;
				float num4 = playerAgent2.DurationUtility(behavior, ref isUsing);
				if (isUsing && playerAgent2.GetCharacterBasicState() != 0)
				{
					num3++;
					if (num4 > num2)
					{
						num2 = num4;
					}
				}
			}
			if (num > num2 && num3 > s_SceneActionMap[behavior])
			{
				return false;
			}
			return true;
		}
		int num5 = s_SceneActionMap[behavior];
		int num6 = m_SceneActionMap[behavior];
		return num6 < num5;
	}

	protected virtual void HandleCounter_CalcualteActionMap()
	{
		foreach (KeyValuePair<BehaviorType, int> item in s_SceneActionMap)
		{
			BehaviorType key = item.Key;
			ResetBehaviorActionMap(key);
			foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
			{
				IPlayerContext value = playerContext.Value;
				if (value.IsBehaviorUsing(key))
				{
					ActiveBehaviorActionMap(key);
				}
			}
		}
	}

	void MainController.ICharacterTeamIndexChangedCallbacks.OnCharacterTeamIndexChanged(MainController mainController, int newTeamIndex)
	{
		IPlayerContext player = GetPlayer(mainController.aiFacade.Agent.GetDesc().Id);
		GenerateEnemies(player);
		ApplyMainControllerToEnemies(mainController);
	}
}
