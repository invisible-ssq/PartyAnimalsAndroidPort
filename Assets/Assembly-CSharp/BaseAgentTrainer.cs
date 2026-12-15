using System.Collections.Generic;
using Character;
using Unity.Barracuda;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public abstract class BaseAgentTrainer : SingletonMonoBehaviour<BaseAgentTrainer>
{
	public enum ResultType
	{
		Succeed,
		Failed
	}

	public enum TrainMode
	{
		Default,
		Heuristic,
		Demonstration
	}

	public struct ZoneResult
	{
		public bool isInZone;

		public Vector3 offset;
	}

	public const string kHeadbuttAgentName = "HeadbuttAgent";

	public const string kPunchAgentName = "PunchAgent";

	public const string kGrabAgentName = "GrabAgent";

	public const string kKickAgentName = "KickAgent";

	public const string kGotoPosAgentName = "GotoPosAgent";

	public const string kLastStandAgentName = "LastStandAgent";

	public const string kLastStandCompeteAgentName = "LastStandCompeteAgent";

	public const float kSucceedReward = 1f;

	public const float kFailedReward = -1f;

	public float spawnCharacterHeight = 1f;

	protected const float kRangeSize = 5f;

	private Dictionary<string, HashSet<Transform>> tagTransformSet = new Dictionary<string, HashSet<Transform>>();

	public TrainMode trainMode = TrainMode.Default;

	public GameObject characterPrefab;

	public GameObject agentPrefab;

	public NNModel resultModel;

	protected bool m_IsEpisodeRunning = true;

	protected virtual float m_RewardPerAction => -0.001f;

	protected bool isTrainingMode { get; private set; }

	public abstract PartyAnimalsAgent.AgentType agentType { get; }

	protected override void Awake()
	{
		base.Awake();
		if (Academy.Instance.IsCommunicatorOn)
		{
			isTrainingMode = true;
		}
	}

	public ZoneResult GetZoneResult(string tag, Vector3 characterPos)
	{
		ZoneResult result = default(ZoneResult);
		if (!tagTransformSet.TryGetValue(tag, out var value))
		{
			value = new HashSet<Transform>();
			tagTransformSet.Add(tag, value);
			GameObject[] array = GameObject.FindGameObjectsWithTag(tag);
			foreach (GameObject gameObject in array)
			{
				value.Add(gameObject.transform);
			}
		}
		float num = float.MaxValue;
		Vector3 offset = Vector3.zero;
		foreach (Transform item in value)
		{
			Bounds bounds = default(Bounds);
			bounds.center = Vector3.zero;
			bounds.size = item.lossyScale;
			Bounds bounds2 = bounds;
			Vector3 vector = Matrix4x4.TRS(item.position, item.rotation, Vector3.one).inverse * new Vector4(characterPos.x, characterPos.y, characterPos.z, 1f);
			if (bounds2.Contains(vector))
			{
				result.isInZone = true;
				return result;
			}
			Vector3 vector2 = bounds2.ClosestPoint(vector);
			Vector3 vector3 = vector2 - vector;
			float magnitude = vector3.magnitude;
			if (magnitude < num)
			{
				num = magnitude;
				offset = ((Vector3)(item.localToWorldMatrix * new Vector4(vector3.normalized.x, vector3.normalized.y, vector3.normalized.z, 0f)).normalized).normalized * num;
			}
		}
		result.offset = offset;
		return result;
	}

	protected MainController SpawnCharacter(int localId)
	{
		GameObject gameObject = new GameObject("GamerInfo");
		GamerInfo gamerInfo = gameObject.AddComponent<GamerInfo>();
		gamerInfo.gamerName = $"TestCharacter{localId}";
		gamerInfo.localId = localId;
		GameObject gameObject2 = Object.Instantiate(characterPrefab);
		MainController component = gameObject2.GetComponent<MainController>();
		component.ResetPosition(gameObject2.transform.position + Vector3.left * localId);
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlledCharacter(component);
		gamerInfo.isFirstPlayer = true;
		component.ChangeSoloSkin("Carrot", localId);
		gamerInfo.teamIndex = localId + 1;
		component.gamerInfo = gamerInfo;
		component.readyToPlay = true;
		component.localId = gamerInfo.localId;
		component.index = gamerInfo.localId + 1;
		component.isSelfControlled = true;
		component.isInGame = true;
		component.isPlaying = true;
		if (agentType != PartyAnimalsAgent.AgentType.LastStand && agentType != PartyAnimalsAgent.AgentType.LastStandCompete)
		{
			component.PowerConsumptionSpeedMultiByGameSetting = 0f;
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AutoAssignPlayers(localId + 1);
		}
		return component;
	}

	protected static PartyAnimalsAgent SpawnAgent(GameObject prefab)
	{
		GameObject gameObject = Object.Instantiate(prefab);
		return gameObject.GetComponent<PartyAnimalsAgent>();
	}

	protected static void ResetMainController(MainController mainController, float height)
	{
		float x = Random.Range(-5f, 5f);
		float z = Random.Range(-5f, 5f);
		Vector3 newPos = new Vector3(x, height, z);
		mainController.ResetPosition(newPos);
		mainController.ResetCharacterPose(Vector3.forward, Vector3.up);
	}

	public virtual void OnEpisodeBegin()
	{
	}

	public virtual void CreateCharacterAndAgents()
	{
	}

	protected virtual void AgentsCreateDone()
	{
	}

	public virtual void OnActionReceived(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers, PartyAnimalsAgent.AgentType agentType)
	{
		AddRewardPerAction(partyAnimalsAgent, actionBuffers);
	}

	protected virtual void AddRewardPerAction(PartyAnimalsAgent partyAnimalsAgent, ActionBuffers actionBuffers)
	{
		partyAnimalsAgent.AddReward(m_RewardPerAction);
	}
}
