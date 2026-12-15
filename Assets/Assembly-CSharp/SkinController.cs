using System.Collections;
using System.Collections.Generic;
using System.Text;
using Character;
using GreenEffect;
using Recreate.Scripts.Character;
using UnityEngine;
using XFurStudio;

public class SkinController : MonoBehaviour, MainController.IIsInGameChangedCallback
{
	public interface ISkinChangedCallbacks
	{
		void OnSkinChanged(SkinController skinController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData);
	}

	private HashSet<ISkinChangedCallbacks> m_SkinChangedCallbackses = new HashSet<ISkinChangedCallbacks>();

	public readonly SkinColorData currentSkinColorData = new SkinColorData();

	private MainController m_MainController;

	private SkinTransformUpdater[] m_SkinTransformUpdaters = new SkinTransformUpdater[15];

	private SkinTransformUpdater m_RootSkinTransformUpdater;

	private Vector3 m_ForcedPosition;

	private Quaternion m_ForceRotation;

	private bool m_IsForcePosition;

	private PhysicCharacterController m_physicCharacterController;

	private HashSet<Collider> m_collidersOnCharacter = new HashSet<Collider>();

	private Vector3 m_LobbyOffset = new Vector3(-2000f, 0f, 0f);

	private BuffManager m_currentBuffManager;

	private MainController.EyeState m_EyeState = MainController.EyeState.Normal;

	private byte m_buffMask;

	private GameObject m_PrevSkinGo;

	public Transform skinHipTransform { get; private set; }

	private MainController mainController
	{
		get
		{
			if (m_MainController == null)
			{
				m_MainController = GetComponent<MainController>();
			}
			return m_MainController;
		}
	}

	public SkinnedMeshRenderer[] meshRenderers { get; private set; }

	public SkinTransformUpdater hipSkinTransformUpdater { get; private set; }

	public GearMananger gearController { get; private set; }

	public MainController.EyeState EyeState
	{
		set
		{
			if (m_EyeState != value)
			{
				m_EyeState = value;
				if (gearController != null)
				{
					gearController.EyeState = value;
				}
			}
		}
	}

	public byte BuffMask
	{
		set
		{
			if (m_buffMask != value)
			{
				m_buffMask = value;
				if (m_currentBuffManager != null)
				{
					m_currentBuffManager.buffMask = value;
				}
			}
		}
	}

	public void AddSkinChangedCallback(ISkinChangedCallbacks callbacks)
	{
		m_SkinChangedCallbackses.Add(callbacks);
	}

	public void RemoveSkinChangedCallback(ISkinChangedCallbacks callbacks)
	{
		m_SkinChangedCallbackses.Remove(callbacks);
	}

	public void Show()
	{
		if (meshRenderers != null)
		{
			SkinnedMeshRenderer[] array = meshRenderers;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
			{
				skinnedMeshRenderer.enabled = true;
			}
		}
	}

	public void Hide()
	{
		if (meshRenderers != null)
		{
			SkinnedMeshRenderer[] array = meshRenderers;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
			{
				skinnedMeshRenderer.enabled = false;
			}
		}
	}

	private void Awake()
	{
		if (mainController != null)
		{
			mainController.AddIsInGameChangedCallback(this);
		}
	}

	private void Start()
	{
		m_physicCharacterController = GetComponent<PhysicCharacterController>();
		foreach (Rigidbody rigidbody in m_physicCharacterController.rigidbodies)
		{
			m_collidersOnCharacter.Add(rigidbody.GetComponent<Collider>());
		}
	}

