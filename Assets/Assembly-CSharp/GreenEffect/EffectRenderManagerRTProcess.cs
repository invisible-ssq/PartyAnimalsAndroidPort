using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreenEffect;

[RequireComponent(typeof(EffectRenderManager))]
public class EffectRenderManagerRTProcess : MonoBehaviour
{
	[Serializable]
	public struct BlurRTParams
	{
		[Header("Source")]
		public RenderPass targetPass;

		public int targetRTID;

		[Header("Destination")]
		public RenderPass injectPass;

		public int bluredRTID;

		[Header("Blur Params")]
		[Range(0f, 4f)]
		public float blurRadius;

		[Range(0f, 5f)]
		public int blurInterions;
	}

	public List<BlurRTParams> blurRenderTexture;

	private List<BlurRenderTexure> blurRenderTaget;

	private Material m_BlurRTMat;

	private BlurRenderTexure m_BlurMaskRender;

	private const string blurRTShaderName = "Hidden/PowerUpMaskBlur";

	private void Reset()
	{
		blurRenderTexture = new List<BlurRTParams>();
		blurRenderTexture.Add(new BlurRTParams
		{
			targetPass = RenderPass.Pass0,
			targetRTID = 0,
			injectPass = RenderPass.Pass1,
			bluredRTID = 1,
			blurRadius = 3f,
			blurInterions = 2
		});
	}

	private void OnEnable()
	{
		if (GraphicsSettings.currentRenderPipeline != null)
		{
			Debug.LogError("Current is " + GraphicsSettings.currentRenderPipeline.GetType().Name + ": EffectRenderManagerRTProcess has been disabled ,please remove this component , its only support Built-in Render Pipeline", this);
			base.enabled = false;
			return;
		}
		m_BlurRTMat = new Material(Shader.Find("Hidden/PowerUpMaskBlur"));
		blurRenderTaget = new List<BlurRenderTexure>();
		foreach (BlurRTParams item in blurRenderTexture)
		{
			BlurRenderTexure blurRenderTexure = new BlurRenderTexure(m_BlurRTMat, item.injectPass, (uint)item.bluredRTID);
			blurRenderTexure.sourcePass = item.targetPass;
			blurRenderTexure.sourceRTID = (uint)item.targetRTID;
			blurRenderTexure.enabled = true;
			blurRenderTaget.Add(blurRenderTexure);
			AutoCreateSingleton<EffectSystem>.singleton.Add(blurRenderTexure);
		}
	}

	private void OnDisable()
	{
		foreach (BlurRenderTexure item in blurRenderTaget)
		{
			AutoCreateSingleton<EffectSystem>.singleton.Remove(item);
		}
		if (m_BlurRTMat != null)
		{
			UnityEngine.Object.DestroyImmediate(m_BlurRTMat);
		}
	}

	private void Update()
	{
		for (int i = 0; i < blurRenderTaget.Count; i++)
		{
			blurRenderTaget[i].blurRadius = blurRenderTexture[i].blurRadius;
			blurRenderTaget[i].blurIteration = blurRenderTexture[i].blurInterions;
		}
	}
}
