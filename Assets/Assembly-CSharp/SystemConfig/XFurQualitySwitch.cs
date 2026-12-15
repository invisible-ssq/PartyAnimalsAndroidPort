using UnityEngine;
using XFurStudio;

namespace SystemConfig;

public class XFurQualitySwitch : MonoBehaviour, VideoConfig.IVideoConfigChangedCallback
{
	private XFur_System m_XFurSystem;

	private Renderer m_Renderer;

	private void Start()
	{
		m_XFurSystem = GetComponent<XFur_System>();
		m_Renderer = GetComponent<Renderer>();
		if (AutoCreateSingleton<VideoConfig>.singleton.isSettingsApplied)
		{
			ApplyPreset(AutoCreateSingleton<VideoConfig>.singleton.GetXfurPreset());
		}
		AutoCreateSingleton<VideoConfig>.singleton.AddVideoConfigChangedCallback(this);
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<VideoConfig>.singleton.RemoveVideoConfigChangedCallback(this);
	}

	void VideoConfig.IVideoConfigChangedCallback.OnVideoConfigChanged(VideoConfig.ChangeType type)
	{
		if (type == VideoConfig.ChangeType.Xfur)
		{
			ApplyPreset(AutoCreateSingleton<VideoConfig>.singleton.GetXfurPreset());
		}
	}

	private void ApplyPreset(XfurPreset preset)
	{
		if (preset != null && !(m_XFurSystem == null) && m_XFurSystem.materialProfiles != null && m_XFurSystem.materialProfiles.Length >= m_XFurSystem.materialProfileIndex && !(m_XFurSystem.database == null) && m_XFurSystem.database.highQualityShaders.Length >= preset.furmatSamples)
		{
			m_XFurSystem.materialProfiles[m_XFurSystem.materialProfileIndex].furmatSamples = preset.furmatSamples;
		}
	}

	private void CheckFurLod()
	{
		if (!(m_XFurSystem == null) && !(m_Renderer == null) && !(SingletonMonoBehaviour<CameraManager>.singleton == null) && !(SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera == null) && m_XFurSystem.materialProfiles != null && m_XFurSystem.materialProfiles.Length >= m_XFurSystem.materialProfileIndex)
		{
			Camera currentActiveCamera = SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera;
			float screenSpaceHeight = GetScreenSpaceHeight(m_Renderer.bounds, currentActiveCamera);
			m_XFurSystem.materialProfiles[m_XFurSystem.materialProfileIndex].lowQualityLod = screenSpaceHeight / (float)Screen.height < 0.65f;
		}
	}

	private float GetScreenSpaceHeight(Bounds bounds, Camera cam)
	{
		Vector3 center = bounds.center;
		float num = (bounds.max - bounds.min).magnitude / 2f;
		Vector3 vector = cam.worldToCameraMatrix.MultiplyPoint3x4(center);
		Vector3 point = vector + Vector3.up * num;
		Vector3 point2 = vector + Vector3.down * num;
		Vector3 position = cam.cameraToWorldMatrix.MultiplyPoint3x4(point);
		Vector3 position2 = cam.cameraToWorldMatrix.MultiplyPoint3x4(point2);
		return Mathf.Abs(cam.WorldToScreenPoint(position).y - cam.WorldToScreenPoint(position2).y);
	}
}
