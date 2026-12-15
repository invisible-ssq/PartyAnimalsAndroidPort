using System.Collections.Generic;
using Recreate.Scripts.Network.Helpers;
using Replay;
using UnityEngine;

namespace Recreate.Scripts.Replay;

public class WeaponReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private const string kDissolvePhase = "_DissolvePhase";

	private static List<WeaponType> _crossTypeList = new List<WeaponType>
	{
		WeaponType.Crossbow,
		WeaponType.CrossbowHammer,
		WeaponType.CrossbowPlunger
	};

	private ReplayManager m_Manager;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private global::Weapon m_Weapon;

	private int[] m_AnimationCounts;

	private WeaponController m_WeaponController;

	private int[] m_BombIgnitionProgess;

	private WeaponBombEffectSync m_WeaponBombEffectSync;

	private float[] m_ShapeWeight;

	private SkinnedMeshRenderer m_SkinnedMeshRenderer;

	private bool[] m_StartDrinking;

	private WeaponSoundEnergyDrink m_WeaponSoundEnergyDrink;

	private float[] m_Dissolves;

	private Renderer[] m_WeaponRenderers;

	private CrossBowNetworkHelper m_CrossBowNetworkHelper;

	private TaserNetworkHelper m_TaserNetworkHelper;

	private FreezingGunNetworkHelper m_FreezingGunNetworkHelper;

	private bool[] m_PlungerAttached;

	private WeaponSoundPlunger m_WeaponSoundPlunger;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	protected void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Weapon = GetComponentInChildren<global::Weapon>();
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		if (m_Manager == null || !m_Manager.gameObject.activeSelf || m_Weapon == null)
		{
			Object.Destroy(this);
			return;
		}
		m_IsStarted = true;
		m_AnimationCounts = new int[GlobalVariables.kReplayFixUpdateLength];
		m_BombIgnitionProgess = new int[GlobalVariables.kReplayFixUpdateLength];
		m_ShapeWeight = new float[GlobalVariables.kReplayFixUpdateLength];
		m_StartDrinking = new bool[GlobalVariables.kReplayFixUpdateLength];
		m_PlungerAttached = new bool[GlobalVariables.kReplayFixUpdateLength];
		m_WeaponController = GetComponent<WeaponController>();
		m_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
		m_WeaponBombEffectSync = GetComponent<WeaponBombEffectSync>();
		m_WeaponRenderers = GetComponentsInChildren<Renderer>();
		m_Dissolves = new float[GlobalVariables.kReplayFixUpdateLength];
		InitSoundModule(m_Weapon.weaponType);
		if (m_WeaponController == null && m_WeaponBombEffectSync == null && m_WeaponRenderers == null)
		{
			Debug.LogErrorFormat("[WeaponReplayHelper] No weaponController or BombEffect or WeaponRenderers is found in GameObject {0}", base.name);
			Object.Destroy(this);
		}
	}

	private void GreenFixedUpdate()
	{
		if (m_IsStarted)
		{
			if (m_Weapon.weaponType != WeaponType.Bomb && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				DissolveLogic();
			}
			WeaponLogic(m_Weapon.weaponType);
		}
	}

	private void WeaponLogic(WeaponType type)
	{
		switch (type)
		{
		case WeaponType.Bomb:
			if (!ReplayRecordLogic(m_BombIgnitionProgess, m_WeaponBombEffectSync.ignitionProgressForSync))
			{
				m_WeaponBombEffectSync.ignitionProgressForSync = m_BombIgnitionProgess[m_Manager.replayCurIdx];
			}
			return;
		case WeaponType.EnergyDrink:
		{
			bool flag = ReplayRecordLogic(m_StartDrinking, m_WeaponSoundEnergyDrink.clientStartDrinkingSync);
			ReplayRecordLogic(m_ShapeWeight, m_SkinnedMeshRenderer.GetBlendShapeWeight(0));
			if (!flag)
			{
				m_SkinnedMeshRenderer.SetBlendShapeWeight(0, m_ShapeWeight[m_Manager.replayCurIdx]);
				if (m_WeaponSoundEnergyDrink != null)
				{
					m_WeaponSoundEnergyDrink.clientStartDrinkingSync = m_StartDrinking[m_Manager.replayCurIdx];
				}
			}
			return;
		}
		}
		if (_crossTypeList.Contains(type) || type == WeaponType.Taser || type == WeaponType.FreezingGun)
		{
			if (!ReplayRecordLogic(m_AnimationCounts, m_WeaponController.AnimationCount) && m_AnimationCounts[m_Manager.replayNextIdx] > m_AnimationCounts[m_Manager.replayCurIdx])
			{
				m_WeaponController.PlayWeaponAnimation();
				if (m_CrossBowNetworkHelper != null)
				{
					m_CrossBowNetworkHelper.PlayReloadSound();
				}
				if (m_TaserNetworkHelper != null)
				{
					m_TaserNetworkHelper.PlayReloadSound();
				}
				if (m_FreezingGunNetworkHelper != null)
				{
					m_FreezingGunNetworkHelper.PlayReloadSound();
				}
			}
		}
		else if (type == WeaponType.Plunger && !ReplayRecordLogic(m_PlungerAttached, m_WeaponSoundPlunger.isClientAttachedSync))
		{
			m_WeaponSoundPlunger.isClientAttachedSync = m_PlungerAttached[m_Manager.replayCurIdx];
		}
	}

	private void DissolveLogic()
	{
		if (m_WeaponRenderers == null)
		{
			Debug.LogErrorFormat("Can not find m_WeaponRenderers in GameObject {0}", base.name);
			return;
		}
		Material material = m_WeaponRenderers[0].material;
		if (!material.HasProperty("_DissolvePhase"))
		{
			Debug.LogErrorFormat("Can not find kDissolvePhase in GameObject {0}", base.name);
		}
		else if (m_Manager.isReplaying)
		{
			SetMatPhaseForAllRenderer(m_Dissolves[m_Manager.replayCurIdx]);
		}
		else
		{
			m_Dissolves[m_Manager.recordIdx] = material.GetFloat("_DissolvePhase");
		}
	}

	private bool ReplayRecordLogic<T>(IList<T> records, T value)
	{
		if (m_Manager.isReplaying)
		{
			return false;
		}
		records[m_Manager.recordIdx] = value;
		return true;
	}

	private void SetMatPhaseForAllRenderer(float newPhase)
	{
		Renderer[] weaponRenderers = m_WeaponRenderers;
		foreach (Renderer renderer in weaponRenderers)
		{
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				material.SetFloat("_DissolvePhase", newPhase);
			}
		}
	}

	private void InitSoundModule(WeaponType type)
	{
		if (_crossTypeList.Contains(type))
		{
			m_CrossBowNetworkHelper = GetComponent<CrossBowNetworkHelper>();
			return;
		}
		switch (type)
		{
		case WeaponType.EnergyDrink:
			m_WeaponSoundEnergyDrink = GetComponent<WeaponSoundEnergyDrink>();
			break;
		case WeaponType.Taser:
			m_TaserNetworkHelper = GetComponent<TaserNetworkHelper>();
			break;
		case WeaponType.FreezingGun:
			m_FreezingGunNetworkHelper = GetComponent<FreezingGunNetworkHelper>();
			break;
		case WeaponType.Plunger:
			m_WeaponSoundPlunger = GetComponent<WeaponSoundPlunger>();
			break;
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
