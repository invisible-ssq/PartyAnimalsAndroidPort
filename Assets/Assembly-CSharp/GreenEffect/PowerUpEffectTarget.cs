using System.Collections.Generic;
using UnityEngine;
using XFurStudio;

namespace GreenEffect;

public sealed class PowerUpEffectTarget : StageBasedEffect
{
	private float m_Progress;

	private Material m_MaskMaterial;

	[Header("Mask Rendering")]
	public List<MaterialPropertyFloat> maskRenderingData;

	public Renderer[] maskRenderers;

	private RenderObject m_MaskRender;

	public readonly int maskRT_ID = 0;

	[Header("Effect Control")]
	public PowerUpFXData powerUpData;

	public Light powerUpLight;

	public float currentPowerUpPhase;

	public float powerUpFXLightIntensity = 5f;

	public float powerUpFXFresnelBoostIntensity = 10f;

	private XFur_System[] m_XFurSystem;

	public Renderer[] characterSkin;

	public Renderer[] powerUpBillboards;

	public PhysicCharacterController physicCharacterController;

	public GearMananger characterGearManager;

	private const string maskShaderName = "Hidden/CharacterSkinMask";

	private Vector2 m_Randonmess;

	private readonly int propertyID_ScreenSpeed = Shader.PropertyToID("_ScreenSpeed");

	private readonly int propertyID_Randomness = Shader.PropertyToID("_Randomness");

	private readonly int propertyID_PowerUpIntensity = Shader.PropertyToID("_PowerUpIntensity");

	private readonly int propertyID_PowerUpFxPhase = Shader.PropertyToID("_PowerUpFXPhase");

	public const float screenSpeedFixScale = -0.5f;

	private Vector3 m_CharactorVector;

	private MaterialPropertyBlock[] m_BillboardPropertyBlocks;

	private MaterialPropertyBlock[] m_GearManagerRendererPropertyBlock;

	private Vector2 m_ScreenSpeed;

	public Transform tailTransform;

	public GameObject powerUpFXBillboardPrefab;

	public GameObject powerUpFXLightPrefab;

	public Transform hip;

	public Transform chest;

	public Transform head;

	public Transform leftFoot;

	public Transform rightFoot;

	public Transform leftArm;

	public Transform rightArm;

	public Transform body;

	private bool referencesInitialized;

	private MeshRenderer m_HeadBillboard;

	private MeshRenderer m_ExtraHeadBillboard;

	private MeshRenderer m_ChestBillboard;

	private MeshRenderer m_HipBillboard;

	private MeshRenderer m_TailBillboard;

	private MeshRenderer m_LeftArmBillboard;

	private MeshRenderer m_RightArmBillboard;

	private MeshRenderer m_LeftHandBillboard;

	private MeshRenderer m_RightHandBillboard;

	private MeshRenderer m_LeftFootBillboard;

