using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ForbidShadowOnCamera : MonoBehaviour
{
	private float m_OriginShadowDistance;

	private void OnPreCull()
	{
		m_OriginShadowDistance = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = 0f;
	}

	private void OnPostRender()
	{
		QualitySettings.shadowDistance = m_OriginShadowDistance;
	}
}
