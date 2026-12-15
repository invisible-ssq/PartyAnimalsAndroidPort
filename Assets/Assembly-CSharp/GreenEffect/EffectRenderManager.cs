using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreenEffect;

[RequireComponent(typeof(Camera))]
public class EffectRenderManager : MonoBehaviour, IEffectSystemRenderer
{
	public struct Int2
	{
		public int x { get; set; }

		public int y { get; set; }

		public Int2(int x, int y)
		{
			this.x = x;
			this.y = y;
		}
	}

	private Int2 m_CachedScreenRes;

	private Camera m_Camera;

	private CommandBuffer m_DrawRendererCB;

	[Tooltip("Create RenderTexture(in globalTextureOptions) before first frame")]
	public bool preWarmGlobalRT;

	public List<RenderTextureParams> renderTexParamData;

	public List<EffectSystemRenderTextureIdentify> globalTextureOptions;

	private Dictionary<RenderPass, List<IRenderTarget>> m_RenderPass_2_RenderTarget;

	private Dictionary<RenderTexture, int> m_RenderTexture_2_ShaderPropertyID;

	[SerializeField]
	private Texture2D m_DefaultTexture;

	private List<RenderTexture> m_CreatedRT;

	private Dictionary<int, RenderTexture> m_RTid_2_RenderTexture;

	private Dictionary<RenderTexture, int> m_RT_Activity;

	private readonly Color emptyColor = new Color(0f, 0f, 0f, 0f);

	private void Reset()
	{
		renderTexParamData = new List<RenderTextureParams>();
		renderTexParamData.Add(new RenderTextureParams
		{
			targetPass = RenderPass.Pass0,
			tag = "RenderMask",
			depth = RenderTextureDepthType.D16,
			clearColor = new Color(0f, 0f, 0f, 0f),
			downScale = RenderTextureScaleFactor.None,
			format = RenderTextureFormat.RHalf
		});
		renderTexParamData.Add(new RenderTextureParams
		{
			targetPass = RenderPass.Pass1,
			tag = "BlurMaskTex",
			depth = RenderTextureDepthType.None,
			clearColor = new Color(0f, 0f, 0f, 0f),
			downScale = RenderTextureScaleFactor.Quarter,
			format = RenderTextureFormat.RHalf
		});
		renderTexParamData.Add(new RenderTextureParams
		{
			targetPass = RenderPass.Pass2,
			tag = "RenderElectricSkeleton",
			depth = RenderTextureDepthType.D16,
			clearColor = new Color(0f, 0f, 0f, 0f),
			downScale = RenderTextureScaleFactor.None,
			format = RenderTextureFormat.RHalf
		});
		globalTextureOptions = new List<EffectSystemRenderTextureIdentify>();
		globalTextureOptions.Add(new EffectSystemRenderTextureIdentify
		{
			pass = RenderPass.Pass0,
			renderTextureID = 0,
			globalTextureName = "_PowerUpMaskTex"
		});
		globalTextureOptions.Add(new EffectSystemRenderTextureIdentify
		{
			pass = RenderPass.Pass1,
			renderTextureID = 1,
			globalTextureName = "_PowerUpMaskBlurTex"
		});
		globalTextureOptions.Add(new EffectSystemRenderTextureIdentify
		{
			pass = RenderPass.Pass0,
			renderTextureID = 1,
			globalTextureName = "_ElectrifyMaskTex"
		});
		globalTextureOptions.Add(new EffectSystemRenderTextureIdentify
		{
			pass = RenderPass.Pass2,
			renderTextureID = 0,
			globalTextureName = "_ElectrifySkeletonTex"
		});
	}

	private RenderTexture AllocRT(RenderPass pass, uint rtID, RenderTextureParams rtParam)
	{
		if (rtID >= 10)
		{
			throw new ArgumentOutOfRangeException($"[EffectRenderManager] rtID out of range(0-9), but your given rtID is [{rtID}]");
		}
		if (m_RTid_2_RenderTexture == null)
		{
			m_RTid_2_RenderTexture = new Dictionary<int, RenderTexture>();
		}
		if (m_RenderTexture_2_ShaderPropertyID == null)
		{
			m_RenderTexture_2_ShaderPropertyID = new Dictionary<RenderTexture, int>();
		}
		if (m_CreatedRT == null)
		{
			m_CreatedRT = new List<RenderTexture>();
		}
		if (m_RT_Activity == null)
		{
			m_RT_Activity = new Dictionary<RenderTexture, int>();
		}
		int renderTexturePoolID = GetRenderTexturePoolID(pass, rtID);
		RenderTexture value = null;
		if (m_RTid_2_RenderTexture.TryGetValue(renderTexturePoolID, out value))
		{
			if (rtParam.IsRTResolutionObsoleted(value))
			{
				m_CreatedRT.Remove(value);
				m_RT_Activity.Remove(value);
				int value2 = -1;
				if (m_RenderTexture_2_ShaderPropertyID.TryGetValue(value, out value2))
				{
					m_RenderTexture_2_ShaderPropertyID.Remove(value);
				}
				value.DiscardContents();
				value.Release();
				UnityEngine.Object.DestroyImmediate(value);
				rtParam.CreateRT(ref value);
				m_RTid_2_RenderTexture[renderTexturePoolID] = value;
				m_CreatedRT.Add(value);
				m_RT_Activity.Add(value, 0);
				if (value2 != -1)
				{
					m_RenderTexture_2_ShaderPropertyID.Add(value, value2);
				}
				Debug.Log(string.Concat("RT updated :", pass, rtID));
			}
			return value;
		}
		rtParam.CreateRT(ref value);
		m_RTid_2_RenderTexture.Add(renderTexturePoolID, value);
		m_CreatedRT.Add(value);
		m_RT_Activity.Add(value, 0);
		foreach (EffectSystemRenderTextureIdentify globalTextureOption in globalTextureOptions)
		{
			if (globalTextureOption.pass == pass && globalTextureOption.renderTextureID == (int)rtID)
			{
				int value3 = Shader.PropertyToID(globalTextureOption.globalTextureName);
				m_RenderTexture_2_ShaderPropertyID.Add(value, value3);
				break;
			}
		}
		return value;
	}

