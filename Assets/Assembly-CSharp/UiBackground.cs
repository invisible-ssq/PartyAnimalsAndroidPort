using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class UiBackground : MonoBehaviour
{
	public GameObject sofaGo;

	public GameObject winnerPlatformGo;

	public PostProcessVolume postProcessVolume;

	public AnimationCurve animationCurve;

	private LightmapData[] m_LightmapDataArray;

	private float m_CurrentTime = 0f;

	private bool m_IsTweening = false;

	public float m_TweenDuration = 0.5f;

	private ColorGrading m_ColorGrading;

	private void Awake()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.uiBackground = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (m_IsTweening)
		{
			m_CurrentTime += Time.unscaledDeltaTime;
			if (m_CurrentTime <= m_TweenDuration)
			{
				float time = m_CurrentTime / m_TweenDuration;
				float t = animationCurve.Evaluate(time);
				float value = Mathf.Lerp(-8f, 0f, t);
				m_ColorGrading.postExposure.value = value;
			}
			else
			{
				m_IsTweening = false;
				m_ColorGrading.postExposure.value = 0f;
			}
		}
	}

	public void BackupLightMap()
	{
		m_LightmapDataArray = new LightmapData[LightmapSettings.lightmaps.Length];
		for (int i = 0; i < LightmapSettings.lightmaps.Length; i++)
		{
			m_LightmapDataArray[i] = new LightmapData
			{
				lightmapColor = LightmapSettings.lightmaps[i].lightmapColor,
				shadowMask = LightmapSettings.lightmaps[i].shadowMask
			};
		}
	}

	public void LoadBackgroundLightmaps()
	{
		LightmapSettings.lightmaps = m_LightmapDataArray;
	}

	public void TweenPostProcessVolume()
	{
		m_IsTweening = true;
		PostProcessProfile profile = postProcessVolume.profile;
		m_ColorGrading = profile.GetSetting<ColorGrading>();
		m_ColorGrading.postExposure.value = -8f;
	}
}
