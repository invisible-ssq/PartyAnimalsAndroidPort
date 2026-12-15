using Replay;
using UnityEngine;

public class WeaponSoundPlunger : WeaponSoundBase, WeaponPlunger.IWeaponPlungerAttachedCallback
{
	public string attachedSoundId;

	private WeaponPlunger m_WeaponPlunger;

	[SyncField]
	public bool isAttached;

	private bool m_IsClientAttachedSync;

	public bool isClientAttachedSync
	{
		get
		{
			return m_IsClientAttachedSync;
		}
		set
		{
			if (m_IsClientAttachedSync != value)
			{
				m_IsClientAttachedSync = value;
				if (m_IsClientAttachedSync && SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(attachedSoundId, base.transform, m_Rigidbody);
				}
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		m_WeaponPlunger = GetComponent<WeaponPlunger>();
		m_WeaponPlunger.AddWeaponPlungerAttachedCallback(this);
	}

	protected override void Update()
	{
		base.Update();
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			isClientAttachedSync = isAttached;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_WeaponPlunger != null)
		{
			m_WeaponPlunger.RemoveWeaponPlungerAttachedCallback(this);
		}
	}

	void WeaponPlunger.IWeaponPlungerAttachedCallback.OnAttached(bool isAttached)
	{
		Debug.LogFormat("[WeaponSoundPlunger] OnAttached: {0}", isAttached);
		this.isAttached = isAttached;
	}
}
