using System.Collections.Generic;
using Character;
using UnityEngine;

public class TurnInBlue : PropGrabMonitor
{
	public enum TreasureType
	{
		Character,
		GameObject_Instance,
		GameObject_Name
	}

	public enum Team
	{
		RedTeam,
		BlueTeam
	}

	public bool isGrabbed;

	public Team team;

	public int scorePerCharacter;

	public TreasureType treasureType;

	public GameObject targetTreasure;

	public string targetTreasureName;

	public float triggerTime;

	public float disappearTime;

	public float respawnTime;

	public Transform respawnPos;

	private static Vector3 sHidePosition = new Vector3(100f, 100f, 100f);

	private readonly Dictionary<Treasure, float> m_TreasureHoldTimer = new Dictionary<Treasure, float>();

	private readonly Dictionary<MainController, float> m_CharacterHoldTimer = new Dictionary<MainController, float>();

	private readonly List<Treasure> m_TempTreasures = new List<Treasure>();

	private readonly List<MainController> m_TempMainControllers = new List<MainController>();

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		isGrabbed = true;
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		isGrabbed = false;
	}

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		m_TempTreasures.Clear();
		foreach (KeyValuePair<Treasure, float> item in m_TreasureHoldTimer)
		{
			m_TempTreasures.Add(item.Key);
		}
		foreach (Treasure treasure in m_TempTreasures)
		{
			m_TreasureHoldTimer[treasure] += Time.deltaTime;
			if (m_TreasureHoldTimer[treasure] > triggerTime)
			{
				m_TreasureHoldTimer.Remove(treasure);
				treasure.isWaitingForRecycle = true;
				if (team == Team.BlueTeam && treasure.lastTeam2Grab != null && isGrabbed)
				{
					ProtoGameController.singleton?.AddScoreToPlayer(treasure.lastTeam2Grab, treasure.score);
				}
				else
				{
					int teamIndex = ((team == Team.RedTeam) ? 1 : 2);
					ProtoGameController.singleton?.AddScoreToTeam(teamIndex, treasure.score);
				}
				ProtoGameController.singleton?.AddJob(disappearTime, delegate
				{
					treasure.MoveToPos(sHidePosition);
				});
				ProtoGameController.singleton?.AddJob(disappearTime + respawnTime + Time.deltaTime, delegate
				{
					treasure.MoveToPos(treasure.respawnAtStartPos ? treasure.startPos : respawnPos.position);
					treasure.isWaitingForRecycle = false;
				});
			}
		}
		m_TempMainControllers.Clear();
		foreach (KeyValuePair<MainController, float> item2 in m_CharacterHoldTimer)
		{
			m_TempMainControllers.Add(item2.Key);
		}
		foreach (MainController tempMainController in m_TempMainControllers)
		{
			m_CharacterHoldTimer[tempMainController] += Time.deltaTime;
			if (m_CharacterHoldTimer[tempMainController] > triggerTime)
			{
				ProtoGameController.singleton?.AddScoreToPlayer(tempMainController, scorePerCharacter);
				m_CharacterHoldTimer[tempMainController] = 0f;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!IsTargetValid(other.gameObject))
		{
			return;
		}
		if (treasureType == TreasureType.Character)
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			if (component != null && !m_CharacterHoldTimer.ContainsKey(component))
			{
				m_CharacterHoldTimer.Add(component, 0f);
			}
		}
		else
		{
			Treasure component2 = other.GetComponent<Treasure>();
			if (component2 != null && !component2.isWaitingForRecycle)
			{
				m_TreasureHoldTimer.Add(component2, 0f);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!IsTargetValid(other.gameObject))
		{
			return;
		}
		if (treasureType == TreasureType.Character)
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			if (component != null && m_CharacterHoldTimer.ContainsKey(component))
			{
				m_CharacterHoldTimer.Remove(component);
			}
		}
		else
		{
			Treasure component2 = other.GetComponent<Treasure>();
			if (component2 != null && !component2.isWaitingForRecycle && m_TreasureHoldTimer.ContainsKey(component2))
			{
				m_TreasureHoldTimer.Remove(component2);
			}
		}
	}

	private bool IsTargetValid(GameObject other)
	{
		return treasureType switch
		{
			TreasureType.Character => other.name.Contains("GreenHip"), 
			TreasureType.GameObject_Instance => other == targetTreasure, 
			TreasureType.GameObject_Name => other.name.Contains(targetTreasureName), 
			_ => false, 
		};
	}
}
