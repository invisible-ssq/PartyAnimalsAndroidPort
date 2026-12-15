using UnityEngine;
using UnityEngine.Rendering;

public class LightProbesExchanger : MonoBehaviour
{
	private AmbientMode m_AmbientMode;

	private Color m_AmbientSkyColor;

	private bool m_IsUseFog = false;

	private Color m_FogColor = Color.black;

	private FogMode m_FogMode = FogMode.Linear;

	private float m_FogDensity = 0f;

	private void Update()
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		if (SingletonMonoBehaviour<BaseGameController>.singleton.isAdditiveSceneLoaded)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.TeleportCharacters && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
			{
				flag = false;
				flag2 = false;
			}
			else if (SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
			{
				flag2 = false;
				flag3 = false;
			}
		}
		if (flag2)
		{
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientSkyColor = Color.black;
		}
		else
		{
			RenderSettings.ambientMode = m_AmbientMode;
			RenderSettings.ambientSkyColor = m_AmbientSkyColor;
		}
		if (!flag && SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			BaseMainMapReferences baseMainMapReferences = SingletonMonoBehaviour<StaticGameInfo>.singleton.baseMainMapReferences;
			if (baseMainMapReferences != null)
			{
				for (int i = 0; i < baseMainMapReferences.lightProbeProxyVolumeList.Count; i++)
				{
					LightProbeProxyVolume lightProbeProxyVolume = baseMainMapReferences.lightProbeProxyVolumeList[i];
					if (lightProbeProxyVolume != null)
					{
						lightProbeProxyVolume.Update();
					}
				}
			}
			BaseArtSceneReferences baseArtSceneReferences = SingletonMonoBehaviour<StaticGameInfo>.singleton.baseArtSceneReferences;
			if (baseArtSceneReferences != null)
			{
				for (int j = 0; j < baseArtSceneReferences.lightProbeProxyVolumeList.Count; j++)
				{
					LightProbeProxyVolume lightProbeProxyVolume2 = baseArtSceneReferences.lightProbeProxyVolumeList[j];
					if (lightProbeProxyVolume2 != null)
					{
						lightProbeProxyVolume2.Update();
					}
				}
			}
		}
		if (flag3)
		{
			RenderSettings.fog = false;
		}
		else
		{
			RenderSettings.fog = m_IsUseFog;
			RenderSettings.fogColor = m_FogColor;
			RenderSettings.fogMode = m_FogMode;
			RenderSettings.fogDensity = m_FogDensity;
		}
		if (!flag || !flag2)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void BackupLightProbes()
	{
		m_AmbientMode = RenderSettings.ambientMode;
		m_AmbientSkyColor = RenderSettings.ambientSkyColor;
		RenderSettings.ambientMode = AmbientMode.Flat;
		RenderSettings.ambientSkyColor = Color.black;
		m_IsUseFog = RenderSettings.fog;
		m_FogColor = RenderSettings.fogColor;
		m_FogMode = RenderSettings.fogMode;
		m_FogDensity = RenderSettings.fogDensity;
	}
}
