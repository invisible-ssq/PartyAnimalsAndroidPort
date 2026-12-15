using UnityEngine;

namespace Recreate.Effect;

public class MotionVectorModeController : MonoBehaviour
{
	public float disableDistanceSqr = 16f;

	private Vector3 m_LastPosition;

	private Renderer[] m_Renderers;

	private MotionVectorGenerationMode[] m_OriginModes;

	private int m_DelayCount = 0;

	private void Awake()
	{
		m_Renderers = GetComponentsInChildren<Renderer>();
		if (m_Renderers != null)
		{
			m_OriginModes = new MotionVectorGenerationMode[m_Renderers.Length];
			for (int i = 0; i < m_Renderers.Length; i++)
			{
				m_OriginModes[i] = m_Renderers[i].motionVectorGenerationMode;
			}
		}
	}

	private void Update()
	{
		if (m_Renderers == null)
		{
			return;
		}
		if ((base.transform.position - m_LastPosition).sqrMagnitude > disableDistanceSqr)
		{
			for (int i = 0; i < m_Renderers.Length; i++)
			{
				Renderer renderer = m_Renderers[i];
				if (renderer.motionVectorGenerationMode == MotionVectorGenerationMode.Object)
				{
					renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
				}
			}
			m_DelayCount = 2;
		}
		if (m_DelayCount-- == 0)
		{
			for (int j = 0; j < m_Renderers.Length; j++)
			{
				m_Renderers[j].motionVectorGenerationMode = m_OriginModes[j];
			}
		}
		if (m_DelayCount < 0)
		{
			m_DelayCount = 0;
		}
		m_LastPosition = base.transform.position;
	}
}
