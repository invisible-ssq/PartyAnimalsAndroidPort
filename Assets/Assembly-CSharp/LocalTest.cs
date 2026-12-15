using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using Character;
using Impact;
using Impact.Objects;
using Rewired;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LocalTest : SingletonMonoBehaviour<LocalTest>
{
	public GameObject spawnPoint;

	public Dropdown playerId;

	public Dropdown skinList;

	public Dropdown colorList;

	public InputField colorInput;

	public Text colorLabel;

	public Button soloSkin;

	public Button teamSkin;

	public Dropdown teamNum;

	private bool m_UseTeamSkin;

	private List<GameObject> playerList = new List<GameObject>();

	private List<GameObject> spawnedWeapons = new List<GameObject>();

	public Dropdown weaponList;

	public Toggle mouseButtonToggle;

	public Toggle mouseRotateToggle;

	public Toggle rotateRequirePressToggle;

	public Slider mouseSensitivitySlider;

	private bool isShown = true;

	private RectTransform rect;

	private float presetSensitivity;

	private Vector3 m_SpawnPosition => spawnPoint.transform.position + new Vector3(0f, SingletonMonoBehaviour<StaticGameInfo>.singleton.characterSpawnHeight, 0f);

	protected override void Awake()
	{
		base.Awake();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode = true;
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton == null)
		{
			base.gameObject.AddComponent<BaseSceneConfigGetter>();
		}
		BaseSceneConfig baseSceneConfig = AssetBundleManager.LoadAssetFromFile<BaseSceneConfig>("sceneconfig", SceneManager.GetActiveScene().name);
		if (baseSceneConfig == null)
		{
			baseSceneConfig = AssetBundleManager.LoadAssetFromFile<BaseSceneConfig>("sceneconfig", "LocalTest");
		}
		SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig = baseSceneConfig;
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(colorLabel.gameObject);
		eventTriggerListener.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onClick, new Action<PointerEventData>(OnColorLabelClicked));
		eventTriggerListener.onDeselect = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener.onDeselect, new Action<BaseEventData>(OnColorLabelUnselected));
		colorInput.onEndEdit.AddListener(OnColorInputEndEdit);
		AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkins();
		AutoCreateSingleton<SkinLoadManager>.singleton.LoadAllSkinParameters();
		skinList.ClearOptions();
		skinList.AddOptions(new List<string>(AutoCreateSingleton<SkinLoadManager>.singleton.GetAllSkinNames()));
		skinList.onValueChanged.AddListener(OnSkinTypeChanged);
		OnSkinTypeChanged(0);
		soloSkin.onClick.AddListener(OnSoloSkinCliked);
		teamSkin.onClick.AddListener(OnTeamSkinCliked);
		teamNum.onValueChanged.AddListener(OnTeamNumChanged);
		soloSkin.interactable = false;
		colorList.onValueChanged.AddListener(OnSkinValueChanged);
		rect = GetComponent<RectTransform>();
		mouseButtonToggle.isOn = PlayerPrefs.GetInt("Editor Mouse Button", 0) > 0;
		mouseButtonToggle.onValueChanged.AddListener(OnMouseButtonToggleChanged);
		mouseRotateToggle.isOn = PlayerPrefs.GetInt("Editor Mouse Rotate", 0) > 0;
		mouseRotateToggle.onValueChanged.AddListener(OnMouseRotateToggleChanged);
		rotateRequirePressToggle.isOn = PlayerPrefs.GetInt("Editor Rotate Require Press", 0) > 0;
		UnityEngine.Object.FindObjectOfType<CamHolderRotator>().requirePressMouse = rotateRequirePressToggle.isOn;
		rotateRequirePressToggle.onValueChanged.AddListener(OnRotateRequirePressChanged);
		InputBehavior systemPlayerInputBehavior = ReInput.mapping.GetSystemPlayerInputBehavior(0);
		presetSensitivity = systemPlayerInputBehavior.mouseXYAxisSensitivity;
		mouseSensitivitySlider.value = PlayerPrefs.GetFloat("Editor Mouse Sensibility", 1f);
		mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivitySliderChanged);
		ChangeMouseSensitivity();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.EnableGameSoundsGroup();
		}
		StartCoroutine(AddImpactObjectToDicDelay());
	}

	private IEnumerator AddImpactObjectToDicDelay()
	{
		while (ImpactManagerInstance.GetInstance() == null)
		{
			yield return null;
		}
		ImpactObjectBase[] impactObjectBases = UnityEngine.Object.FindObjectsOfType<ImpactObjectBase>();
		foreach (ImpactObjectBase impactObjectBase in impactObjectBases)
		{
			impactObjectBase.AddImpactObjectToDic();
		}
	}

	private void OnColorLabelClicked(BaseEventData eventData)
	{
		colorInput.gameObject.SetActive(value: true);
		colorInput.text = colorList.value.ToString();
		colorInput.Select();
	}

	private void OnColorLabelUnselected(BaseEventData eventData)
	{
		colorInput.gameObject.SetActive(value: false);
	}

	private void OnColorInputEndEdit(string text)
	{
		colorInput.gameObject.SetActive(value: false);
		try
		{
			int value = Mathf.Clamp(int.Parse(colorInput.text), 0, colorList.options.Count);
			colorList.value = value;
		}
		catch (FormatException)
		{
			colorInput.text = colorList.value.ToString();
		}
		OnSkinValueChanged(colorList.value);
	}

	private void OnChangeToTeamSkin()
	{
		colorList.ClearOptions();
		List<string> list = new List<string>();
		int num = ((teamNum.value == 0) ? AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[0].team1Num : AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[0].team2Num);
		for (int i = 0; i < num; i++)
		{
			list.Add(i.ToString());
		}
		colorList.AddOptions(list);
		colorList.value = 0;
		OnSkinValueChanged(colorList.value);
	}

	private void OnSkinTypeChanged(int index)
	{
		colorList.ClearOptions();
		List<string> list = new List<string>();
		int num = ((!m_UseTeamSkin) ? AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[index].soloNum : ((teamNum.value == 0) ? AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[index].team1Num : AutoCreateSingleton<SkinLoadManager>.singleton.allSkinData[index].team2Num));
		for (int i = 0; i < num; i++)
		{
			list.Add(i.ToString());
		}
		colorList.AddOptions(list);
		colorList.value = 0;
		OnSkinValueChanged(colorList.value);
	}

	private void OnSkinValueChanged(int colorIndex)
	{
		if ((bool)FindPlayer(playerId.value))
		{
			GameObject gameObject = FindPlayer(playerId.value);
			MainController component = gameObject.GetComponent<MainController>();
			component.GetCurrentSkinColorData().colorIndex = -1;
			if (m_UseTeamSkin)
			{
				component.ChangeTeamSkin(skinList.options[skinList.value].text, teamNum.value + 1, colorIndex);
			}
			else
			{
				component.ChangeSoloSkin(skinList.options[skinList.value].text, colorIndex);
			}
		}
	}

	private void OnSoloSkinCliked()
	{
		soloSkin.interactable = false;
		teamSkin.interactable = true;
		m_UseTeamSkin = false;
		OnSkinTypeChanged(skinList.value);
	}

	private void OnTeamSkinCliked()
	{
		soloSkin.interactable = true;
		teamSkin.interactable = false;
		m_UseTeamSkin = true;
		OnChangeToTeamSkin();
	}

	private void OnTeamNumChanged(int teamNum)
	{
		OnSkinValueChanged(colorList.value);
	}

	private MainController SpawnCharacter(int localId, string gameObjectName)
	{
		GamerInfo gamerInfo;
		GameObject gameObject2;
		MainController component;
		if (!FindPlayer(localId))
		{
			GameObject gameObject = new GameObject("GamerInfo");
			gamerInfo = gameObject.AddComponent<GamerInfo>();
			gamerInfo.gamerName = $"TestCharacter{localId}";
			gamerInfo.localId = localId;
			gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("character", gameObjectName, gamerInfo.gamerName);
			playerList.Add(gameObject2);
			component = gameObject2.GetComponent<MainController>();
			component.ResetPosition(gameObject2.transform.position + Vector3.left * localId);
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlledCharacter(component);
		}
		else
		{
			gameObject2 = FindPlayer(localId);
			component = gameObject2.GetComponent<MainController>();
			gamerInfo = component.gamerInfo;
		}
		gamerInfo.isFirstPlayer = true;
		if (m_UseTeamSkin)
		{
			component.ChangeTeamSkin(skinList.options[skinList.value].text, teamNum.value + 1, colorList.value);
			gamerInfo.teamIndex = teamNum.value + 1;
		}
		else
		{
			component.ChangeSoloSkin(skinList.options[skinList.value].text, colorList.value);
			gamerInfo.teamIndex = localId + 1;
		}
		component.gamerInfo = gamerInfo;
		component.readyToPlay = true;
		component.localId = gamerInfo.localId;
		component.index = gamerInfo.localId + 1;
		component.isSelfControlled = true;
		component.isInGame = true;
		component.isPlaying = true;
		component.PowerConsumptionSpeedMultiByGameSetting = 0f;
		gameObject2.transform.position = m_SpawnPosition;
		SingletonMonoBehaviour<GamepadManager>.singleton.AutoAssignPlayers(playerList.Count);
		return component;
	}

	public void OnSpawnCharacterClicked()
	{
		SpawnCharacter(playerId.value, "Character");
	}

	public void OnSpawnWeaponClicked()
	{
		string text = weaponList.options[weaponList.value].text;
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("weapon", text, text);
		WeaponRecycleManager weaponRecycleManager = UnityEngine.Object.FindObjectOfType<WeaponRecycleManager>();
		if (weaponRecycleManager != null)
		{
			gameObject.transform.position = weaponRecycleManager.transform.position + new Vector3(0f, weaponRecycleManager.spawnHeight, 0f);
		}
		else
		{
			gameObject.transform.position = m_SpawnPosition;
		}
		WeaponRecycleMonitor componentInChildren = gameObject.GetComponentInChildren<WeaponRecycleMonitor>();
		if (componentInChildren != null)
		{
			componentInChildren.PlayAppearEffect();
		}
		WeaponState component = gameObject.GetComponent<WeaponState>();
		if (component != null)
		{
			component.isInUse = true;
		}
		spawnedWeapons.Add(gameObject);
	}

	public void OnClearWeaponClicked()
	{
		foreach (GameObject spawnedWeapon in spawnedWeapons)
		{
			WeaponRecycleMonitor componentInChildren = spawnedWeapon.GetComponentInChildren<WeaponRecycleMonitor>();
			if (componentInChildren != null)
			{
				componentInChildren.PlayDissolveEffect();
			}
			UnityEngine.Object.Destroy(spawnedWeapon, 3f);
		}
		spawnedWeapons.Clear();
	}

	public void OnRespawnCharacterClicked()
	{
		RespawnAllCharacters();
	}

	public IEnumerator RespawnCharacter(int localId)
	{
		GameObject player = FindPlayer(localId);
		if (!(player == null))
		{
			MainController mainController = player.GetComponent<MainController>();
			if (!(mainController == null))
			{
				mainController.InstantKill();
				yield return new WaitForSeconds(0.2f);
				mainController.ComeBackToLife();
				mainController.SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: true);
				mainController.ResetPosition(m_SpawnPosition + new Vector3(mainController.localId, 0f, 0f));
			}
		}
	}

	private void RespawnAllCharacters()
	{
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			StartCoroutine(RespawnCharacter(i));
		}
	}

	public void OnHideButtonClicked()
	{
		StartCoroutine(HideOrShowPanel());
	}

	public void OnClearButtonClicked()
	{
		MainController[] array = UnityEngine.Object.FindObjectsOfType<MainController>();
		foreach (MainController mainController in array)
		{
			UnityEngine.Object.Destroy(mainController.GetComponent<SkinController>().currentSkinColorData.skinColorGo);
			UnityEngine.Object.Destroy(mainController.GetComponent<MainController>().gamerInfo.gameObject);
			UnityEngine.Object.Destroy(mainController.gameObject);
		}
		playerList.Clear();
	}

	public void OnHarvesterToggled(bool enable)
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfTypeAll(typeof(Harvester));
		for (int i = 0; i < array.Length; i++)
		{
			Harvester harvester = (Harvester)array[i];
			harvester.gameObject.SetActive(enable);
		}
	}

	public void OnCamRotationToggled(bool enable)
	{
		UnityEngine.Object.FindObjectOfType<CamHolderRotator>().forceRotationEnabled = enable;
	}

	private GameObject FindPlayer(int id)
	{
		foreach (GameObject player in playerList)
		{
			if (player.GetComponent<MainController>().localId == id)
			{
				return player;
			}
		}
		return null;
	}

	private IEnumerator HideOrShowPanel()
	{
		float distance = 0f;
		if (isShown)
		{
			while (distance < rect.sizeDelta.y)
			{
				rect.Translate(0f, Time.deltaTime * 400f, 0f);
				distance += Time.deltaTime * 400f;
				yield return null;
			}
			isShown = false;
		}
		else
		{
			while (distance < rect.sizeDelta.y)
			{
				rect.Translate(0f, (0f - Time.deltaTime) * 400f, 0f);
				distance += Time.deltaTime * 400f;
				yield return null;
			}
			isShown = true;
		}
	}

	private void OnMouseButtonToggleChanged(bool isOn)
	{
		PlayerPrefs.SetInt("Editor Mouse Button", isOn ? 1 : 0);
		if (ReInput.isReady)
		{
			Player player = ReInput.players.GetPlayer(0);
			if (player != null)
			{
				player.controllers.hasMouse = isOn;
			}
		}
	}

	private void OnMouseRotateToggleChanged(bool isOn)
	{
		PlayerPrefs.SetInt("Editor Mouse Rotate", isOn ? 1 : 0);
		if (ReInput.isReady)
		{
			ReInput.players.SystemPlayer?.controllers.maps.SetMapsEnabled(isOn, ControllerType.Mouse, 9);
		}
	}

	private void OnRotateRequirePressChanged(bool isOn)
	{
		PlayerPrefs.SetInt("Editor Rotate Require Press", isOn ? 1 : 0);
		UnityEngine.Object.FindObjectOfType<CamHolderRotator>().requirePressMouse = isOn;
	}

	private void OnMouseSensitivitySliderChanged(float newValue)
	{
		PlayerPrefs.SetFloat("Editor Mouse Sensibility", newValue);
		ChangeMouseSensitivity();
	}

	private void ChangeMouseSensitivity()
	{
		InputBehavior systemPlayerInputBehavior = ReInput.mapping.GetSystemPlayerInputBehavior(0);
		systemPlayerInputBehavior.mouseXYAxisSensitivity = presetSensitivity * mouseSensitivitySlider.value;
	}
}
