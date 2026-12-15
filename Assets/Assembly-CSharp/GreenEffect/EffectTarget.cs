using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

[DefaultExecutionOrder(-100)]
public class EffectTarget : MonoBehaviour
{
	[AttributeUsage(AttributeTargets.Field)]
	public class EffectComponentParameterAttribute : Attribute
	{
	}

	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class CommonPropertyAttribute : Attribute
	{
	}

	public interface ICharacterEffectParam<T>
	{
		T effectComponent { get; }

		void ApplyParam();

		void CreateCharacterFXElements(Transform character);

		void FetchCommonProperty(EffectTarget target);

		void PreAssignParameter(Transform character);
	}

	[Serializable]
	public class ElectrifyParam : ICharacterEffectParam<ElectricEffectTarget>
	{
		[Space(15f)]
		public GameObject electrifyFXParticlePrefab;

		public ElectrifyAniData electrifyData;

		public SkinnedMeshRenderer characterSkin;

		[CommonProperty]
		public List<MaterialPropertyFloat> maskRenderingData;

		public ElectricEffectTarget effectComponent { get; private set; }

		void ICharacterEffectParam<ElectricEffectTarget>.ApplyParam()
		{
			if (effectComponent == null)
			{
				Debug.Log("EffectComponent is Null!");
				return;
			}
			effectComponent.startPhaseDuration = 0f;
			effectComponent.endPhaseDuration = 0f;
			effectComponent.maskRenderingData = maskRenderingData;
			effectComponent.electrifyData = electrifyData;
		}

		void ICharacterEffectParam<ElectricEffectTarget>.FetchCommonProperty(EffectTarget target)
		{
			if (maskRenderingData == null)
			{
				maskRenderingData = new List<MaterialPropertyFloat>();
			}
			maskRenderingData.Clear();
			maskRenderingData.AddRange(target.maskRenderingData.ToArray());
		}

		public ElectrifyParam(Transform character)
		{
			try
			{
				characterSkin = character.Find("Body").GetComponent<SkinnedMeshRenderer>();
			}
			catch (Exception ex)
			{
				Debug.LogError("请检查角色骨骼配置是否正确\n" + ex.Message, character);
			}
		}

		[ContextMenu("PreAssignParameter")]
		public void PreAssignParameter(Transform character)
		{
			try
			{
				characterSkin = character.Find("Body").GetComponent<SkinnedMeshRenderer>();
			}
			catch (Exception ex)
			{
				Debug.LogError("请检查角色骨骼配置是否正确\n" + ex.Message, character);
			}
		}

		public void CreateCharacterFXElements(Transform character)
		{
			effectComponent = EffectTargetBase.AddComponent<ElectricEffectTarget>(character.gameObject);
			characterSkin = ((characterSkin == null) ? character.Find("Body").GetComponent<SkinnedMeshRenderer>() : characterSkin);
			if (characterSkin != null)
			{
				effectComponent.maskRenderers = new Renderer[1];
				effectComponent.maskRenderers[0] = characterSkin;
			}
			effectComponent.skeletonRenderers = new Renderer[0];
			Transform transform = character.Find("Skeleton");
			if (transform != null)
			{
				effectComponent.skeletonRenderers = new Renderer[1];
				effectComponent.skeletonRenderers[0] = transform.GetComponent<Renderer>();
			}
			effectComponent.startPhaseDuration = 0f;
			effectComponent.endPhaseDuration = 0f;
			effectComponent.maskRenderingData = maskRenderingData;
			effectComponent.electrifyData = electrifyData;
			effectComponent.characterSkin = characterSkin;
			effectComponent.electrifyFXParticlePrefab = electrifyFXParticlePrefab;
		}
	}

	[Serializable]
	public class PowerUpParam : ICharacterEffectParam<PowerUpEffectTarget>
	{
		[Header("Phase")]
		public float startPhaseDuration = 0.4f;

		public float endPhaseDuration = 0.4f;

		[Space(15f)]
		public Transform tailTransform;

		public GameObject powerUpFXBillboardPrefab = null;

		public GameObject powerUpFXLightPrefab = null;

		public float powerUpFXLightIntensity = 5f;

		public float powerUpFXFresnelBoostIntensity = 10f;

		public GearMananger characterGearManager;

		public PowerUpFXData powerUpData;

		public PhysicCharacterController physicCharacterController;

		public float screenSpeedFixScale = 0.2f;

		[SerializeField]
		private Transform body;

