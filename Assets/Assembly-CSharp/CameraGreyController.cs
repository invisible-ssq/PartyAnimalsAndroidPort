using UnityEngine;

public class CameraGreyController : MonoBehaviour
{
	public Shader greyShader;

	private float m_CurrentBlendRatio = 0f;

	private Material m_GreyMaterial;

	public float currentBlendRatio
	{
		get
		{
			return m_CurrentBlendRatio;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (!Mathf.Approximately(m_CurrentBlendRatio, value))
			{
				m_CurrentBlendRatio = value;
			}
		}
	}

	private void Awake()
	{
		m_GreyMaterial = new Material(greyShader);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		m_GreyMaterial.SetFloat("_BlendRatio", currentBlendRatio);
		Graphics.Blit(source, destination, m_GreyMaterial);
	}

	public void Enable(bool _enabled)
	{
		base.enabled = _enabled;
	}
}
