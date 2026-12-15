using UnityEngine;
using UnityEngine.Rendering;

namespace GreenEffect;

public class BlurRenderTexure : IRenderTarget
{
	private readonly int m_ShaderProperty_BlurRadius = Shader.PropertyToID("_BlurRadius");

	private Material m_BlurRTMaterial;

	public RenderTexture sourceRT;

	public RenderTexture destinationRT;

	public float blurRadius;

	public int blurIteration;

	public bool sourceFormManagerRT;

	public RenderPass sourcePass;

	public uint sourceRTID;

	private int m_BlurPass0 = 1;

	private int m_BlurPass1 = 2;

	public bool enabled { get; set; }

	public uint renderTextureID { get; private set; }

	public RenderPass renderPass { get; private set; }

	public int blurPass0
	{
		get
		{
			return m_BlurPass0;
		}
		set
		{
			m_BlurPass0 = value;
		}
	}

	public int blurPass1
	{
		get
		{
			return m_BlurPass1;
		}
		set
		{
			m_BlurPass1 = value;
		}
	}

	public bool Execute(Camera camera, CommandBuffer renderCB, IEffectSystemRenderer effectRenderManager)
	{
		if ((sourceRT == null && !sourceFormManagerRT) || !enabled)
		{
			return false;
		}
		int activity = 0;
		if (effectRenderManager.GetRenderTextureActivity(sourcePass, sourceRTID, out activity))
		{
			if (activity <= 0)
			{
				return false;
			}
			if (sourceFormManagerRT)
			{
				sourceRT = null;
				if (effectRenderManager.TryGetRenderPassTexture(sourcePass, sourceRTID, out sourceRT))
				{
				}
			}
			bool flag = true;
			if (destinationRT == null)
			{
				effectRenderManager.TryGetRenderPassTexture(renderPass, renderTextureID, out destinationRT);
				flag = false;
			}
			if (m_BlurRTMaterial == null || sourceRT == null || destinationRT == null || blurRadius == 0f || blurIteration == 0)
			{
				return false;
			}
			int num = Shader.PropertyToID("BlurRT_TempTex");
			renderCB.GetTemporaryRT(num, destinationRT.descriptor);
			if (flag)
			{
				renderCB.SetRenderTarget(destinationRT);
				renderCB.ClearRenderTarget(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
			}
			for (int i = 0; i < blurIteration; i++)
			{
				renderCB.SetGlobalFloat(m_ShaderProperty_BlurRadius, blurRadius * (float)(i + 1));
				if (i == 0)
				{
					renderCB.SetRenderTarget(num);
					renderCB.Blit(sourceRT, num, m_BlurRTMaterial, blurPass0);
					renderCB.SetRenderTarget(destinationRT);
					renderCB.Blit(num, destinationRT, m_BlurRTMaterial, blurPass1);
				}
				else
				{
					renderCB.SetRenderTarget(num);
					renderCB.Blit(destinationRT, num, m_BlurRTMaterial, blurPass0);
					renderCB.SetRenderTarget(destinationRT);
					renderCB.Blit(num, destinationRT, m_BlurRTMaterial, blurPass1);
				}
			}
			renderCB.ReleaseTemporaryRT(num);
			return true;
		}
		return false;
	}

	public BlurRenderTexure(Material mBlurRTMaterial, RenderPass renderPass, uint renderTextureID, bool sourceFormManagerRT = true, float blurRadius = 3f, int blurIteration = 2)
	{
		this.sourceFormManagerRT = sourceFormManagerRT;
		this.renderPass = renderPass;
		this.renderTextureID = renderTextureID;
		m_BlurRTMaterial = mBlurRTMaterial;
		this.blurRadius = blurRadius;
		this.blurIteration = blurIteration;
		blurPass0 = 1;
		blurPass1 = 2;
	}
}
