using Replay;
using UnityEngine;

public class WeaponRecycleMonitor : BaseRecycleMonitor
{
	private Rigidbody[] m_Rbs;

	private WeaponController m_WeaponController;

	private Weapon m_Weapon;

	private WeaponState m_WeaponState;

	private float m_IdleTimer;

	private float m_AutoRecycleTimeLimit;

	private int m_ColliderInHarvester;

	private float m_CountDown;

	private float m_RecycleTime;

	public WeaponState weaponState => m_WeaponState;

	public WeaponRecycleManager recycleManager { get; set; }

	public int colliderInHarvester
	{
		get
		{
			return m_ColliderInHarvester;
		}
		set
		{
			m_ColliderInHarvester = Mathf.Max(0, value);
		}
	}

	public override void Awake()
	{
		base.Awake();
		m_WeaponController = GetComponent<WeaponController>();
		m_Rbs = GetComponentsInChildren<Rigidbody>();
		m_Renderers = GetComponentsInChildren<Renderer>();
		m_Weapon = GetComponentInChildren<Weapon>();
		m_WeaponState = GetComponent<WeaponState>();
	}

	private void Start()
	{
		m_RecycleTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("WeaponRecycleTime", 4.5f);
		m_AutoRecycleTimeLimit = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("WeaponAutoRecycleTime", 60f);
		if (SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig != null)
		{
			base.recyclePos = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.recycleWeaponPosition;
		}
	}

	public void UpdateLogic()
	{
		if (base.isDisabled || SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying || SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			return;
		}
		if (!m_WeaponState.isInUse)
		{
			m_IdleTimer = 0f;
			return;
		}
		if (m_WeaponController.WeaponOwner == null && m_GrabbingChars.Count == 0 && !m_Weapon.IsInUse)
		{
			m_IdleTimer += Time.deltaTime;
			if (m_IdleTimer > m_AutoRecycleTimeLimit)
			{
				recycleManager.RecycleWeapon();
			}
		}
		else
		{
			m_IdleTimer = 0f;
		}
		if (!m_Rbs[0].isKinematic && Time.time % 10f < Time.deltaTime)
		{
			Debug.LogFormat("[WeaponRecycleMonitor] {0} is at position: {1}", base.gameObject.name, base.transform.position);
			if (Vector3.Distance(m_Rbs[0].position, recycleManager.weaponSpawnPosition) > 300f)
			{
				recycleManager.RecycleWeapon();
				Debug.LogFormat("[WeaponRecycleMonitor] {0} is recycled for being too far from stage. Current Position: {1}, weaponSpawnPosition:{2}", base.gameObject.name, m_Rbs[0].position, recycleManager.weaponSpawnPosition);
			}
		}
		if (colliderInHarvester > 0 && m_WeaponController.WeaponOwner == null && m_GrabbingChars.Count == 0 && !base.waitingToRecycle)
		{
			m_CountDown += Time.deltaTime;
			if (m_CountDown > m_RecycleTime)
			{
				if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
				{
					recycleManager.RecycleWeapon();
				}
				m_CountDown = 0f;
			}
		}
		else
		{
			m_CountDown = 0f;
		}
	}

	protected override void MoveToRecyclePos()
	{
		if (SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig != null)
		{
			m_WeaponState.Recycle(base.recyclePos);
		}
	}
}
