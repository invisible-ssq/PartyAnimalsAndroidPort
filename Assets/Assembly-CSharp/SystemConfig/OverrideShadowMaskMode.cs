using UnityEngine;

namespace SystemConfig;

public class OverrideShadowMaskMode : MonoBehaviour
{
	public ShadowmaskMode shadowmaskMode;

	private bool m_IsStarted;

	private void Start()
	{
		m_IsStarted = true;
		AutoCreateSingleton<VideoConfig>.singleton.OverrideShadowmaskMode(shadowmaskMode);
	}

	private void OnEnable()
	{
		if (m_IsStarted)
		{
			AutoCreateSingleton<VideoConfig>.singleton.OverrideShadowmaskMode(shadowmaskMode);
		}
	}

	private void OnDisable()
	{
		if (m_IsStarted)
		{
			AutoCreateSingleton<VideoConfig>.singleton.RevertShadowmaskMode();
		}
	}
}
