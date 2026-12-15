using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

public sealed class ElectricEffectTarget : StageBasedEffect
{
	[Header("Mask Rendering")]
	private Material m_MaskMaterial;

	[Header("Usage : Mask 0 ,RTid_1")]
	public List<MaterialPropertyFloat> maskRenderingData;

	public Renderer[] maskRenderers;

	private RenderObject m_MaskRender;

	public readonly int maskRT_ID = 1;

	[Header("Effect Control")]
	public ElectrifyAniData electrifyData;

	public float electrifyFXCurrentGap;

	public float electrifyFXCurrentGapCD;

	public float electrifyFXCurrentLoopTime;

	public float electrifyFXCurrentLoopTimeCD;

	public float electrifyFXCurrentLifetime;

	public float electrifyFXCurrentLifetimeCD;

	public float electrifyFXCurrentRandomnessMultiplier;

	private ParticleSystem electricParticle;

	private Material m_SkeletonMaterial;

	public Renderer[] skeletonRenderers;

	private readonly int skeletonMaskRT_ID = 0;

	private RenderObject m_SkeletonRender;

	private const string maskShaderName = "Hidden/CharacterSkinMask";

	private const string electricSkeletonShaderName = "Hidden/ElectrifySkeleton";

	private bool referencesInitialized;

	public SkinnedMeshRenderer characterSkin;

	public GameObject electrifyFXParticlePrefab;

	public override bool isPlaying
	{
		get
		{
			return m_IsPlaying;
		}
		set
		{
			m_IsPlaying = value;
			if (!referencesInitialized)
			{
				InitReferences();
			}
		}
	}

	public override void Play()
	{
		isPlaying = true;
	}

	public override void Stop()
	{
		isPlaying = false;
	}

	protected override void OnStartPhaseUpdate(float progress01)
	{
		if (progress01 == 0f)
		{
			OnFXStart();
		}
		UpdateElectric();
	}

	protected override void OnWaitingEndPhase()
	{
		UpdateElectric();
	}

	protected override void OnEndPhaseUpdate(float progress01)
	{
		if (progress01 == 1f)
		{
			OnFXFinished();
		}
		UpdateElectric();
	}

