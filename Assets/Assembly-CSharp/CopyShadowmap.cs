using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class CopyShadowmap : MonoBehaviour
{
	public Light light;

	public bool downScale = false;

	private CommandBuffer m_CommandBuffer;

	private RenderTexture m_LightDepthmap;

	private RenderTexture m_LightDepthmap_Blured;

	public Shader blurTexShader;

	private Material m_BlurTexMat;

	private readonly int[] resTable = new int[4] { 512, 1024, 2048, 4096 };

	[Range(1f, 4f)]
	public int blurRadius = 3;

	[Range(1f, 3f)]
	public int blurIterations = 2;

	private int m_ActivedQualityLevel = 0;

	private void OnEnable()
	{
		if (blurTexShader != null)
		{
			m_BlurTexMat = new Material(blurTexShader);
			m_BlurTexMat.hideFlags = HideFlags.HideAndDontSave;
			m_BlurTexMat.SetInt("_BlurRadius", blurRadius);
		}
		light = GetComponent<Light>();
		RenderTargetIdentifier renderTargetIdentifier = BuiltinRenderTextureType.CurrentActive;
		int num = ((light.shadowResolution == LightShadowResolution.FromQualitySettings) ? ((int)QualitySettings.shadowResolution) : ((int)light.shadowResolution));
		Debug.Log(num);
		int num2 = resTable[num];
		m_LightDepthmap = new RenderTexture(num2 << (downScale ? 1 : 0), num2 << (downScale ? 1 : 0), 16, RenderTextureFormat.ARGBHalf);
		m_LightDepthmap.enableRandomWrite = true;
		m_LightDepthmap.filterMode = FilterMode.Bilinear;
		m_LightDepthmap.useMipMap = false;
		m_LightDepthmap.autoGenerateMips = false;
		m_LightDepthmap_Blured = new RenderTexture(m_LightDepthmap.descriptor);
		m_CommandBuffer = new CommandBuffer();
		m_CommandBuffer.name = "Copy Direct Light Shadow Map";
		m_CommandBuffer.SetShadowSamplingMode(renderTargetIdentifier, ShadowSamplingMode.RawDepth);
		RenderTargetIdentifier dest = new RenderTargetIdentifier(m_LightDepthmap);
		m_CommandBuffer.Blit(renderTargetIdentifier, dest);
		for (int i = 0; i < blurIterations; i++)
		{
			m_BlurTexMat.SetVector("_BlurKernal", new Vector4(1f, 0f, 0f, 0f));
			m_CommandBuffer.Blit(m_LightDepthmap, m_LightDepthmap_Blured, m_BlurTexMat);
			m_BlurTexMat.SetVector("_BlurKernal", new Vector4(0f, 1f, 0f, 0f));
			m_CommandBuffer.Blit(m_LightDepthmap_Blured, m_LightDepthmap, m_BlurTexMat);
		}
		m_CommandBuffer.SetGlobalTexture("_MainLightShadowmap", m_LightDepthmap);
		light.AddCommandBuffer(LightEvent.AfterShadowMap, m_CommandBuffer);
		m_ActivedQualityLevel = num;
	}

	private void OnDisable()
	{
		if (m_LightDepthmap != null)
		{
			m_LightDepthmap.Release();
			Object.DestroyImmediate(m_LightDepthmap);
			m_LightDepthmap_Blured.Release();
			Object.DestroyImmediate(m_LightDepthmap_Blured);
		}
		if (m_CommandBuffer != null)
		{
			light.RemoveCommandBuffer(LightEvent.AfterShadowMap, m_CommandBuffer);
			m_CommandBuffer.Release();
		}
		if (m_BlurTexMat != null)
		{
			Object.DestroyImmediate(m_BlurTexMat);
		}
	}

	private void OnRenderObject()
	{
		int num = ((light.shadowResolution == LightShadowResolution.FromQualitySettings) ? ((int)QualitySettings.shadowResolution) : ((int)light.shadowResolution));
		int num2 = resTable[num];
		if (num2 << (downScale ? 1 : 0) != m_LightDepthmap.width)
		{
			OnDisable();
			OnEnable();
			Debug.Log("Res Changed");
		}
		Shader.SetGlobalMatrix("custom_WorldToLight", light.transform.worldToLocalMatrix);
		RenderTargetIdentifier renderTargetIdentifier = BuiltinRenderTextureType.CurrentActive;
		m_CommandBuffer.Clear();
		m_CommandBuffer.SetShadowSamplingMode(renderTargetIdentifier, ShadowSamplingMode.RawDepth);
		RenderTargetIdentifier dest = new RenderTargetIdentifier(m_LightDepthmap);
		m_CommandBuffer.Blit(renderTargetIdentifier, dest);
		m_BlurTexMat.SetFloat("_BlurRadius", blurRadius);
		for (int i = 0; i < blurIterations; i++)
		{
			m_CommandBuffer.Blit(m_LightDepthmap, m_LightDepthmap_Blured, m_BlurTexMat, 0);
			m_CommandBuffer.Blit(m_LightDepthmap_Blured, m_LightDepthmap, m_BlurTexMat, 1);
		}
	}
}
