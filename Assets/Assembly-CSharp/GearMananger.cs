using System.Collections.Generic;
using Character;
using UnityEngine;

[ExecuteInEditMode]
public class GearMananger : MonoBehaviour
{
	public GameObject characterEye;

	private GameObject m_CurrentCharacterEye;

	public List<GameObject> otherGears;

	private List<GameObject> currentOtherGearGos = new List<GameObject>();

	private List<GearBase> currentOtherGears = new List<GearBase>();

	private List<SkinnedMeshRenderer> m_allGearSkinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	private GearEye _currentGearEye;

	public SkinnedMeshRenderer selfSkinnedMeshRenderer;

	[HideInInspector]
	public List<DynamicBoneColliderBase> dynamicBoneColliders;

	private MainController.EyeState m_EyeState = MainController.EyeState.Normal;

	private MainController m_currentMainController;

	[Space(30f)]
	public Gradient skinColorGradient;

	[Space(30f)]
	private GradientColorKey[] tempColorKeys;

	private GradientAlphaKey[] tempAlphaKeys;

	public Gradient gradientPreview;

	private Gradient smokeGradient = new Gradient();

	public Sprite portrait;

	private GameObject currentCharacterEye
	{
		get
		{
			if (m_CurrentCharacterEye == null)
			{
				if (characterEye == null)
				{
					Debug.LogErrorFormat("[GearMananger] characterEye is null, gameObject.name:{0}", base.gameObject.name);
				}
				else
				{
					m_CurrentCharacterEye = SpawnGear(characterEye);
					Debug.LogErrorFormat("[GearMananger] get is called before Awake");
				}
			}
			return m_CurrentCharacterEye;
		}
		set
		{
			if (!(m_CurrentCharacterEye != value))
			{
				return;
			}
			m_CurrentCharacterEye = value;
			if (currentCharacterEye != null && currentMainController != null)
			{
				CharacterEyeMatChangeParameters component = currentCharacterEye.GetComponent<CharacterEyeMatChangeParameters>();
				if (component != null)
				{
					component.AddThisToOnIsInGameChangedCallback(currentMainController);
				}
			}
		}
	}

	public List<SkinnedMeshRenderer> allGearSkinnedMeshRenderers => m_allGearSkinnedMeshRenderers;

	private GearEye currentGearEye
	{
		get
		{
			if (_currentGearEye == null)
			{
				_currentGearEye = currentCharacterEye.GetComponent<GearEye>();
			}
			return _currentGearEye;
		}
	}

	public MainController.EyeState EyeState
	{
		set
		{
			m_EyeState = value;
			currentGearEye.NewEyeState = value;
		}
	}

	public MainController currentMainController
	{
		get
		{
			return m_currentMainController;
		}
		set
		{
			if (!(m_currentMainController != value))
			{
				return;
			}
			m_currentMainController = value;
			if (currentCharacterEye != null && value != null)
			{
				CharacterEyeMatChangeParameters component = currentCharacterEye.GetComponent<CharacterEyeMatChangeParameters>();
				if (component != null)
				{
					component.AddThisToOnIsInGameChangedCallback(value);
				}
			}
		}
	}

	private void Awake()
	{
		currentCharacterEye = SpawnGear(characterEye);
		SpawnAllGears(otherGears);
	}

	public void SpawnAllGears(List<GameObject> gears)
	{
		for (int i = 0; i < currentOtherGearGos.Count; i++)
		{
			Object.Destroy(currentOtherGearGos[i]);
		}
		currentOtherGearGos.Clear();
		currentOtherGears.Clear();
		m_allGearSkinnedMeshRenderers.Clear();
		foreach (GameObject otherGear in otherGears)
		{
			GameObject gameObject = SpawnGear(otherGear);
			currentOtherGearGos.Add(gameObject);
			GearBase component = gameObject.GetComponent<GearBase>();
			currentOtherGears.Add(component);
			m_allGearSkinnedMeshRenderers.Add(component.skinnedMeshRenderer);
		}
		CacheSmokeGradient();
	}

	private void CacheSmokeGradient()
	{
		tempColorKeys = new GradientColorKey[Mathf.Min(skinColorGradient.colorKeys.Length + otherGears.Count, 8)];
		if (tempAlphaKeys == null)
		{
			tempAlphaKeys = new GradientAlphaKey[1];
			tempAlphaKeys[0].alpha = 1f;
		}
		if (skinColorGradient == null)
		{
			skinColorGradient = new Gradient();
		}
		GradientColorKey[] array = new GradientColorKey[skinColorGradient.colorKeys.Length];
		skinColorGradient.colorKeys.CopyTo(array, 0);
		if (array.Length != 0)
		{
			array[array.Length - 1].time = 1f;
		}
		skinColorGradient.SetKeys(array, tempAlphaKeys);
		if (skinColorGradient.colorKeys.Length < 8)
		{
			float num = 1f;
			int a = 8 - skinColorGradient.colorKeys.Length;
			for (int i = 0; i < Mathf.Min(a, otherGears.Count); i++)
			{
				GearBase gearBase = currentOtherGears[i];
				num -= gearBase.colorPercentInSmoke;
			}
			num = Mathf.Clamp01(num);
			skinColorGradient.colorKeys.CopyTo(tempColorKeys, 0);
			for (int j = 0; j < skinColorGradient.colorKeys.Length; j++)
			{
				tempColorKeys[j].time *= num;
			}
			for (int k = skinColorGradient.colorKeys.Length; k < tempColorKeys.Length; k++)
			{
				GearBase gearBase2 = currentOtherGears[k - skinColorGradient.colorKeys.Length];
				tempColorKeys[k].time = tempColorKeys[k - 1].time + gearBase2.colorPercentInSmoke;
				tempColorKeys[k].color = gearBase2.colorInSmoke;
			}
		}
		smokeGradient.SetKeys(tempColorKeys, tempAlphaKeys);
	}

	public Gradient GetSmokeGradient()
	{
		return smokeGradient;
	}

	private GameObject SpawnGear(GameObject gear2Spawn)
	{
		if (gear2Spawn == null)
		{
			return null;
		}
		GameObject gameObject = Object.Instantiate(gear2Spawn, selfSkinnedMeshRenderer.transform.parent);
		GearBase component = gameObject.GetComponent<GearBase>();
		component.targetSkin = selfSkinnedMeshRenderer;
		return gameObject;
	}
}