	public override void OnEnable()
	{
		base.OnEnable();
		if (referencesInitialized)
		{
			InitFX();
		}
		UpdateManager.AddToLateUpdate(HandledLateUpdate);
		AutoCreateSingleton<EffectSystem>.singleton.RegisterEffectComponent(this);
		for (int i = 0; i < skeletonRenderers.Length; i++)
		{
			skeletonRenderers[i].enabled = false;
			(skeletonRenderers[i] as SkinnedMeshRenderer).updateWhenOffscreen = true;
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		AutoCreateSingleton<EffectSystem>.singleton.UnregisterEffectComponent(this);
		if (m_MaskRender != null)
		{
			AutoCreateSingleton<EffectSystem>.singleton.Remove(m_MaskRender);
			m_MaskRender.Dispose();
		}
		if (m_SkeletonRender != null)
		{
			AutoCreateSingleton<EffectSystem>.singleton.Remove(m_SkeletonRender);
			m_SkeletonRender.Dispose();
		}
		if (m_MaskMaterial != null)
		{
			Object.DestroyImmediate(m_MaskMaterial);
		}
		if (m_SkeletonMaterial != null)
		{
			Object.DestroyImmediate(m_SkeletonMaterial);
		}
		UpdateManager.StopLateUpdate(HandledLateUpdate);
	}

	private void InitFX()
	{
		electricParticle.playOnAwake = false;
		electricParticle.Stop();
		if (electrifyData != null)
		{
			m_MaskMaterial = new Material(electrifyData.data.electrifyMaskShader);
			m_SkeletonMaterial = Object.Instantiate(electrifyData.data.skeletonMat);
			startPhaseDuration = Random.Range(electrifyData.data.firstLoopTimeMin, electrifyData.data.firstLoopTimeMax);
			endPhaseDuration = 0.1f;
		}
		else
		{
			m_MaskMaterial = new Material(Shader.Find("Hidden/CharacterSkinMask"));
			m_SkeletonMaterial = new Material(Shader.Find("Hidden/ElectrifySkeleton"));
		}
		m_MaskRender = new RenderObject(maskRenderers, m_MaskMaterial, RenderPass.Pass0, (uint)maskRT_ID);
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 0f
		});
		AutoCreateSingleton<EffectSystem>.singleton.Add(m_MaskRender);
		m_SkeletonRender = new RenderObject(skeletonRenderers, m_SkeletonMaterial, RenderPass.Pass2, (uint)skeletonMaskRT_ID);
		m_SkeletonRender.onWillExecute += SkeletonRenderOnWillExecute;
		AutoCreateSingleton<EffectSystem>.singleton.Add(m_SkeletonRender);
		if (maskRenderingData != null)
		{
			foreach (MaterialPropertyFloat maskRenderingDatum in maskRenderingData)
			{
				m_MaskRender.SetMaterialProperty(maskRenderingDatum);
			}
		}
		ElectrifyFXLoopInitial();
	}

	private void InitReferences()
	{
		GameObject gameObject = Object.Instantiate(electrifyFXParticlePrefab);
		gameObject.name = "ElectrifyParticle";
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		electricParticle = gameObject.GetComponent<ParticleSystem>();
		ParticleSystem.ShapeModule shape = electricParticle.shape;
		shape.enabled = true;
		shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
		shape.skinnedMeshRenderer = characterSkin;
		InitFX();
		referencesInitialized = true;
	}

	private void SkeletonRenderOnWillExecute(RenderObject obj, Camera camera)
	{
	}

	private void OnFXStart()
	{
		m_MaskRender.enabled = true;
		m_SkeletonRender.enabled = true;
		electricParticle.Play();
		for (int i = 0; i < skeletonRenderers.Length; i++)
		{
			skeletonRenderers[i].enabled = true;
		}
		Debug.Log(base.gameObject.name + "is Electrified !!!");
	}

	private void OnFXFinished()
	{
		m_MaskRender.enabled = false;
		m_SkeletonRender.enabled = false;
		electricParticle.Stop();
		ElectrifyFXLoopInitial();
	}

	private void HandledLateUpdate()
	{
		HnadleStageUpdate(Time.deltaTime);
	}

	public void ElectrifyFXLoopInitial()
	{
		electrifyFXCurrentLifetime = Random.Range(electrifyData.data.frequencyMin, electrifyData.data.frequencyMax);
		electrifyFXCurrentLifetimeCD = electrifyFXCurrentLifetime;
		if (m_StageFlag == 2)
		{
			electrifyFXCurrentRandomnessMultiplier = Mathf.Max(0f, Random.Range(electrifyData.data.secondLoopIntensityMin, electrifyData.data.secondLoopIntensityMax));
		}
		else
		{
			electrifyFXCurrentRandomnessMultiplier = Mathf.Max(0f, Random.Range(electrifyData.data.firstLoopIntensityMin, electrifyData.data.firstLoopIntensityMax));
		}
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 0f
		});
	}

	private void UpdateElectric()
	{
		if (m_StageFlag == 2)
		{
			if (!m_SkeletonRender.enabled)
			{
				electrifyFXCurrentGapCD -= Time.deltaTime;
				if (electrifyFXCurrentGapCD <= 0f)
				{
					m_SkeletonRender.enabled = true;
					electrifyFXCurrentLoopTime = Random.Range(electrifyData.data.secondLoopTimeMin, electrifyData.data.secondLoopTimeMax);
					electrifyFXCurrentLoopTimeCD = electrifyFXCurrentLoopTime;
					electrifyFXCurrentGap = Random.Range(electrifyData.data.secondLoopGapMin, electrifyData.data.secondLoopGapMax);
					electrifyFXCurrentGapCD = electrifyFXCurrentGap;
				}
			}
			if (m_SkeletonRender.enabled)
			{
				electrifyFXCurrentLoopTimeCD -= Time.deltaTime;
				if (electrifyFXCurrentLoopTimeCD <= 0f)
				{
					m_SkeletonRender.enabled = false;
					electrifyFXCurrentLoopTime = Random.Range(electrifyData.data.secondLoopTimeMin, electrifyData.data.secondLoopTimeMax);
					electrifyFXCurrentLoopTimeCD = electrifyFXCurrentLoopTime;
					electrifyFXCurrentGap = Random.Range(electrifyData.data.secondLoopGapMin, electrifyData.data.secondLoopGapMax);
					electrifyFXCurrentGapCD = electrifyFXCurrentGap;
				}
			}
		}
		if (isPlaying && m_SkeletonRender.enabled)
		{
			electrifyFXCurrentLifetimeCD -= Time.deltaTime;
			if (electrifyFXCurrentLifetimeCD <= 0f)
			{
				ElectrifyFXLoopInitial();
			}
			float value = Mathf.Max(0f, electrifyData.data.intensityLoopCurve.Evaluate(1f - electrifyFXCurrentLifetimeCD / electrifyFXCurrentLifetime) * electrifyFXCurrentRandomnessMultiplier);
			m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
			{
				name = "_MaskValue",
				value = value
			});
		}
	}
}