	private void ReleaseRT()
	{
		if (m_CreatedRT != null)
		{
			for (int i = 0; i < m_CreatedRT.Count; i++)
			{
				m_CreatedRT[i].Release();
			}
		}
	}

	private void Awake()
	{
		m_Camera = GetComponent<Camera>();
	}

	private void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(m_DefaultTexture);
	}

	private void OnEnable()
	{
		if (GraphicsSettings.currentRenderPipeline != null)
		{
			Debug.LogError("Current is " + GraphicsSettings.currentRenderPipeline.GetType().Name + ": EffectRenderManager has been disabled ,please remove this component , its only support Built-in Render Pipeline", this);
			base.enabled = false;
			return;
		}
		m_DrawRendererCB = new CommandBuffer();
		m_DrawRendererCB.name = "ExecuteEffectSystem";
		m_Camera.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, m_DrawRendererCB);
		UpdateRenderTargetInfo();
		AutoCreateSingleton<EffectSystem>.singleton.onTargetAdd += OnRenderTargetAdd;
		AutoCreateSingleton<EffectSystem>.singleton.onTargetRemoved += OnRenderTargetRemoved;
		foreach (EffectSystemRenderTextureIdentify globalTextureOption in globalTextureOptions)
		{
			Shader.SetGlobalTexture(Shader.PropertyToID(globalTextureOption.globalTextureName), null);
		}
		if (preWarmGlobalRT)
		{
			foreach (EffectSystemRenderTextureIdentify globalTextureOption2 in globalTextureOptions)
			{
				RenderTextureParams rtParam = default(RenderTextureParams);
				if (TryGetPassRTParam(globalTextureOption2.pass, out rtParam))
				{
					AllocRT(globalTextureOption2.pass, (uint)globalTextureOption2.renderTextureID, rtParam);
					Debug.Log("RT PreWarm success:" + globalTextureOption2.globalTextureName);
				}
			}
		}
		m_CachedScreenRes = new Int2(Screen.width, Screen.height);
		m_DefaultTexture = new Texture2D(1, 1, TextureFormat.R8, mipChain: false, linear: true);
		m_DefaultTexture.SetPixels(new Color[1]
		{
			new Color(0f, 0f, 0f, 0f)
		});
		m_DefaultTexture.Apply();
		foreach (EffectSystemRenderTextureIdentify globalTextureOption3 in globalTextureOptions)
		{
			int nameID = Shader.PropertyToID(globalTextureOption3.globalTextureName);
			Shader.SetGlobalTexture(nameID, m_DefaultTexture);
			Debug.Log("SetGlobalRT:" + globalTextureOption3.globalTextureName);
		}
	}

	private void OnRenderTargetRemoved(IRenderTarget obj)
	{
		if (m_RenderPass_2_RenderTarget.ContainsKey(obj.renderPass) && m_RenderPass_2_RenderTarget[obj.renderPass].Contains(obj))
		{
			m_RenderPass_2_RenderTarget[obj.renderPass].Remove(obj);
		}
	}

	private void OnRenderTargetAdd(IRenderTarget obj)
	{
		if (!m_RenderPass_2_RenderTarget.ContainsKey(obj.renderPass))
		{
			m_RenderPass_2_RenderTarget.Add(obj.renderPass, new List<IRenderTarget>());
		}
		if (!m_RenderPass_2_RenderTarget[obj.renderPass].Contains(obj))
		{
			m_RenderPass_2_RenderTarget[obj.renderPass].Add(obj);
		}
	}

	private void OnDisable()
	{
		AutoCreateSingleton<EffectSystem>.singleton.onTargetAdd -= OnRenderTargetAdd;
		AutoCreateSingleton<EffectSystem>.singleton.onTargetRemoved -= OnRenderTargetRemoved;
		if (m_DrawRendererCB != null)
		{
			m_Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, m_DrawRendererCB);
		}
		ReleaseRT();
		foreach (EffectSystemRenderTextureIdentify globalTextureOption in globalTextureOptions)
		{
			Shader.SetGlobalTexture(Shader.PropertyToID(globalTextureOption.globalTextureName), null);
		}
	}

	private void UpdateRenderTargetInfo()
	{
		List<IRenderTarget> registedTargets = AutoCreateSingleton<EffectSystem>.singleton.registedTargets;
		if (m_RenderPass_2_RenderTarget == null)
		{
			m_RenderPass_2_RenderTarget = new Dictionary<RenderPass, List<IRenderTarget>>();
		}
		m_RenderPass_2_RenderTarget.Clear();
		if (registedTargets == null)
		{
			return;
		}
		foreach (IRenderTarget item in registedTargets)
		{
			if (!m_RenderPass_2_RenderTarget.ContainsKey(item.renderPass))
			{
				m_RenderPass_2_RenderTarget.Add(item.renderPass, new List<IRenderTarget>());
			}
			bool flag = false;
			for (int i = 0; i < m_RenderPass_2_RenderTarget[item.renderPass].Count; i++)
			{
				if (m_RenderPass_2_RenderTarget[item.renderPass][i].renderTextureID == item.renderTextureID)
				{
					m_RenderPass_2_RenderTarget[item.renderPass].Insert(i, item);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_RenderPass_2_RenderTarget[item.renderPass].Add(item);
			}
		}
	}

	private void Update()
	{
		ClearRTContent();
		ExecuteCommand(RenderPass.Pass0);
		ExecuteCommand(RenderPass.Pass1);
		ExecuteCommand(RenderPass.Pass2);
		ExecuteCommand(RenderPass.Pass3);
	}

	private int GetRenderTexturePoolID(RenderPass pass, uint rtID)
	{
		if (rtID >= 10)
		{
			throw new ArgumentOutOfRangeException(string.Format("RT id muset between 0 to 9!(include) ,but you given: {1}", rtID));
		}
		return (int)((int)(rtID + 1) * (int)(pass + 1) * 10 + (int)rtID + pass);
	}

	public bool TryGetRenderPassTexture(RenderPass renderPass, uint rtID, out RenderTexture targetPassRT)
	{
		targetPassRT = null;
		int renderTexturePoolID = GetRenderTexturePoolID(renderPass, rtID);
		if (m_RTid_2_RenderTexture == null)
		{
			return false;
		}
		return m_RTid_2_RenderTexture.TryGetValue(renderTexturePoolID, out targetPassRT);
	}

	public bool GetRenderTextureActivity(RenderPass renderPass, uint rtID, out int activity)
	{
		activity = 0;
		int renderTexturePoolID = GetRenderTexturePoolID(renderPass, rtID);
		if (m_RTid_2_RenderTexture == null)
		{
			return false;
		}
		RenderTexture value = null;
		if (m_RTid_2_RenderTexture.TryGetValue(renderTexturePoolID, out value))
		{
			activity = m_RT_Activity[value];
			return true;
		}
		return false;
	}

	private void ClearRTContent()
	{
		if (m_CreatedRT == null)
		{
			return;
		}
		m_DrawRendererCB.Clear();
		for (int i = 0; i < m_CreatedRT.Count; i++)
		{
			if (m_RT_Activity[m_CreatedRT[i]] > 0)
			{
				m_DrawRendererCB.SetRenderTarget(m_CreatedRT[i]);
				m_DrawRendererCB.ClearRenderTarget(clearDepth: true, clearColor: true, emptyColor);
				m_RT_Activity[m_CreatedRT[i]] = 0;
			}
		}
	}

	private bool TryGetPassRTParam(RenderPass passFilter, out RenderTextureParams rtParam)
	{
		rtParam = default(RenderTextureParams);
		foreach (RenderTextureParams renderTexParamDatum in renderTexParamData)
		{
			if (renderTexParamDatum.targetPass == passFilter)
			{
				rtParam = renderTexParamDatum;
				return true;
			}
		}
		return false;
	}

	private void ExecuteCommand(RenderPass passFilter)
	{
		if (m_RenderPass_2_RenderTarget == null || !m_RenderPass_2_RenderTarget.ContainsKey(passFilter))
		{
			return;
		}
		RenderTextureParams rtParam = default(RenderTextureParams);
		if (!TryGetPassRTParam(passFilter, out rtParam))
		{
			return;
		}
		foreach (IRenderTarget item in m_RenderPass_2_RenderTarget[rtParam.targetPass])
		{
			if (item.renderPass != passFilter || !item.enabled)
			{
				continue;
			}
			RenderTexture renderTexture = AllocRT(passFilter, item.renderTextureID, rtParam);
			m_DrawRendererCB.SetRenderTarget(renderTexture);
			if (item.Execute(m_Camera, m_DrawRendererCB, this))
			{
				m_RT_Activity[renderTexture]++;
				int value = -1;
				if (m_RenderTexture_2_ShaderPropertyID.TryGetValue(renderTexture, out value))
				{
					m_DrawRendererCB.SetGlobalTexture(value, renderTexture);
				}
			}
		}
	}
}
