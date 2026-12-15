using UnityEngine;

public class MissileConfigReader : MonoBehaviour
{
	public Light pointLight;

	private RedOctoberMechanicsConfig m_Config;

	private void Start()
	{
		if (SingletonMonoBehaviour<MissileController>.singleton != null)
		{
			m_Config = SingletonMonoBehaviour<MissileController>.singleton.config;
		}
	}

	private void Update()
	{
		if (m_Config == null)
		{
			if (SingletonMonoBehaviour<MissileController>.singleton != null)
			{
				m_Config = SingletonMonoBehaviour<MissileController>.singleton.config;
			}
		}
		else
		{
			pointLight.intensity = m_Config.lightIntensity;
			pointLight.shadows = (m_Config.castShadow ? LightShadows.Soft : LightShadows.None);
		}
	}
}
