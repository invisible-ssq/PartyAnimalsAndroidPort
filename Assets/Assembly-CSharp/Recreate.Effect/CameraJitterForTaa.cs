using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace Recreate.Effect;

[ExecuteAlways]
[DisallowMultipleComponent]
[ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
public class CameraJitterForTaa : MonoBehaviour
{
	public PostProcessLayer mainPostProcessLayer;

	private Camera m_Camera;

	private TemporalAntialiasing m_TemporalAntialiasing;

	private void Init()
	{
		m_Camera = GetComponent<Camera>();
		if (mainPostProcessLayer != null)
		{
			m_TemporalAntialiasing = mainPostProcessLayer.temporalAntialiasing;
		}
	}

	private void OnEnable()
	{
		Init();
	}

	private void OnPreCull()
	{
		if (RuntimeUtilities.scriptableRenderPipelineActive)
		{
			return;
		}
		if (m_Camera == null || m_TemporalAntialiasing == null)
		{
			Init();
		}
		if (m_TemporalAntialiasing != null && mainPostProcessLayer.antialiasingMode == PostProcessLayer.Antialiasing.TemporalAntialiasing)
		{
			if (!m_Camera.usePhysicalProperties)
			{
				m_Camera.ResetProjectionMatrix();
			}
			m_Camera.nonJitteredProjectionMatrix = m_Camera.projectionMatrix;
			ConfigureJitteredProjectionMatrix();
		}
	}

	private void OnPostRender()
	{
		if (!RuntimeUtilities.scriptableRenderPipelineActive && m_TemporalAntialiasing != null && mainPostProcessLayer.antialiasingMode == PostProcessLayer.Antialiasing.TemporalAntialiasing)
		{
			if (!m_Camera.usePhysicalProperties)
			{
				m_Camera.ResetProjectionMatrix();
			}
			m_Camera.ResetStereoProjectionMatrices();
		}
	}

	private void ConfigureJitteredProjectionMatrix()
	{
		m_Camera.nonJitteredProjectionMatrix = m_Camera.projectionMatrix;
		m_Camera.projectionMatrix = GetJitteredProjectionMatrix(m_Camera);
		m_Camera.useJitteredProjectionMatrixForTransparentRendering = false;
	}

	private Matrix4x4 GetJitteredProjectionMatrix(Camera camera)
	{
		Vector2 offset = GenerateRandomOffset();
		offset *= m_TemporalAntialiasing.jitterSpread;
		return camera.orthographic ? RuntimeUtilities.GetJitteredOrthographicProjectionMatrix(camera, offset) : RuntimeUtilities.GetJitteredPerspectiveProjectionMatrix(camera, offset);
	}

	private Vector2 GenerateRandomOffset()
	{
		int sampleIndex = m_TemporalAntialiasing.sampleIndex;
		return new Vector2(HaltonSeq.Get((sampleIndex & 0x3FF) + 1, 2) - 0.5f, HaltonSeq.Get((sampleIndex & 0x3FF) + 1, 3) - 0.5f);
	}
}