		[SerializeField]
		private Transform hip;

		[SerializeField]
		private Transform chest;

		[SerializeField]
		private Transform head;

		[SerializeField]
		private Transform leftFoot;

		[SerializeField]
		private Transform rightFoot;

		[SerializeField]
		private Transform leftArm;

		[SerializeField]
		private Transform rightArm;

		[CommonProperty]
		public List<MaterialPropertyFloat> maskRenderingData;

		public PowerUpEffectTarget effectComponent { get; private set; }

		void ICharacterEffectParam<PowerUpEffectTarget>.ApplyParam()
		{
			if (effectComponent == null)
			{
				Debug.Log("EffectComponent is Null!");
				return;
			}
			effectComponent.startPhaseDuration = startPhaseDuration;
			effectComponent.endPhaseDuration = endPhaseDuration;
			effectComponent.powerUpData = powerUpData;
			effectComponent.maskRenderingData = maskRenderingData;
			effectComponent.powerUpFXLightIntensity = powerUpFXLightIntensity;
			effectComponent.powerUpFXFresnelBoostIntensity = powerUpFXFresnelBoostIntensity;
			effectComponent.physicCharacterController = physicCharacterController;
			effectComponent.body = body;
			effectComponent.hip = hip;
			effectComponent.chest = chest;
			effectComponent.head = head;
			effectComponent.leftFoot = leftFoot;
			effectComponent.rightFoot = rightFoot;
			effectComponent.leftArm = leftArm;
			effectComponent.rightArm = rightArm;
			effectComponent.tailTransform = tailTransform;
			effectComponent.characterGearManager = characterGearManager;
		}

		void ICharacterEffectParam<PowerUpEffectTarget>.FetchCommonProperty(EffectTarget target)
		{
			if (maskRenderingData == null)
			{
				maskRenderingData = new List<MaterialPropertyFloat>();
			}
			maskRenderingData.Clear();
			maskRenderingData.AddRange(target.maskRenderingData.ToArray());
		}

		public PowerUpParam(Transform character)
		{
			PreAssignParameter(character);
		}

		[ContextMenu("PreAssignParameter")]
		public void PreAssignParameter(Transform character)
		{
			try
			{
				body = character.Find("Body");
				hip = character.Find("Body_hip");
				chest = hip.transform.Find("Body_Chest_01");
				head = chest.transform.Find("Body_Head_01");
				leftFoot = hip.transform.Find("Body_Calf_L_01");
				rightFoot = hip.transform.Find("Body_Calf_R_01");
				leftArm = chest.transform.Find("Body_L_Arm").transform.Find("Body_ForeArm_L_01");
				rightArm = chest.transform.Find("Body_R_Arm").transform.Find("Body_ForeArm_R_01");
			}
			catch (Exception ex)
			{
				Debug.LogError("请检查角色骨骼配置是否正确\n" + ex.Message, character);
			}
		}

		public void CreateCharacterFXElements(Transform character)
		{
			effectComponent = EffectTargetBase.AddComponent<PowerUpEffectTarget>(character.gameObject);
			effectComponent.startPhaseDuration = startPhaseDuration;
			effectComponent.endPhaseDuration = endPhaseDuration;
			effectComponent.powerUpData = powerUpData;
			effectComponent.maskRenderingData = maskRenderingData;
			effectComponent.powerUpFXLightIntensity = powerUpFXLightIntensity;
			effectComponent.powerUpFXFresnelBoostIntensity = powerUpFXFresnelBoostIntensity;
			effectComponent.physicCharacterController = physicCharacterController;
			effectComponent.powerUpFXBillboardPrefab = powerUpFXBillboardPrefab;
			effectComponent.powerUpFXLightPrefab = powerUpFXLightPrefab;
			effectComponent.characterGearManager = characterGearManager;
			effectComponent.body = body;
			effectComponent.hip = hip;
			effectComponent.chest = chest;
			effectComponent.head = head;
			effectComponent.leftFoot = leftFoot;
			effectComponent.rightFoot = rightFoot;
			effectComponent.leftArm = leftArm;
			effectComponent.rightArm = rightArm;
			effectComponent.tailTransform = tailTransform;
		}
	}

	[Serializable]
	public class FrozenParam : ICharacterEffectParam<FrozenEffectTarget>
	{
		[Header("Phase")]
		public float freezeDuration = 0.9f;

		public float cracksDuration = 5f;

