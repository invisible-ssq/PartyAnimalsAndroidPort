using System.Collections.Generic;
using System.Linq;
using Character;
using Replay;
using UnityEngine;

public class TrainBooster : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public Transform trainTransform;

	public Rigidbody trainRigidbody;

	public TrainFireController trainFireController;

	public TrainNeedleController trainNeedleController;

	public int teamIndex = 0;

	public float coalAccelerationSpeed = 1f;

	public float characterSelfTeamAccSpeed = 0.1f;

	public float characterOpponentTeamAccSpeed = 0.2f;

	private HashSet<TrainBoosterData> m_CoalSetInTrigger = new HashSet<TrainBoosterData>();

	private Dictionary<MainController, List<Collider>> m_CharactersInTriggerDic = new Dictionary<MainController, List<Collider>>();

	private static readonly Vector3 kMinCoalScale = new Vector3(0.3f, 0.3f, 0.3f);

	private ReplayManager m_Manager;

	private bool[] m_IsBoosting_status;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_IsBoosting_status = new bool[GlobalVariables.kReplayFixUpdateLength];
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_Manager.isStartVideoInProgress || m_Manager.isEndVideoInProgress)
		{
			return;
		}
		Coal component = other.GetComponent<Coal>();
		Transform parent = other.transform.parent;
		if (!m_Manager.isReplaying)
		{
			if (component != null)
			{
				TrainBoosterData item = new TrainBoosterData
				{
					coal = component,
					trans = component.GetComponent<Transform>()
				};
				m_CoalSetInTrigger.Add(item);
				component.isInBooster = true;
			}
			if (parent != null)
			{
				MainController component2 = parent.GetComponent<MainController>();
				if (component2 != null)
				{
					if (!m_CharactersInTriggerDic.ContainsKey(component2))
					{
						m_CharactersInTriggerDic.Add(component2, new List<Collider>());
					}
					m_CharactersInTriggerDic[component2].Add(other);
				}
			}
		}
		if (component != null || other.transform.parent != null)
		{
			trainFireController.TriggerBurst();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (m_Manager.isReplaying || m_Manager.isStartVideoInProgress || m_Manager.isEndVideoInProgress)
		{
			return;
		}
		Coal coal = other.GetComponent<Coal>();
		if (coal != null)
		{
			m_CoalSetInTrigger.RemoveWhere((TrainBoosterData data) => data.coal == coal);
			coal.isInBooster = false;
		}
		if (!other.transform.parent)
		{
			return;
		}
		MainController component = other.transform.parent.GetComponent<MainController>();
		if (component != null && m_CharactersInTriggerDic.ContainsKey(component))
		{
			m_CharactersInTriggerDic[component].Remove(other);
			if (m_CharactersInTriggerDic[component].Count == 0)
			{
				m_CharactersInTriggerDic.Remove(component);
			}
		}
	}

	private void GreenFixedUpdate()
	{
		bool flag = false;
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			flag = m_IsBoosting_status[m_Manager.replayCurIdx];
		}
		else
		{
			Vector3 position = trainTransform.position;
			foreach (TrainBoosterData item in m_CoalSetInTrigger)
			{
				if (item.coal.currentAccTime > 0f)
				{
					item.coal.currentAccTime -= Time.fixedUnscaledDeltaTime;
					float num = coalAccelerationSpeed * Time.fixedUnscaledDeltaTime;
					position -= trainTransform.right * num;
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && teamIndex != 0)
					{
						MainController lastGrabbedCharacter = item.coal.grabDataRoot.GetLastGrabbedCharacter(teamIndex);
						if (SingletonMonoBehaviour<TrainScoreController>.singleton != null)
						{
							SingletonMonoBehaviour<TrainScoreController>.singleton.AddScorePoint(lastGrabbedCharacter, num);
						}
					}
				}
				item.trans.localScale = Vector3.Lerp(kMinCoalScale, Vector3.one, item.coal.currentAccTime / item.coal.accTrainTime);
			}
			foreach (KeyValuePair<MainController, List<Collider>> item2 in m_CharactersInTriggerDic.Where((KeyValuePair<MainController, List<Collider>> keyValuePair) => keyValuePair.Key != null && keyValuePair.Key.GetIsCharacterDead()))
			{
				if (item2.Key.teamIndex == teamIndex)
				{
					position -= trainTransform.right * (characterSelfTeamAccSpeed * Time.fixedUnscaledDeltaTime);
				}
				else
				{
					position -= trainTransform.right * (characterOpponentTeamAccSpeed * Time.fixedUnscaledDeltaTime);
				}
			}
			if (position != trainTransform.position)
			{
				flag = true;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
				{
					trainRigidbody.MovePosition(position);
				}
			}
			m_IsBoosting_status[m_Manager.recordIdx] = flag;
		}
		trainFireController.isBoosting = flag;
		trainNeedleController.m_isBoosting = flag;
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