	private void OnDestroy()
	{
		if (currentSkinColorData.skinColorGo != null)
		{
			Object.Destroy(currentSkinColorData.skinColorGo);
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[mainController:{0}", mainController);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	private void ChangeSkin(SkinColorData newSkinColorData)
	{
		Debug.LogFormat("[SkinController] ChangeSkin newSkinColorData:{0}, this:{1}", newSkinColorData, this);
		if (m_PrevSkinGo != null)
		{
			Object.Destroy(m_PrevSkinGo);
		}
		m_PrevSkinGo = currentSkinColorData.skinColorGo;
		SkinColorData oriSkinColorData = new SkinColorData
		{
			skinName = currentSkinColorData.skinName,
			colorIndex = currentSkinColorData.colorIndex,
			isSolo = currentSkinColorData.isSolo,
			skinColorName = currentSkinColorData.skinColorName,
			skinColorGo = currentSkinColorData.skinColorGo,
			sprite = currentSkinColorData.sprite
		};
		currentSkinColorData.skinName = newSkinColorData.skinName;
		currentSkinColorData.colorIndex = newSkinColorData.colorIndex;
		currentSkinColorData.isSolo = newSkinColorData.isSolo;
		currentSkinColorData.skinColorName = newSkinColorData.skinColorName;
		currentSkinColorData.skinColorGo = Object.Instantiate(newSkinColorData.skinColorGo, m_LobbyOffset, Quaternion.identity);
		currentSkinColorData.sprite = newSkinColorData.sprite;
		if (currentSkinColorData.skinColorGo != null)
		{
			Transform transform = currentSkinColorData.skinColorGo.transform.Find("Body");
			if (transform != null)
			{
				XFur_System component = transform.GetComponent<XFur_System>();
				if (component != null)
				{
					for (int i = 0; i < component.materialProfiles.Length; i++)
					{
						XFur_MaterialProperties xFur_MaterialProperties = component.materialProfiles[i];
						xFur_MaterialProperties.furmatFurUV1 *= 2f;
					}
				}
			}
		}
		SetupMeshReference();
		gearController = currentSkinColorData.skinColorGo.GetComponent<GearMananger>();
		gearController.currentMainController = mainController;
		m_currentBuffManager = currentSkinColorData.skinColorGo.GetComponent<BuffManager>();
		if (mainController.characterSoundManager != null)
		{
			mainController.characterSoundManager.currentBuffManager = m_currentBuffManager;
		}
		else
		{
			Debug.LogWarning("[SkinController] ChangeSkin characterSoundManager is null");
		}
		if (currentSkinColorData.skinColorGo.GetComponent<EffectTarget>() != null)
		{
			currentSkinColorData.skinColorGo.GetComponent<EffectTarget>().powerUpParam.physicCharacterController = mainController.physicCharacterController;
		}
		StartCoroutine(GetPostSetUpSkinCoroutine());
		DynamicBone[] components = currentSkinColorData.skinColorGo.GetComponents<DynamicBone>();
		foreach (DynamicBone dynamicBone in components)
		{
			dynamicBone.IgnoredColliders = m_collidersOnCharacter;
		}
		CharacterMouthController component2 = currentSkinColorData.skinColorGo.GetComponent<CharacterMouthController>();
		if (component2 != null)
		{
			component2.MainController = mainController;
		}
		foreach (ISkinChangedCallbacks skinChangedCallbackse in m_SkinChangedCallbackses)
		{
			skinChangedCallbackse.OnSkinChanged(this, oriSkinColorData, currentSkinColorData);
		}
	}

	public bool ChangeSoloSkin(string skinName, int colorIndex)
	{
		SkinData skinDataByName = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByName(skinName);
		if (skinDataByName == null)
		{
			return false;
		}
		SkinColorData soloSkinColorData = AutoCreateSingleton<SkinLoadManager>.singleton.GetSoloSkinColorData(skinName, colorIndex);
		if (currentSkinColorData.skinName == soloSkinColorData.skinName && currentSkinColorData.colorIndex == soloSkinColorData.colorIndex)
		{
			return false;
		}
		ChangeSkin(soloSkinColorData);
		return true;
	}

	public bool ChangeTeamSkin(string skinName, int teamIndex, int colorIndex)
	{
		SkinData skinDataByName = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByName(skinName);
		if (skinDataByName == null)
		{
			return false;
		}
		SkinColorData teamSkinColorData = AutoCreateSingleton<SkinLoadManager>.singleton.GetTeamSkinColorData(skinName, teamIndex, colorIndex);
		if (currentSkinColorData.skinName == teamSkinColorData.skinName && currentSkinColorData.colorIndex == teamSkinColorData.colorIndex)
		{
			return false;
		}
		ChangeSkin(teamSkinColorData);
		return true;
	}

	private IEnumerator GetPostSetUpSkinCoroutine()
	{
		m_RootSkinTransformUpdater.ForcePositionAndRotation(mainController.skeletonHip.position + m_LobbyOffset, mainController.skeletonHip.rotation);
		Debug.LogFormat("[SkinController] GetPostSetUpSkinCoroutine 0, Position:{0}, Rotation:{1}", mainController.skeletonHip.position + m_LobbyOffset, mainController.skeletonHip.rotation);
		yield return null;
		if (m_IsForcePosition)
		{
			m_RootSkinTransformUpdater.ForcePositionAndRotation(m_ForcedPosition, m_ForceRotation);
			Debug.LogFormat("[SkinController] GetPostSetUpSkinCoroutine 1, Position:{0}, Rotation:{1}", m_ForcedPosition, m_ForceRotation);
		}
		else
		{
			m_RootSkinTransformUpdater.ResetPositionAndRotation();
		}
		yield return null;
		if (m_PrevSkinGo != null)
		{
			Object.Destroy(m_PrevSkinGo);
			m_PrevSkinGo = null;
		}
	}

	private void SetupMeshReference()
	{
		meshRenderers = currentSkinColorData.skinColorGo.GetComponentsInChildren<SkinnedMeshRenderer>();
		CharacterSkinRoot component = currentSkinColorData.skinColorGo.GetComponent<CharacterSkinRoot>();
		skinHipTransform = component.hip;
		m_RootSkinTransformUpdater = component.rootSkinTransformUpdater;
		hipSkinTransformUpdater = component.hipSkinTransformUpdater;
		component.rootSkinTransformUpdater.partToFollow = base.transform;
		component.hipSkinTransformUpdater.partToFollow = mainController.skeletonHip;
		component.lThighSkinTransformUpdater.partToFollow = mainController.skeletonLThigh;
		component.lCalfL01SkinTransformUpdater.partToFollow = mainController.skeletonLCalf01;
		component.rThighSkinTransformUpdater.partToFollow = mainController.skeletonRThigh;
		component.rCalf01SkinTransformUpdater.partToFollow = mainController.skeletonRCalf01;
		component.waist02SkinTransformUpdater.partToFollow = mainController.skeletonWaist02;
		component.chest01SkinTransformUpdater.partToFollow = mainController.skeletonChest01;
		component.head01SkinTransformUpdater.partToFollow = mainController.skeletonHead01;
		component.lArmSkinTransformUpdater.partToFollow = mainController.skeletonLArm;
		component.lUpperArm01SkinTransformUpdater.partToFollow = mainController.skeletonUpperArmL01;
		component.lForeArm01SkinTransformUpdater.partToFollow = mainController.skeletonForeArmL01;
		component.rArmSkinTransformUpdater.partToFollow = mainController.skeletonRArm;
		component.rUpperArm01SkinTransformUpdater.partToFollow = mainController.skeletonUpperArmR01;
		component.rForeArm01SkinTransformUpdater.partToFollow = mainController.skeletonForeArmR01;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			base.gameObject.AddComponent<TransformReplayHelper>();
			component.hip.gameObject.AddComponent<TransformReplayHelper>();
			component.lThigh.gameObject.AddComponent<TransformReplayHelper>();
			component.lCalfL01.gameObject.AddComponent<TransformReplayHelper>();
			component.rThigh.gameObject.AddComponent<TransformReplayHelper>();
			component.rCalf01.gameObject.AddComponent<TransformReplayHelper>();
			component.waist02.gameObject.AddComponent<TransformReplayHelper>();
			component.chest01.gameObject.AddComponent<TransformReplayHelper>();
			component.head01.gameObject.AddComponent<TransformReplayHelper>();
			component.lArm.gameObject.AddComponent<TransformReplayHelper>();
			component.lUpperArm01.gameObject.AddComponent<TransformReplayHelper>();
			component.lForeArm01.gameObject.AddComponent<TransformReplayHelper>();
			component.rArm.gameObject.AddComponent<TransformReplayHelper>();
			component.rUpperArm01.gameObject.AddComponent<TransformReplayHelper>();
			component.rForeArm01.gameObject.AddComponent<TransformReplayHelper>();
		}
		m_SkinTransformUpdaters[0] = component.rootSkinTransformUpdater;
		m_SkinTransformUpdaters[1] = component.hipSkinTransformUpdater;
		m_SkinTransformUpdaters[2] = component.lThighSkinTransformUpdater;
		m_SkinTransformUpdaters[3] = component.lCalfL01SkinTransformUpdater;
		m_SkinTransformUpdaters[4] = component.rThighSkinTransformUpdater;
		m_SkinTransformUpdaters[5] = component.rCalf01SkinTransformUpdater;
		m_SkinTransformUpdaters[6] = component.waist02SkinTransformUpdater;
		m_SkinTransformUpdaters[7] = component.chest01SkinTransformUpdater;
		m_SkinTransformUpdaters[8] = component.head01SkinTransformUpdater;
		m_SkinTransformUpdaters[9] = component.lArmSkinTransformUpdater;
		m_SkinTransformUpdaters[10] = component.lUpperArm01SkinTransformUpdater;
		m_SkinTransformUpdaters[11] = component.lForeArm01SkinTransformUpdater;
		m_SkinTransformUpdaters[12] = component.rArmSkinTransformUpdater;
		m_SkinTransformUpdaters[13] = component.rUpperArm01SkinTransformUpdater;
		m_SkinTransformUpdaters[14] = component.rForeArm01SkinTransformUpdater;
		AddSimulateHeadMove(component.chest01, component.head01);
	}

	private void AddSimulateHeadMove(Transform skinChest, Transform skinHead)
	{
		GameObject gameObject = new GameObject("simulateHeadMove");
		gameObject.transform.SetParent(skinChest, worldPositionStays: false);
		skinHead.SetParent(gameObject.transform, worldPositionStays: true);
		SimulateHeadMove simulateHeadMove = gameObject.AddComponent<SimulateHeadMove>();
		if (mainController != null)
		{
			mainController.simulateHeadMove = simulateHeadMove;
		}
	}

	public void ForcePositionAndRotation(Vector3 position, Quaternion rotation)
	{
		if (!m_IsForcePosition || !(m_ForcedPosition == position) || !(m_ForceRotation == rotation))
		{
			m_IsForcePosition = true;
			m_ForcedPosition = position;
			m_ForceRotation = rotation;
			if (currentSkinColorData.skinColorGo != null)
			{
				m_RootSkinTransformUpdater.ForcePositionAndRotation(m_ForcedPosition, m_ForceRotation);
				Debug.LogFormat("[SkinController] ForcePositionAndRotation, Position:{0}, Rotation:{1}", m_ForcedPosition, m_ForceRotation);
			}
		}
	}

	public void ResetSkinPositionAndRotation()
	{
		m_IsForcePosition = false;
		if (m_RootSkinTransformUpdater != null)
		{
			m_RootSkinTransformUpdater.ResetPositionAndRotation();
		}
	}

	public void PauseSkinTransformUpdater()
	{
		SkinTransformUpdater[] skinTransformUpdaters = m_SkinTransformUpdaters;
		foreach (SkinTransformUpdater skinTransformUpdater in skinTransformUpdaters)
		{
			if (!(skinTransformUpdater == null))
			{
				skinTransformUpdater.Freeze();
			}
		}
	}

	public void ResumeSkinTransformUpdater()
	{
		SkinTransformUpdater[] skinTransformUpdaters = m_SkinTransformUpdaters;
		foreach (SkinTransformUpdater skinTransformUpdater in skinTransformUpdaters)
		{
			if (!(skinTransformUpdater == null))
			{
				skinTransformUpdater.Unfreeze();
			}
		}
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController mainController, bool isInGame)
	{
		if (!isInGame || currentSkinColorData == null)
		{
			return;
		}
		GameObject skinColorGo = currentSkinColorData.skinColorGo;
		if (!(skinColorGo != null))
		{
			return;
		}
		Transform transform = skinColorGo.transform.Find("Body");
		if (!(transform != null))
		{
			return;
		}
		XFur_System component = transform.GetComponent<XFur_System>();
		if (component != null)
		{
			for (int i = 0; i < component.materialProfiles.Length; i++)
			{
				XFur_MaterialProperties xFur_MaterialProperties = component.materialProfiles[i];
				xFur_MaterialProperties.furmatFurUV1 *= 0.5f;
			}
		}
	}

	public int GetCurrentSkinColor()
	{
		return currentSkinColorData.colorIndex;
	}

	public string GetCurrentSkinName()
	{
		return currentSkinColorData.skinName;
	}
}
