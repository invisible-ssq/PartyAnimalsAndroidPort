using UnityEngine;

public class RiseWithOceanSound : MonoBehaviour, OceanHeightController.IOceanRisingCallbacks
{
	public OceanSoundTrigger oceanWaveFront;

	private OceanHeightController m_OceanHeightController;

	private bool m_IsInit;

	private OceanSoundTrigger m_OceanSoundTrigger;

	private bool m_IsRising;

	private float m_RisingTime;

	private void Awake()
	{
		m_OceanSoundTrigger = GetComponent<OceanSoundTrigger>();
	}

	private void Update()
	{
		if (m_IsInit)
		{
			if (m_IsRising)
			{
				m_RisingTime += Time.deltaTime;
				UpdateOceanRisingTime();
				m_OceanSoundTrigger.UpdateSoundParameterOceanHeight(SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanCameraHeightOffset);
			}
		}
		else if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null && SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController != null)
		{
			m_OceanHeightController = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
			m_OceanHeightController.AddOceanRisingCallback(this);
			m_IsInit = true;
		}
	}

	private void OnDestroy()
	{
		if (m_OceanHeightController != null)
		{
			m_OceanHeightController.RemoveOceanRisingCallback(this);
		}
		m_IsInit = false;
		m_IsRising = false;
	}

	private void UpdateOceanRisingTime()
	{
		oceanWaveFront.UpdateSoundParameterRisingTime(m_RisingTime);
	}

	void OceanHeightController.IOceanRisingCallbacks.OnOceanRising(bool isRising)
	{
		Debug.LogFormat("[RiseWithOceanSound] isRising: {0}", isRising);
		m_IsRising = isRising;
		if (isRising)
		{
			m_OceanSoundTrigger.PlaySound();
		}
		else
		{
			m_OceanSoundTrigger.StopSound();
		}
		m_RisingTime = 0f;
		UpdateOceanRisingTime();
	}
}
