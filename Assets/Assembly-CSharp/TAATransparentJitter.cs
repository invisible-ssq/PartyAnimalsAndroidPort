using UnityEngine;

public class TAATransparentJitter : MonoBehaviour
{
	private Camera m_SelfCam;

	private void Start()
	{
		m_SelfCam = GetComponent<Camera>();
	}

	private void OnPreRender()
	{
		m_SelfCam.useJitteredProjectionMatrixForTransparentRendering = true;
	}
}
