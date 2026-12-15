using UnityEngine;

public class OceanMaterialSetter : MonoBehaviour
{
	public Material materialForMac;

	private MaterialPropertyBlock m_PropertyBlock;

	private MeshRenderer m_MeshRenderer;

	private static readonly int TessMin = Shader.PropertyToID("_TessMin");

	private static readonly int TessMax = Shader.PropertyToID("_TessMax");

	private static readonly int TessValue = Shader.PropertyToID("_TessValue");

	private void Awake()
	{
		m_MeshRenderer = GetComponent<MeshRenderer>();
		if (Application.platform == RuntimePlatform.OSXPlayer && materialForMac != null && m_MeshRenderer != null)
		{
			m_MeshRenderer.sharedMaterial = materialForMac;
		}
		m_PropertyBlock = new MaterialPropertyBlock();
	}

	public void UpdateTessellation(float minDist, float maxDist, float tess)
	{
		if (m_PropertyBlock != null && !(m_MeshRenderer == null))
		{
			m_MeshRenderer.GetPropertyBlock(m_PropertyBlock);
			m_PropertyBlock.SetFloat(TessMin, minDist);
			m_PropertyBlock.SetFloat(TessMax, maxDist);
			m_PropertyBlock.SetFloat(TessValue, tess);
			m_MeshRenderer.SetPropertyBlock(m_PropertyBlock);
		}
	}
}
