using FMOD.Studio;
using Replay;
using UnityEngine;

public class WeaponSoundEnergyDrink : WeaponSoundBase, EnergyDrinkBase.IStartDrinkingCallback
{
	public string drinkSoundId;

	private EnergyDrink m_EnergyDrink;

	private EventInstance m_EventInstance;

	private bool m_EnergyDrinkSoundCreateSucceed;

	[SyncField]
	public bool startDrinking;

	private bool m_ClientStartDrinkingSync;

	public bool clientStartDrinkingSync
	{
		get
		{
			return m_ClientStartDrinkingSync;
		}
		set
		{
			if (m_ClientStartDrinkingSync != value)
			{
				m_ClientStartDrinkingSync = value;
				PlayDrinkingSound(m_ClientStartDrinkingSync);
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		m_EnergyDrink = GetComponent<EnergyDrink>();
		m_EnergyDrink.AddStartDrinkingCallback(this);
		if (drinkSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_EnergyDrinkSoundCreateSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(drinkSoundId, out m_EventInstance);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			clientStartDrinkingSync = startDrinking;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_EnergyDrink != null)
		{
			m_EnergyDrink.RemoveStartDrinkingCallback(this);
		}
		if (m_EnergyDrinkSoundCreateSucceed && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: true);
		}
	}

	public void PlayDrinkingSound(bool isPlaying)
	{
		if (m_EnergyDrinkSoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (isPlaying)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_EventInstance, m_Rigidbody.transform, m_Rigidbody);
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: false);
			}
		}
	}

	void EnergyDrinkBase.IStartDrinkingCallback.OnStartDrinking(bool startDrink)
	{
		Debug.LogFormat("[WeaponSoundEnergyDrink] OnStartDrinking: {0}", startDrink);
		startDrinking = startDrink;
	}
}
