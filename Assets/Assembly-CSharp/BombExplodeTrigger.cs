using System.Collections;
using Character;
using Replay;
using UnityEngine;

public class BombExplodeTrigger : PropGrabMonitor, WeaponBomb.IExplodeCallback
{
	public float fuzeDuration = 30f;

	public float igniteDuration = 36f;

	private WeaponState m_WeaponState;

	private WeaponBomb m_WeaponBomb;

	private WeaponBombEffectSync m_WeaponBombEffectSync;

	private float m_CurrentTimeInUse = 0f;

	private bool m_IsTicking;

	public void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
			return;
		}
		m_WeaponState = GetComponent<WeaponState>();
		m_WeaponBomb = GetComponent<WeaponBomb>();
		m_WeaponBombEffectSync = GetComponent<WeaponBombEffectSync>();
	}

	private void Start()
	{
		m_WeaponBomb.AddExplodeCallback(this);
	}

	private void Update()
	{
		m_IsTicking = SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting;
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		if (m_WeaponState.isInUse)
		{
			if (!m_IsTicking)
			{
				return;
			}
			m_CurrentTimeInUse += Time.unscaledDeltaTime;
			if (m_CurrentTimeInUse >= fuzeDuration)
			{
				float t = (m_CurrentTimeInUse - fuzeDuration) / (igniteDuration - fuzeDuration);
				m_WeaponBombEffectSync.ignitionProgressForSync = Mathf.FloorToInt(Mathf.Lerp(1f, 100f, t));
				if (m_CurrentTimeInUse >= igniteDuration)
				{
					Debug.Log("[BombExplodeTrigger] Update Ignite");
					m_WeaponState.isInUse = false;
					m_WeaponBomb.Ignite(null);
				}
			}
		}
		else
		{
			m_CurrentTimeInUse = 0f;
			m_WeaponBombEffectSync.ignitionProgressForSync = 0;
		}
	}

	public void OnDestroy()
	{
		if (m_WeaponBomb != null)
		{
			m_WeaponBomb.RemoveExplodeCallback(this);
		}
	}

	private IEnumerator CreateNewWeaponAsync()
	{
		Debug.LogFormat("[BombExplodeTrigger] CreateNewWeaponAsync");
		m_WeaponState.Recycle(SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.recycleWeaponPosition);
		yield return new WaitForSeconds(0.1f);
		if (m_WeaponState.weaponRecycleManager != null)
		{
			m_WeaponState.weaponRecycleManager.GetNewWeapon();
		}
	}

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		if (m_WeaponState.isInUse && m_IsTicking && m_CurrentTimeInUse < fuzeDuration)
		{
			Debug.Log("[BombExplodeTrigger] OnGrabbedByBothHand");
			m_CurrentTimeInUse = fuzeDuration - Time.unscaledDeltaTime;
		}
	}

	void WeaponBomb.IExplodeCallback.OnExplode()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			StartCoroutine(CreateNewWeaponAsync());
		}
	}
}
