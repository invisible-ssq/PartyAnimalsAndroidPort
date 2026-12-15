using System.Collections.Generic;
using Character;
using Replay;
using UnityEngine;

public class ShoppingBag : BaseRecycleMonitor
{
	public Dictionary<MainController, int> team1GrabDictionary = new Dictionary<MainController, int>();

	public Dictionary<MainController, int> team2GrabDictionary = new Dictionary<MainController, int>();

	public Dictionary<MainController, int> team1UngrabDictionary = new Dictionary<MainController, int>();

	public Dictionary<MainController, int> team2UngrabDictionary = new Dictionary<MainController, int>();

	private Transform m_RecycleTarget;

	public bool respawnAtStartPos = true;

	public List<Transform> movableParts = new List<Transform>();

	private List<Vector3> m_OrigLocalPos = new List<Vector3>();

	private List<Quaternion> m_OrigLocalRot = new List<Quaternion>();

	public int point;

	private float m_OffPlayAreaTimer;

	private readonly Vector3 m_HidePosition = new Vector3(-50f, 0f, 0f);

	public int collidersInTrigger;

	public Transform recycleTarget
	{
		get
		{
			return m_RecycleTarget;
		}
		set
		{
			m_RecycleTarget = value;
			if (m_RecycleTarget != null)
			{
				respawnPosition = m_RecycleTarget.position;
				respawnRotation = m_RecycleTarget.rotation;
			}
		}
	}

	public Vector3 respawnPosition { get; set; }

	public Quaternion respawnRotation { get; set; }

	public int offPlayAreaCounter { get; set; }

	public override void Awake()
	{
		base.Awake();
		respawnPosition = base.transform.position;
		respawnRotation = base.transform.rotation;
		if (movableParts.Count == 0)
		{
			movableParts.Add(base.transform);
		}
		for (int i = 0; i < movableParts.Count; i++)
		{
			m_OrigLocalPos.Add(movableParts[i].localPosition);
			m_OrigLocalRot.Add(movableParts[i].localRotation);
			movableParts[i].gameObject.AddComponent<ShoppingBagChild>().rootBag = this;
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.recyclePointTransform != null)
		{
			base.recyclePos = SingletonMonoBehaviour<BaseGameController>.singleton.recyclePointTransform.position;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || base.waitingToRecycle || offPlayAreaCounter <= 0)
		{
			return;
		}
		m_OffPlayAreaTimer += Time.deltaTime;
		if (!(m_OffPlayAreaTimer > 20f))
		{
			return;
		}
		PlayDissolveEffect();
		onDissolveEffectFinished = delegate
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.AddJob(0.1f, delegate
			{
				ResetShoppingBagPosTo(respawnPosition);
				PlayAppearEffect();
			});
		};
	}

	public void UngrabAll()
	{
		foreach (Transform movablePart in movableParts)
		{
			List<MainController> list = new List<MainController>();
			if (m_GrabbingChars != null)
			{
				foreach (MainController key in m_GrabbingChars.Keys)
				{
					list.Add(key);
				}
			}
			foreach (MainController item in list)
			{
				item.ForceUngrabAll();
			}
		}
	}

	protected override void MoveToRecyclePos()
	{
		UngrabAll();
		ResetShoppingBagPosTo(base.recyclePos);
	}

	public void ResetShoppingBagPosTo(Vector3 pos)
	{
		Debug.Log($"[ShoppingBag] ResetShoppingBagPosTo pos:{pos}");
		UngrabAll();
		for (int i = 0; i < movableParts.Count; i++)
		{
			movableParts[i].localPosition = m_OrigLocalPos[i];
			movableParts[i].localRotation = m_OrigLocalRot[i];
			Rigidbody component = movableParts[i].GetComponent<Rigidbody>();
			if (component != null)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
			}
		}
		base.transform.position = pos;
	}

	public MainController GetLastGrabedCharacter(int teamIndex)
	{
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		switch (teamIndex)
		{
		case 1:
			dictionary = team1GrabDictionary;
			dictionary2 = team1UngrabDictionary;
			break;
		case 2:
			dictionary = team2GrabDictionary;
			dictionary2 = team2UngrabDictionary;
			break;
		default:
			return null;
		}
		MainController mainController = null;
		int num = int.MaxValue;
		foreach (KeyValuePair<MainController, int> item in dictionary)
		{
			if (item.Key != null && item.Value < num)
			{
				num = item.Value;
				mainController = item.Key;
			}
		}
		if (mainController != null)
		{
			return mainController;
		}
		num = int.MinValue;
		foreach (KeyValuePair<MainController, int> item2 in dictionary2)
		{
			if (item2.Key != null && item2.Value > num)
			{
				mainController = item2.Key;
				num = item2.Value;
			}
		}
		return mainController;
	}

	protected override void OnCharacterGrab(MainController mainController)
	{
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		if (mainController.teamIndex == 1)
		{
			dictionary = team1GrabDictionary;
			dictionary2 = team1UngrabDictionary;
		}
		else if (mainController.teamIndex == 2)
		{
			dictionary = team2GrabDictionary;
			dictionary2 = team2UngrabDictionary;
		}
		if (dictionary != null)
		{
			if (dictionary.ContainsKey(mainController))
			{
				dictionary[mainController] = Time.frameCount;
			}
			else
			{
				dictionary.Add(mainController, Time.frameCount);
			}
		}
		dictionary2?.Remove(mainController);
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		if (mainController.teamIndex == 1)
		{
			dictionary = team1GrabDictionary;
			dictionary2 = team1UngrabDictionary;
		}
		else if (mainController.teamIndex == 2)
		{
			dictionary = team2GrabDictionary;
			dictionary2 = team2UngrabDictionary;
		}
		dictionary?.Remove(mainController);
		if (dictionary2 != null)
		{
			if (dictionary2.ContainsKey(mainController))
			{
				dictionary2[mainController] = Time.frameCount;
			}
			else
			{
				dictionary2.Add(mainController, Time.frameCount);
			}
		}
	}
}
