using System.Collections.Generic;
using System.Linq;
using Character;
using UnityEngine;

public class Treasure : PropGrabMonitor
{
	public enum AddScoreMode
	{
		WhenGrab,
		WhenDelivered
	}

	public AddScoreMode addScoreMode;

	public bool respawnAtStartPos;

	public int score;

	public float triggerInterval;

	public bool forceOneManGrab;

	private readonly Dictionary<MainController, float> m_HoldTimeCounter = new Dictionary<MainController, float>();

	private Rigidbody m_Rigidbody;

	private readonly List<MainController> m_Temp = new List<MainController>();

	public MainController lastTeam1Grab;

	public MainController lastTeam2Grab;

	public Vector3 startPos { get; set; }

	public bool isWaitingForRecycle { get; set; }

	public void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
			return;
		}
		startPos = base.transform.position;
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (addScoreMode == AddScoreMode.WhenDelivered || m_GrabbingChars.Count == 0 || (forceOneManGrab && m_GrabbingChars.Count > 1))
		{
			return;
		}
		foreach (MainController item in m_HoldTimeCounter.Keys.ToList())
		{
			m_HoldTimeCounter[item] += Time.deltaTime;
			if (m_HoldTimeCounter[item] > triggerInterval)
			{
				ProtoGameController.singleton?.AddScoreToPlayer(item, score);
				m_HoldTimeCounter[item] = 0f;
			}
		}
	}

	public void MoveToPos(Vector3 pos)
	{
		UngrabAll();
		Transform root = base.transform.root;
		Rigidbody[] componentsInChildren = root.GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody rigidbody in componentsInChildren)
		{
			rigidbody.velocity = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
			rigidbody.transform.localPosition = Vector3.zero;
		}
		root.position = pos;
		root.rotation = Quaternion.identity;
	}

	public void UngrabAll()
	{
		m_Temp.Clear();
		foreach (KeyValuePair<MainController, float> item in m_HoldTimeCounter)
		{
			m_Temp.Add(item.Key);
		}
		foreach (MainController item2 in m_Temp)
		{
			item2.ForceUngrabAll();
		}
		if (m_Rigidbody != null)
		{
			m_Rigidbody.velocity = Vector3.zero;
		}
	}

	protected override void OnCharacterGrab(MainController mainController)
	{
		if (!m_HoldTimeCounter.ContainsKey(mainController))
		{
			m_HoldTimeCounter.Add(mainController, 0f);
		}
		if (mainController.teamIndex == 1)
		{
			lastTeam1Grab = mainController;
		}
		else if (mainController.teamIndex == 2)
		{
			lastTeam2Grab = mainController;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		if (m_HoldTimeCounter.ContainsKey(mainController))
		{
			m_HoldTimeCounter.Remove(mainController);
		}
	}

	public override void HitByImplement(GameObject JBONLOIBMHG, AttackType NIJADKPHCFE, WeaponType CLDGDOCLNFK, Vector3 JBNBMNDJNIP)
	{
		MainController component = JBONLOIBMHG.GetComponent<MainController>();
		if (component.teamIndex == 1)
		{
			lastTeam1Grab = component;
		}
		else if (component.teamIndex == 2)
		{
			lastTeam2Grab = component;
		}
	}
}
