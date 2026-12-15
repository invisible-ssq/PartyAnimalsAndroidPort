using System.Collections;
using Replay;
using UnityEngine;

[DisallowMultipleComponent]
public class EnergyDrinkRecycler : MonoBehaviour, EnergyDrink.IOnEffectActivatedCb
{
	private WeaponState m_WeaponState;

	private EnergyDrink m_EnergyDrink;

	private void Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_WeaponState = GetComponent<WeaponState>();
			m_EnergyDrink = GetComponent<EnergyDrink>();
			m_EnergyDrink.AddOnEffectActivatedCallback(this);
		}
	}

	private void OnDestroy()
	{
		if (m_EnergyDrink != null)
		{
			m_EnergyDrink.RemoveOnEffectActivatedCallback(this);
		}
	}

	private IEnumerator CreateNewWeaponAsync()
	{
		Debug.LogFormat("[EnergyDrinkRecycler] Start CreateNewWeaponAsync");
		float sec = 0f;
		while (sec <= 3f)
		{
			sec += 0.1f;
			yield return new WaitForSeconds(0.1f);
			yield return new WaitUntil(() => !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying);
		}
		if (m_WeaponState.weaponRecycleManager != null)
		{
			m_WeaponState.weaponRecycleManager.RecycleWeapon();
		}
	}

	void EnergyDrink.IOnEffectActivatedCb.OnEffectActivated()
	{
		StartCoroutine(CreateNewWeaponAsync());
	}
}
