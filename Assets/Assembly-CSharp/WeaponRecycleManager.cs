using System.Collections.Generic;
using ConfigData;
using Replay;
using UnityEngine;

public class WeaponRecycleManager : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	private const float kMoveBombTime = 5.5f;

	private const float kMoveToRecyclePosTime = 6.5f;

	private List<WeaponState> m_ArchivedWeaponList = new List<WeaponState>();

	private List<WeaponState> m_AvailableWeaponList = new List<WeaponState>();

	private WeaponState m_WeaponStateInUse;

	private BaseSceneConfig m_Config;

	private bool m_IsCounting = false;

	private float m_CountingTime = 0f;

	private float m_CountingLastTime = 0f;

	public List<WeaponType> weaponsToSpawn = new List<WeaponType>();

	public float spawnHeight;

	private Transform[] m_ChildTrans;

	public Transform[] childTrans
	{
		get
		{
			if (m_ChildTrans == null)
			{
				m_ChildTrans = GetComponentsInChildren<Transform>();
			}
			return m_ChildTrans;
		}
		set
		{
			m_ChildTrans = value;
		}
	}

	public Vector3 weaponSpawnPosition => childTrans[Random.Range(0, childTrans.Length)].position + new Vector3(0f, spawnHeight, 0f);

	private void Awake()
	{
		childTrans = GetComponentsInChildren<Transform>();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.Training || SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.Demonstration)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		if (BoltNetwork.isClient || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			return;
		}
		if (SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null)
		{
			m_Config = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		}
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		foreach (WeaponType item in weaponsToSpawn)
		{
			Vector3 recycleWeaponPosition = m_Config.recycleWeaponPosition;
			ConfigData.Weapon weaponData = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetWeaponBy(item.ToString());
			if (weaponData == null)
			{
				continue;
			}
			StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransformAsync(weaponData.assetBundleName, weaponData.gameObjectName, string.Empty, recycleWeaponPosition, GetRandomRotation(), delegate(GameObject o)
			{
				WeaponRecycleMonitor component = o.GetComponent<WeaponRecycleMonitor>();
				if (component != null)
				{
					component.recycleManager = this;
				}
				WeaponState component2 = o.GetComponent<WeaponState>();
				component2.weaponRecycleManager = this;
				component2.SetRigidBodiesToKinematic(isKinematic: true);
				component2.SetRgbKinematicAtRecyclePos(isKinematic: true);
				m_ArchivedWeaponList.Add(component2);
				Debug.Log($"[WeaponRecycleManager] Start Name:{weaponData.gameObjectName}, this:{this}");
			}));
		}
	}

	public void Update()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		for (int i = 0; i < m_ArchivedWeaponList.Count; i++)
		{
			WeaponState weaponState = m_ArchivedWeaponList[i];
			if (weaponState != null)
			{
				weaponState.UpdateLogic();
			}
		}
		if (!(SingletonMonoBehaviour<GameStateManager>.singleton != null) || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing || !m_IsCounting)
		{
			return;
		}
		m_CountingTime += Time.unscaledDeltaTime;
		if (m_CountingTime >= 5.5f && m_CountingLastTime < 5.5f && m_WeaponStateInUse != null)
		{
			WeaponBomb component = m_WeaponStateInUse.GetComponent<WeaponBomb>();
			if (component != null)
			{
				m_WeaponStateInUse.isInUse = false;
				m_WeaponStateInUse.Recycle(SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.recycleWeaponPosition + new Vector3(0f, -10f, 0f));
			}
		}
		if (m_CountingTime >= 6.5f && m_CountingLastTime < 6.5f)
		{
			m_IsCounting = false;
			if (m_WeaponStateInUse != null)
			{
				WeaponBomb component2 = m_WeaponStateInUse.GetComponent<WeaponBomb>();
				if (component2 != null)
				{
					Debug.Log($"[WeaponRecycleManager] Ignite, this:{this}");
					component2.Ignite(null);
				}
			}
		}
		m_CountingLastTime = m_CountingTime;
	}

	public override string ToString()
	{
		return base.gameObject.name;
	}

	public void RecycleWeapon()
	{
		if ((SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying) || !(m_WeaponStateInUse != null))
		{
			return;
		}
		Debug.Log($"[WeaponRecycleManager] RecycleWeapon name:{m_WeaponStateInUse.name}, this:{this}");
		WeaponRecycleMonitor component = m_WeaponStateInUse.GetComponent<WeaponRecycleMonitor>();
		if (component != null)
		{
			component.PlayDissolveEffect();
			component.onDissolveEffectFinished = delegate
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.AddJob(0.1f, delegate
				{
					GetNewWeapon();
				});
			};
		}
		m_WeaponStateInUse.isInUse = false;
	}

	public WeaponState GetNewWeapon()
	{
		if (m_AvailableWeaponList.Count == 0)
		{
			FillWeaponListInRandomOrder();
		}
		int index = Random.Range(0, m_AvailableWeaponList.Count);
		m_WeaponStateInUse = m_AvailableWeaponList[index];
		Debug.Log($"[WeaponRecycleManager] GetNewWeapon name:{m_WeaponStateInUse.gameObject.name}, this:{this}");
		WeaponController component = m_WeaponStateInUse.GetComponent<WeaponController>();
		component.ResetWeapon();
		component.SetPosition(weaponSpawnPosition);
		component.SetRotation(GetRandomRotation());
		component.SetVelocityToZero();
		WeaponRecycleMonitor component2 = m_WeaponStateInUse.GetComponent<WeaponRecycleMonitor>();
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_WeaponStateInUse.SetRigidBodiesToKinematic(isKinematic: false);
			m_WeaponStateInUse.SetRgbKinematicAtRecyclePos(isKinematic: false);
		}
		if (component2 != null)
		{
			component2.PlayAppearEffect();
		}
		m_WeaponStateInUse.isInUse = true;
		m_AvailableWeaponList.Remove(m_WeaponStateInUse);
		return m_WeaponStateInUse;
	}

	private static Quaternion GetRandomRotation()
	{
		return Quaternion.Euler(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f)));
	}

	private void FillWeaponListInRandomOrder()
	{
		Debug.Log($"[WeaponRecycleManager] FillWeaponListInRandomOrder Count:{m_ArchivedWeaponList.Count}, this:{this}");
		if (m_ArchivedWeaponList.Count <= 0)
		{
			return;
		}
		foreach (WeaponState archivedWeapon in m_ArchivedWeaponList)
		{
			m_AvailableWeaponList.Add(archivedWeapon);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Ending)
		{
			m_IsCounting = true;
			m_CountingTime = 0f;
			m_CountingLastTime = 0f;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing && !SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon)
		{
			GetNewWeapon();
		}
	}
}