		public float unFreezeDuration = 0.3f;

		[Space(15f)]
		public Material frozenSkinMat;

		public GameObject frozenFXParticlePrefab;

		public SkinnedMeshRenderer characterSkin;

		public FrozenEffectTarget effectComponent { get; private set; }

		public FrozenParam(Transform character)
		{
			characterSkin = character.Find("Body").GetComponent<SkinnedMeshRenderer>();
		}

		void ICharacterEffectParam<FrozenEffectTarget>.ApplyParam()
		{
			if (effectComponent == null)
			{
				Debug.Log("EffectComponent is Null!");
				return;
			}
			effectComponent.freezeDuration = freezeDuration;
			effectComponent.cracksDuration = cracksDuration;
			effectComponent.unFreezeDuration = unFreezeDuration;
			effectComponent.frozenFXParticlePrefab = frozenFXParticlePrefab;
			effectComponent.frozenSkinMat = frozenSkinMat;
			effectComponent.characterSkin = characterSkin;
		}

		void ICharacterEffectParam<FrozenEffectTarget>.FetchCommonProperty(EffectTarget target)
		{
		}

		[ContextMenu("PreAssignParameter")]
		public void PreAssignParameter(Transform character)
		{
			characterSkin = character.Find("Body").GetComponent<SkinnedMeshRenderer>();
		}

		public void CreateCharacterFXElements(Transform character)
		{
			effectComponent = EffectTargetBase.AddComponent<FrozenEffectTarget>(character.gameObject);
			effectComponent.freezeDuration = freezeDuration;
			effectComponent.cracksDuration = cracksDuration;
			effectComponent.unFreezeDuration = unFreezeDuration;
			effectComponent.frozenFXParticlePrefab = frozenFXParticlePrefab;
			effectComponent.frozenSkinMat = frozenSkinMat;
			effectComponent.characterSkin = characterSkin;
		}
	}

	public List<MaterialPropertyFloat> maskRenderingData;

	[EffectComponentParameter]
	public ElectrifyParam electrifyParam;

	[EffectComponentParameter]
	public PowerUpParam powerUpParam;

	[EffectComponentParameter]
	public FrozenParam forzenParam;

	private void Reset()
	{
		Transform transform = base.transform.Find("Body");
		if (transform == null)
		{
			for (int i = 0; i < base.transform.childCount; i++)
			{
				if (base.transform.GetChild(i).name.ToLower() == "body")
				{
					transform = base.transform.GetChild(i);
					Debug.Log("[EffectTarget] GameObject [" + transform.name + "] name fixed", transform);
					transform.name = "Body";
					break;
				}
			}
			if (transform == null)
			{
				Debug.LogError("警告 , 未找到角色皮肤对象，请检查   ！！！");
				return;
			}
		}
		if (transform.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length != 1)
		{
		}
		electrifyParam = new ElectrifyParam(base.transform);
		powerUpParam = new PowerUpParam(base.transform);
		forzenParam = new FrozenParam(base.transform);
	}

	private void Awake()
	{
		electrifyParam.CreateCharacterFXElements(base.transform);
		powerUpParam.CreateCharacterFXElements(base.transform);
		forzenParam.CreateCharacterFXElements(base.transform);
		SyncCommonProperties();
		ApplyParamToEffectComponent();
	}

	private void OnEnable()
	{
		forzenParam.effectComponent.OnEnable();
		powerUpParam.effectComponent.OnEnable();
		electrifyParam.effectComponent.OnEnable();
	}

	private void OnDisable()
	{
		forzenParam.effectComponent.OnDisable();
		powerUpParam.effectComponent.OnDisable();
		electrifyParam.effectComponent.OnDisable();
	}

	public void ApplyParamToEffectComponent()
	{
		((ICharacterEffectParam<FrozenEffectTarget>)forzenParam).ApplyParam();
		((ICharacterEffectParam<PowerUpEffectTarget>)powerUpParam).ApplyParam();
		((ICharacterEffectParam<ElectricEffectTarget>)electrifyParam).ApplyParam();
	}

	public void SyncCommonProperties()
	{
		((ICharacterEffectParam<FrozenEffectTarget>)forzenParam).FetchCommonProperty(this);
		((ICharacterEffectParam<PowerUpEffectTarget>)powerUpParam).FetchCommonProperty(this);
		((ICharacterEffectParam<ElectricEffectTarget>)electrifyParam).FetchCommonProperty(this);
	}
}
