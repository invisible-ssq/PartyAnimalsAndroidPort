using TranslucentUI;
using UnityEngine;

namespace Ui;

public class BlurBackground : MonoBehaviour
{
	private TranslucentUICamera m_TranslucentUICamera;

	private void OnEnable()
	{
		Camera currentBlurCamera = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentBlurCamera;
		if (currentBlurCamera != null)
		{
			m_TranslucentUICamera = currentBlurCamera.GetComponent<TranslucentUICamera>();
			if (m_TranslucentUICamera == null)
			{
				m_TranslucentUICamera = currentBlurCamera.gameObject.AddComponent<TranslucentUICamera>();
			}
			m_TranslucentUICamera.enabled = true;
		}
	}

	private void OnDisable()
	{
		if (m_TranslucentUICamera != null)
		{
			m_TranslucentUICamera.enabled = false;
		}
	}
}