	private MeshRenderer m_RightFootBillboard;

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
		m_Progress = progress01 * 0.5f;
		currentPowerUpPhase = progress01;
		if (progress01 == 0f)
		{
			OnFXStart();
		}
		else
		{
			OnFXPlaying();
		}
	}

	protected override void OnWaitingEndPhase()
	{
		currentPowerUpPhase = 1f;
		OnFXPlaying();
	}

	protected override void OnEndPhaseUpdate(float progress01)
	{
		currentPowerUpPhase = 1f - progress01;
		m_Progress = progress01 * 0.5f + 0.5f;
		if (progress01 == 1f)
		{
			OnFXFinished();
		}
		else
		{
			OnFXPlaying();
		}
	}

	public override void OnEnable()
	{
		base.OnEnable();
		if (powerUpData == null)
		{
			Debug.LogError("PowerUpData is not set !", base.gameObject);
		}
		else
		{
			startPhaseDuration = powerUpData.data.powerUpTime;
			endPhaseDuration = powerUpData.data.powerUpTime;
		}
		if (m_MaskRender != null)
		{
			if (m_MaskMaterial == null)
			{
				m_MaskMaterial = new Material(Shader.Find("Hidden/CharacterSkinMask"));
			}
			m_MaskRender.material = m_MaskMaterial;
			AutoCreateSingleton<EffectSystem>.singleton.Add(m_MaskRender);
		}
		m_Randonmess = new Vector2(Random.Range(0f, 1f), Random.Range(0f, 1f));
		UpdateManager.AddToLateUpdate(OnUpdate);
		AutoCreateSingleton<EffectSystem>.singleton.RegisterEffectComponent(this);
	}

	private void MaskRenderOnWillExecute(RenderObject obj, Camera camera)
	{
		bool flag = false;
		if (physicCharacterController != null && currentPowerUpPhase > 0f && currentPowerUpPhase <= 1f)
		{
			m_CharactorVector = physicCharacterController.CharacterVelocity;
			Vector3 vector = Vector3.ProjectOnPlane(m_CharactorVector, camera.transform.forward) * (Time.deltaTime * -0.5f);
			m_ScreenSpeed += new Vector2(vector.x, vector.y);
		}
		if (m_BillboardPropertyBlocks == null)
		{
			m_BillboardPropertyBlocks = new MaterialPropertyBlock[powerUpBillboards.Length];
		}
		for (int i = 0; i < powerUpBillboards.Length; i++)
		{
			MaterialPropertyBlock materialPropertyBlock = m_BillboardPropertyBlocks[i];
			if (materialPropertyBlock == null)
			{
				materialPropertyBlock = new MaterialPropertyBlock();
				m_BillboardPropertyBlocks[i] = materialPropertyBlock;
			}
			powerUpBillboards[i].GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetVector(propertyID_ScreenSpeed, m_ScreenSpeed);
			materialPropertyBlock.SetVector(propertyID_Randomness, m_Randonmess);
			powerUpBillboards[i].SetPropertyBlock(materialPropertyBlock);
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		AutoCreateSingleton<EffectSystem>.singleton.UnregisterEffectComponent(this);
		if (m_MaskRender != null)
		{
			AutoCreateSingleton<EffectSystem>.singleton.Remove(m_MaskRender);
		}
		if (m_MaskMaterial != null)
		{
			Object.DestroyImmediate(m_MaskMaterial);
		}
		UpdateManager.StopLateUpdate(OnUpdate);
		m_BillboardPropertyBlocks = null;
		m_GearManagerRendererPropertyBlock = null;
	}

	private void InitReferences()
	{
		if (powerUpFXBillboardPrefab == null)
		{
			Debug.LogError("PowerUpFXBillboard prefab is null");
		}
		List<Renderer> list = new List<Renderer>();
		GameObject gameObject = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject.transform.parent = head;
		gameObject.transform.localPosition = new Vector3(-0.374f, 0f, 0f);
		gameObject.transform.localScale = new Vector3(2.06f, 2.06f, 2.06f);
		gameObject.name = "HeadPowerUpFX";
		m_HeadBillboard = gameObject.GetComponent<MeshRenderer>();
		list.Add(m_HeadBillboard);
		GameObject gameObject2 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject2.transform.parent = head;
		gameObject2.transform.localPosition = new Vector3(-0.374f, 0f, 0f);
		gameObject2.transform.localScale = new Vector3(2.06f, 2.06f, 2.06f);
		gameObject2.name = "ExtraHeadPowerUpFX";
		m_ExtraHeadBillboard = gameObject2.GetComponent<MeshRenderer>();
		list.Add(m_ExtraHeadBillboard);
		GameObject gameObject3 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject3.transform.parent = chest;
		gameObject3.transform.localPosition = new Vector3(-0.142f, 0f, 0f);
		gameObject3.transform.localScale = new Vector3(2f, 2f, 2f);
		gameObject3.name = "ChestPowerUpFX";
		m_ChestBillboard = gameObject3.GetComponent<MeshRenderer>();
		list.Add(m_ChestBillboard);
		GameObject gameObject4 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject4.transform.parent = hip;
		gameObject4.transform.localPosition = new Vector3(0f, 0.225f, 0f);
		gameObject4.transform.localScale = new Vector3(2f, 2f, 2f);
		gameObject4.name = "HipPowerUpFX";
		m_HipBillboard = gameObject4.GetComponent<MeshRenderer>();
		list.Add(m_HipBillboard);
		if (tailTransform != null)
		{
			GameObject gameObject5 = Object.Instantiate(powerUpFXBillboardPrefab);
			gameObject5.transform.parent = tailTransform;
			gameObject5.transform.localPosition = new Vector3(0f, 0f, 0f);
			gameObject5.transform.localScale = new Vector3(2f, 2f, 2f);
			gameObject5.name = "TailPowerUpFX";
			m_TailBillboard = gameObject5.GetComponent<MeshRenderer>();
			list.Add(m_TailBillboard);
		}
		GameObject gameObject6 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject6.transform.parent = leftFoot;
		gameObject6.transform.localPosition = new Vector3(0.014f, -0.022f, 0f);
		gameObject6.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject6.name = "LeftFootPowerUpFX";
		m_LeftFootBillboard = gameObject6.GetComponent<MeshRenderer>();
		list.Add(m_LeftFootBillboard);
		GameObject gameObject7 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject7.transform.parent = rightFoot;
		gameObject7.transform.localPosition = new Vector3(0.014f, 0.022f, 0f);
		gameObject7.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject7.name = "RightFootPowerUpFX";
		m_RightFootBillboard = gameObject7.GetComponent<MeshRenderer>();
		list.Add(m_RightFootBillboard);
		GameObject gameObject8 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject8.transform.parent = leftArm;
		gameObject8.transform.localPosition = new Vector3(-0.15f, -0.025f, 0f);
		gameObject8.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		gameObject8.name = "LeftArmPowerUpFX";
		m_LeftArmBillboard = gameObject8.GetComponent<MeshRenderer>();
		list.Add(m_LeftArmBillboard);
		GameObject gameObject9 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject9.transform.parent = rightArm;
		gameObject9.transform.localPosition = new Vector3(-0.15f, -0.025f, 0f);
		gameObject9.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		gameObject9.name = "RightArmPowerUpFX";
		m_RightArmBillboard = gameObject9.GetComponent<MeshRenderer>();
		list.Add(m_RightArmBillboard);
		GameObject gameObject10 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject10.transform.parent = leftArm;
		gameObject10.transform.localPosition = new Vector3(-0.35f, -0.025f, 0f);
		gameObject10.transform.localScale = new Vector3(1.69f, 1.69f, 1.69f);
		gameObject10.name = "LeftHandPowerUpFX";
		m_LeftHandBillboard = gameObject10.GetComponent<MeshRenderer>();
		list.Add(m_LeftHandBillboard);
		GameObject gameObject11 = Object.Instantiate(powerUpFXBillboardPrefab);
		gameObject11.transform.parent = rightArm;
		gameObject11.transform.localPosition = new Vector3(-0.35f, -0.025f, 0f);
		gameObject11.transform.localScale = new Vector3(1.69f, 1.69f, 1.69f);
		gameObject11.name = "RightHandPowerUpFX";
		m_RightHandBillboard = gameObject11.GetComponent<MeshRenderer>();
		list.Add(m_RightHandBillboard);
		PowerUpFXBillboardsInitial();
		GameObject gameObject12 = Object.Instantiate(powerUpFXLightPrefab, chest);
		gameObject12.transform.parent = chest;
		gameObject12.transform.localPosition = new Vector3(-0.142f, 0f, 0f);
		gameObject12.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject12.name = "PowerFXLight";
		powerUpLight = gameObject12.GetComponent<Light>();
		if (body != null)
		{
			maskRenderers = new Renderer[1];
			maskRenderers[0] = body.GetComponent<Renderer>();
			characterSkin = new Renderer[1];
			characterSkin[0] = maskRenderers[0];
		}
		powerUpBillboards = list.ToArray();
		m_MaskMaterial = new Material(Shader.Find("Hidden/CharacterSkinMask"));
		m_MaskRender = new RenderObject(maskRenderers, m_MaskMaterial, RenderPass.Pass0, (uint)maskRT_ID);
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 0f
		});
		m_MaskRender.onWillExecute += MaskRenderOnWillExecute;
		if (maskRenderingData != null)
		{
			for (int i = 0; i < maskRenderingData.Count; i++)
			{
				m_MaskRender.SetMaterialProperty(maskRenderingData[i]);
			}
		}
		AutoCreateSingleton<EffectSystem>.singleton.Add(m_MaskRender);
		for (int j = 0; j < powerUpBillboards.Length; j++)
		{
			powerUpBillboards[j].enabled = false;
		}
		powerUpLight.enabled = false;
		powerUpLight.intensity = 0f;
		List<XFur_System> list2 = new List<XFur_System>();
		for (int k = 0; k < characterSkin.Length; k++)
		{
			XFur_System component = characterSkin[k].GetComponent<XFur_System>();
			if (component != null)
			{
				list2.Add(component);
			}
		}
		m_XFurSystem = list2.ToArray();
		referencesInitialized = true;
	}

	private void PowerUpFXBillboardsInitial()
	{
		m_HeadBillboard.transform.localScale = new Vector3(powerUpData.data.headBillboardSize, powerUpData.data.headBillboardSize, powerUpData.data.headBillboardSize);
		m_HeadBillboard.transform.localPosition = powerUpData.data.headBillboardPosition;
		if (powerUpData.data.hasExtraHeadBillboard)
		{
			m_ExtraHeadBillboard.transform.localScale = new Vector3(powerUpData.data.extraHeadBillboardSize, powerUpData.data.extraHeadBillboardSize, powerUpData.data.extraHeadBillboardSize);
			m_ExtraHeadBillboard.transform.localPosition = powerUpData.data.extraHeadBillboardPosition;
		}
		else
		{
			m_ExtraHeadBillboard.enabled = false;
		}
		m_ChestBillboard.transform.localScale = new Vector3(powerUpData.data.chestBillboardSize, powerUpData.data.chestBillboardSize, powerUpData.data.chestBillboardSize);
		m_HipBillboard.transform.localScale = new Vector3(powerUpData.data.hipBillboardSize, powerUpData.data.hipBillboardSize, powerUpData.data.hipBillboardSize);
		if (m_TailBillboard != null)
		{
			if (tailTransform != null)
			{
				m_TailBillboard.transform.localScale = new Vector3(powerUpData.data.tailBillboardSize, powerUpData.data.tailBillboardSize, powerUpData.data.tailBillboardSize);
			}
			else
			{
				m_TailBillboard.enabled = false;
			}
		}
	}

	private void OnUpdate()
	{
		HnadleStageUpdate(Time.deltaTime);
	}

	private void OnFXStart()
	{
		m_MaskRender.enabled = true;
		for (int i = 0; i < powerUpBillboards.Length; i++)
		{
			powerUpBillboards[i].enabled = true;
		}
		powerUpLight.enabled = true;
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 1f
		});
	}

	private void OnFXPlaying()
	{
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 1f
		});
		powerUpLight.intensity = powerUpData.data.powerUpAniCurve.Evaluate(currentPowerUpPhase) * powerUpFXLightIntensity;
		Renderer[] array = characterSkin;
		foreach (Renderer renderer in array)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetFloat(propertyID_PowerUpIntensity, powerUpData.data.powerUpAniCurve.Evaluate(currentPowerUpPhase) * powerUpFXFresnelBoostIntensity);
			renderer.SetPropertyBlock(materialPropertyBlock);
		}
		if (m_BillboardPropertyBlocks == null)
		{
			m_BillboardPropertyBlocks = new MaterialPropertyBlock[powerUpBillboards.Length];
		}
		for (int j = 0; j < powerUpBillboards.Length; j++)
		{
			MaterialPropertyBlock materialPropertyBlock2 = m_BillboardPropertyBlocks[j];
			if (materialPropertyBlock2 == null)
			{
				materialPropertyBlock2 = new MaterialPropertyBlock();
				m_BillboardPropertyBlocks[j] = materialPropertyBlock2;
			}
			powerUpBillboards[j].GetPropertyBlock(materialPropertyBlock2);
			materialPropertyBlock2.SetFloat(propertyID_PowerUpFxPhase, powerUpData.data.powerUpAniCurve.Evaluate(currentPowerUpPhase));
			powerUpBillboards[j].SetPropertyBlock(materialPropertyBlock2);
		}
		if (characterGearManager != null)
		{
			if (m_GearManagerRendererPropertyBlock == null)
			{
				m_GearManagerRendererPropertyBlock = new MaterialPropertyBlock[characterGearManager.allGearSkinnedMeshRenderers.Count];
			}
			if (m_GearManagerRendererPropertyBlock.Length != characterGearManager.allGearSkinnedMeshRenderers.Count)
			{
				m_GearManagerRendererPropertyBlock = new MaterialPropertyBlock[characterGearManager.allGearSkinnedMeshRenderers.Count];
			}
			for (int k = 0; k < characterGearManager.allGearSkinnedMeshRenderers.Count; k++)
			{
				MaterialPropertyBlock materialPropertyBlock3 = m_GearManagerRendererPropertyBlock[k];
				if (materialPropertyBlock3 == null)
				{
					materialPropertyBlock3 = new MaterialPropertyBlock();
					m_GearManagerRendererPropertyBlock[k] = materialPropertyBlock3;
				}
				characterGearManager.allGearSkinnedMeshRenderers[k].GetPropertyBlock(materialPropertyBlock3);
				materialPropertyBlock3.SetFloat(propertyID_PowerUpIntensity, powerUpData.data.powerUpAniCurve.Evaluate(currentPowerUpPhase) * powerUpFXFresnelBoostIntensity);
				characterGearManager.allGearSkinnedMeshRenderers[k].SetPropertyBlock(materialPropertyBlock3);
			}
		}
		for (int l = 0; l < m_XFurSystem.Length; l++)
		{
			float num = powerUpData.data.powerUpAniCurve.Evaluate(currentPowerUpPhase) * powerUpFXFresnelBoostIntensity;
			if (num > 0f)
			{
				m_XFurSystem[l].forceUpdate = true;
			}
			m_XFurSystem[l].materialProfiles[m_XFurSystem[l].materialProfileIndex].furmatPowerUpIntensity = num;
		}
	}

	private void OnFXFinished()
	{
		m_MaskRender.enabled = false;
		m_MaskRender.SetMaterialProperty(new MaterialPropertyFloat
		{
			name = "_MaskValue",
			value = 0f
		});
		powerUpLight.enabled = false;
		for (int i = 0; i < characterSkin.Length; i++)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			characterSkin[i].GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetFloat(propertyID_PowerUpIntensity, 0f);
			characterSkin[i].SetPropertyBlock(materialPropertyBlock);
		}
		for (int j = 0; j < powerUpBillboards.Length; j++)
		{
			MaterialPropertyBlock materialPropertyBlock2 = m_BillboardPropertyBlocks[j];
			if (materialPropertyBlock2 == null)
			{
				materialPropertyBlock2 = new MaterialPropertyBlock();
				m_BillboardPropertyBlocks[j] = materialPropertyBlock2;
			}
			powerUpBillboards[j].GetPropertyBlock(materialPropertyBlock2);
			materialPropertyBlock2.SetFloat(propertyID_PowerUpFxPhase, 0f);
			powerUpBillboards[j].SetPropertyBlock(materialPropertyBlock2);
			powerUpBillboards[j].enabled = false;
		}
		for (int k = 0; k < m_XFurSystem.Length; k++)
		{
			m_XFurSystem[k].materialProfiles[m_XFurSystem[k].materialProfileIndex].furmatPowerUpIntensity = 0f;
		}
		if (!(characterGearManager != null))
		{
			return;
		}
		if (m_GearManagerRendererPropertyBlock == null)
		{
			m_GearManagerRendererPropertyBlock = new MaterialPropertyBlock[characterGearManager.allGearSkinnedMeshRenderers.Count];
		}
		if (m_GearManagerRendererPropertyBlock.Length != characterGearManager.allGearSkinnedMeshRenderers.Count)
		{
			m_GearManagerRendererPropertyBlock = new MaterialPropertyBlock[characterGearManager.allGearSkinnedMeshRenderers.Count];
		}
		for (int l = 0; l < characterGearManager.allGearSkinnedMeshRenderers.Count; l++)
		{
			MaterialPropertyBlock materialPropertyBlock3 = m_GearManagerRendererPropertyBlock[l];
			if (materialPropertyBlock3 == null)
			{
				materialPropertyBlock3 = new MaterialPropertyBlock();
				m_GearManagerRendererPropertyBlock[l] = materialPropertyBlock3;
			}
			characterGearManager.allGearSkinnedMeshRenderers[l].GetPropertyBlock(materialPropertyBlock3);
			materialPropertyBlock3.SetFloat(propertyID_PowerUpIntensity, 0f);
			characterGearManager.allGearSkinnedMeshRenderers[l].SetPropertyBlock(materialPropertyBlock3);
		}
	}
}
