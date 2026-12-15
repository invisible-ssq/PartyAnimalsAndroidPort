using System;
using UnityEngine;

namespace GreenEffect;

public sealed class FrozenEffectTarget : StageBasedEffect
{
	private bool referencesInitialized;

	private static readonly int Phase = Shader.PropertyToID("_Phase");

	private static readonly int CracksPhase = Shader.PropertyToID("_CracksPhase");

	private ParticleSystem frozenFXParticle;

	private SkinnedMeshRenderer frozenSkin;

	public GameObject frozenFXParticlePrefab;

	public Material frozenSkinMat;

	private float m_FreezeDuration = 0.9f;

	private float m_CracksDuration = 5f;

	private float m_UnFreezeDuration = 0.3f;

	public SkinnedMeshRenderer characterSkin;

	private bool frozenParticleReady = true;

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

	public float freezeDuration
	{
		get
		{
			return m_FreezeDuration;
		}
		set
		{
			m_FreezeDuration = Math.Max(0f, value);
			startPhaseDuration = Mathf.Max(m_FreezeDuration, m_CracksDuration);
		}
	}

	public float cracksDuration
	{
		get
		{
			return m_CracksDuration;
		}
		set
		{
			m_CracksDuration = Math.Max(0f, value);
			startPhaseDuration = Mathf.Max(m_FreezeDuration, m_CracksDuration);
		}
	}

	public float unFreezeDuration
	{
		get
		{
			return m_UnFreezeDuration;
		}
		set
		{
			m_UnFreezeDuration = Math.Max(0f, value);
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
			frozenFXParticle.Stop();
			frozenParticleReady = true;
			OnFXStart();
		}
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		float value = progress01;
		if (m_CracksDuration > m_FreezeDuration)
		{
			value = Mathf.Clamp(progress01 * m_CracksDuration, 0f, m_FreezeDuration) / m_FreezeDuration;
		}
		float value2 = progress01;
		if (m_CracksDuration < m_FreezeDuration)
		{
			value2 = m_CracksDuration / (progress01 * m_FreezeDuration);
		}
		materialPropertyBlock.SetFloat(Phase, value);
		materialPropertyBlock.SetFloat(CracksPhase, value2);
		frozenSkin.SetPropertyBlock(materialPropertyBlock);
	}

	protected override void OnWaitingEndPhase()
	{
	}

	protected override void OnEndPhaseUpdate(float progress01)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		frozenSkin.GetPropertyBlock(materialPropertyBlock);
		if (progress01 == 0f)
		{
			ExplodeParticle();
		}
		if (progress01 == 1f)
		{
			OnFXFinished();
			materialPropertyBlock.SetFloat(CracksPhase, 0f);
		}
		float value = 1f - progress01;
		materialPropertyBlock.SetFloat(Phase, value);
		frozenSkin.SetPropertyBlock(materialPropertyBlock);
	}

	private void InitReferences()
	{
		Transform parent = base.transform;
		GameObject gameObject = new GameObject();
		gameObject.name = "Body_Frozen";
		gameObject.transform.parent = parent;
		frozenSkin = gameObject.AddComponent<SkinnedMeshRenderer>();
		frozenSkin.sharedMesh = characterSkin.sharedMesh;
		frozenSkin.bones = characterSkin.bones;
		frozenSkin.rootBone = characterSkin.rootBone;
		frozenSkin.material = frozenSkinMat;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(frozenFXParticlePrefab);
		gameObject2.name = "IceDebrisBig";
		gameObject2.transform.parent = parent;
		gameObject2.transform.localPosition = Vector3.zero;
		frozenFXParticle = gameObject2.GetComponent<ParticleSystem>();
		ParticleSystem.ShapeModule shape = frozenFXParticle.shape;
		shape.enabled = true;
		shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
		shape.skinnedMeshRenderer = characterSkin;
		for (int i = 0; i < gameObject2.transform.childCount; i++)
		{
			ParticleSystem component = gameObject2.transform.GetChild(i).GetComponent<ParticleSystem>();
			ParticleSystem.ShapeModule shape2 = component.shape;
			shape2.enabled = true;
			shape2.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
			shape2.skinnedMeshRenderer = characterSkin;
		}
		frozenFXParticle.playOnAwake = false;
		frozenSkin.enabled = false;
		referencesInitialized = true;
	}

	public override void OnEnable()
	{
		base.OnEnable();
		startPhaseDuration = Mathf.Max(m_FreezeDuration, m_CracksDuration);
		endPhaseDuration = m_UnFreezeDuration;
		UpdateManager.AddToLateUpdate(HandledLateUpdate);
		AutoCreateSingleton<EffectSystem>.singleton.RegisterEffectComponent(this);
	}

	public override void OnDisable()
	{
		base.OnDisable();
		UpdateManager.StopLateUpdate(HandledLateUpdate);
		AutoCreateSingleton<EffectSystem>.singleton.UnregisterEffectComponent(this);
	}

	private void OnFXStart()
	{
		frozenSkin.enabled = true;
	}

	private void OnFXFinished()
	{
		frozenSkin.enabled = false;
	}

	private void ExplodeParticle()
	{
		if (frozenParticleReady)
		{
			frozenFXParticle.Play();
			frozenParticleReady = false;
		}
	}

	private void HandledLateUpdate()
	{
		HnadleStageUpdate(Time.deltaTime);
	}
}
