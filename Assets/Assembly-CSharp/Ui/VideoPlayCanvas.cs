using Replay;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class VideoPlayCanvas : MonoBehaviour, ReplayManager.IVideoPlayCallbacks
{
	public RawImage rawImage;

	private ReplayManager m_ReplayManager;

	private void Awake()
	{
		rawImage.gameObject.SetActive(value: false);
	}

	private void Start()
	{
		m_ReplayManager = SingletonMonoBehaviour<ReplayManager>.singleton;
		if (m_ReplayManager == null)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			m_ReplayManager.AddVideoPlayCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		if (m_ReplayManager != null)
		{
			m_ReplayManager.RemoveVideoPlayCallback(this);
		}
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayBegan()
	{
		m_ReplayManager.videoPlayer.targetTexture = rawImage.texture as RenderTexture;
		rawImage.gameObject.SetActive(value: true);
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayEnd()
	{
		m_ReplayManager.videoPlayer.targetTexture.Release();
		rawImage.gameObject.SetActive(value: false);
	}
}
