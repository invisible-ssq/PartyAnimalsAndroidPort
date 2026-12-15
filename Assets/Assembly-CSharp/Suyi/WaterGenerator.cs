using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Suyi;

public class WaterGenerator : PropGrabMonitor, GreenBehaviour.IGreenBehaviour
{
	public float WaterToPlayerForce = 1000f;

	public float WaterToObjectForce = 1000f;

	public float MaxShootingAmmo = 1f;

	public float MaxShootingDrainSpeed = -0.33f;

	public float MaxShootingRecoverySpeed = 0.33f;

	public float OvershotShootingRecoverySpeed = 2f;

	public ParticleSystem WaterParticle;

	public BlowableTunnel MyBlowableTunnel;

	public Transform UI;

	private float m_CurrentAmmo = 1f;

	private MainController m_WeaponController;

	[SyncField]
	public int m_State = 0;

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		m_CurrentAmmo = MaxShootingAmmo;
		m_SwitchState(1);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	protected override void OnCharacterGrab(MainController mainController)
	{
		base.OnCharacterGrab(mainController);
		if (!IsGrabbedBySomeone())
		{
			m_WeaponController = mainController;
		}
	}

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		base.OnCharacterGrabBothHand(mainController);
		if (!IsGrabbedBySomeone())
		{
			m_WeaponController = mainController;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		base.OnCharacterUngrab(mainController);
		if (!IsGrabbedBySomeone())
		{
			m_WeaponController = null;
			if (m_State == 2)
			{
				m_SwitchState(1);
			}
		}
		if (mainController == m_WeaponController)
		{
			m_WeaponController = null;
			if (m_State == 2)
			{
				m_SwitchState(1);
			}
		}
	}

	private void m_SwitchState(int nextState)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			switch (nextState)
			{
			case 1:
				WaterParticle.Stop();
				break;
			case 2:
				WaterParticle.Play();
				break;
			case 3:
				WaterParticle.Stop();
				break;
			}
			m_State = nextState;
		}
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_StateUpdate();
			return;
		}
		switch (m_State)
		{
		case 1:
			if (WaterParticle.isPlaying)
			{
				WaterParticle.Stop();
			}
			break;
		case 2:
			if (WaterParticle.isStopped)
			{
				WaterParticle.Play();
			}
			break;
		case 3:
			if (WaterParticle.isPlaying)
			{
				WaterParticle.Stop();
			}
			break;
		}
	}

	private void m_StateUpdate()
	{
		Quaternion rotation = Quaternion.Euler(0f, 0f, 90f / MaxShootingAmmo * m_CurrentAmmo - 90f);
		UI.transform.rotation = rotation;
		switch (m_State)
		{
		case 1:
			m_CurrentAmmo += MaxShootingRecoverySpeed * Time.deltaTime;
			m_CurrentAmmo = Mathf.Clamp(m_CurrentAmmo, 0f, MaxShootingAmmo);
			if (m_WeaponController != null && m_WeaponController.inputData.headbutt)
			{
				m_SwitchState(2);
			}
			break;
		case 2:
			m_CurrentAmmo += MaxShootingDrainSpeed * Time.deltaTime;
			if (m_CurrentAmmo <= 0f)
			{
				m_SwitchState(3);
			}
			if (m_WeaponController != null && !m_WeaponController.inputData.headbutt)
			{
				m_SwitchState(1);
			}
			break;
		case 3:
			m_CurrentAmmo += OvershotShootingRecoverySpeed * Time.deltaTime;
			if (m_CurrentAmmo >= MaxShootingAmmo)
			{
				m_SwitchState(1);
			}
			break;
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || m_State != 2)
		{
			return;
		}
		List<Transform> enteredBlowableObjects = MyBlowableTunnel.EnteredBlowableObjects;
		for (int i = 0; i < enteredBlowableObjects.Count; i++)
		{
			Transform transform = enteredBlowableObjects[i];
			Vector3 position = base.transform.position;
			Physics.Raycast(position, base.transform.forward, out var hitInfo, 50f, MyBlowableTunnel.BlowableObjectLayers);
			if (hitInfo.transform == transform || hitInfo.transform == null)
			{
				if (transform.name.ToLower().Contains("green") && !transform.name.ToLower().Contains("leg"))
				{
					transform.GetComponent<Rigidbody>().AddForce(WaterToPlayerForce * base.transform.forward);
				}
				if (transform.name.ToLower().Contains("door"))
				{
					transform.GetComponent<Rigidbody>().AddForce(WaterToObjectForce * base.transform.forward);
				}
			}
		}
	}
}
