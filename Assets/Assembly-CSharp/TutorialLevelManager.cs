using System.Collections;
using System.Collections.Generic;
using Character;
using ConfigData;
using DG.Tweening;
using NeoAi;
using Network.Account;
using Rewired;
using Ui;
using UnityEngine;

public class TutorialLevelManager : SingletonMonoBehaviour<TutorialLevelManager>, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	public delegate void OnDoorClosedDelegate();

	private TutorialDoor[] m_LevelDoors;

	public Dictionary<TutorialType, int> attackTaskGoals = new Dictionary<TutorialType, int>();

	private int m_CurrentProgress;

	public bool isAdditiveSceneLoadedDone;

	private MainController m_MainController;

	private MainController m_AiMainController;

	private bool m_AiFightStarted;

	public bool isSpawnCharacterComplete;

	private Canvas m_MainCanvas;

	private FullScreenBlack m_FullScreenBlack;

	private bool m_ResettingAiFight;

	private int m_CurrentLevel = 1;

	public int currentInRoom;

	public TutorialBox box1;

	public TutorialBox box2;

	private Transform m_SpawnPoints;

	public TutorialCheckPoint checkPoint1;

	public TutorialCheckPoint checkPoint2;

	private Player m_PlayerControl;

	private Player m_SystemPlayerControl;

	private float m_Timer;

	private float m_StartTime;

	public Vector3 characterUiStartPos;

	public Vector3 characterUiEndPos;

	public Vector3 characterUiStartScale;

	public float characterUiMoveDuration;

	public float characterUiScaleDuration;

	public float characterUiFadeInDuration;

	public AnimationCurve characterUiMoveCurve;

	public AnimationCurve characterUiScaleCurve;

	public int GetCurrentGoalLeft
	{
		get
		{
			if (attackTaskGoals.ContainsKey(currentTask))
			{
				return attackTaskGoals[currentTask] - currentProgress;
			}
			return 0;
		}
	}

	public int currentProgress
	{
		get
		{
			return m_CurrentProgress;
		}
		set
		{
			m_CurrentProgress = value;
			tutorialTips?.ShowTip();
		}
	}

	public TutorialTips tutorialTips { get; set; }

	public int currentLevel
	{
		get
		{
			return m_CurrentLevel;
		}
		set
		{
			m_CurrentLevel = value;
			if (SingletonMonoBehaviour<PlayStatistics>.singleton != null)
			{
				SingletonMonoBehaviour<PlayStatistics>.singleton.TutorialLevelFinished(currentLevel - 1);
			}
		}
	}

	public TutorialType currentTask { get; set; }

	private bool isCharacterGrabbingBox => box1.IsGrabbedBySomeone() || box2.IsGrabbedBySomeone();

	private IEnumerator Start()
	{
		SingletonMonoBehaviour<GamerInfoManager>.singleton.isExistAiGamer = true;
		base.gameObject.AddComponent<AiSceneController>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentBlurCamera = GameObject.Find("UiCamera").GetComponent<Camera>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode = true;
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		SelectableScene selectableScene = new SelectableScene
		{
			sceneName = "000_Tutorial",
			isTeamMode = false,
			gameMode = "DeathMatch",
			gameModeType = "DeathMatchSolo"
		};
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene = selectableScene;
		attackTaskGoals.Add(TutorialType.Punch, 5);
		attackTaskGoals.Add(TutorialType.Headbutt, 5);
		attackTaskGoals.Add(TutorialType.HeavyPunch, 1);
		attackTaskGoals.Add(TutorialType.JumpKick, 1);
		attackTaskGoals.Add(TutorialType.WeaponAttack, 2);
		Object.FindObjectOfType<CamHolderRotator>().enabled = false;
		yield return new WaitUntil(() => isAdditiveSceneLoadedDone);
		m_SpawnPoints = GameObject.Find("SpawnPoints").transform.GetChild(0);
		SpawnPlayer();
		SpawnAi();
		m_PlayerControl = ReInput.players.GetPlayer(0);
		m_SystemPlayerControl = ReInput.players.SystemPlayer;
		SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.Ongoing;
		SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState = GameStateManager.RoundState.Fighting;
		m_LevelDoors = new TutorialDoor[9];
		for (int i = 0; i < m_LevelDoors.Length; i++)
		{
			string roomName = $"Room_0{i + 1}";
			m_LevelDoors[i] = GameObject.Find(roomName).GetComponent<TutorialDoor>();
			m_LevelDoors[i].roomIndex = i + 1;
		}
		m_MainCanvas = GameObject.Find("MainCanvas").GetComponent<Canvas>();
		StartCoroutine(StartTutorialDelay());
	}

	private IEnumerator StartTutorialDelay()
	{
		yield return new WaitForSeconds(2f);
		yield return new WaitWhile(() => m_MainController == null);
		SetTask(TutorialType.RotateCamera);
	}

	private void Update()
	{
		if (m_PlayerControl == null)
		{
			return;
		}
		switch (currentTask)
		{
		case TutorialType.RotateCamera:
			if (m_SystemPlayerControl.GetAxis("CamRightHorizontal") != 0f || (m_SystemPlayerControl.GetAxis(78) != 0f && m_SystemPlayerControl.GetButton(79)))
			{
				ChangeToTaskCountDown(TutorialType.Walk, 1f);
			}
			break;
		case TutorialType.Grab:
			if (isCharacterGrabbingBox)
			{
				ChangeToTaskCountDown(TutorialType.Carry, 0.5f);
			}
			else if (checkPoint1.isPressed)
			{
				ChangeToTaskCountDown(TutorialType.SensorPressed, 0.5f);
			}
			else
			{
				m_Timer = 0f;
			}
			break;
		case TutorialType.Carry:
			if (!isCharacterGrabbingBox)
			{
				ChangeToTaskCountDown(TutorialType.Grab, 0.5f);
			}
			else if (checkPoint1.isPressed)
			{
				ChangeToTaskCountDown(TutorialType.SensorPressed, 0.5f);
			}
			else
			{
				m_Timer = 0f;
			}
			break;
		case TutorialType.Grab2:
			if (isCharacterGrabbingBox)
			{
				ChangeToTaskCountDown(TutorialType.GrabThrow, 0.5f);
			}
			else if (checkPoint2.isPressed)
			{
				ChangeToTaskCountDown(TutorialType.SensorPressed, 0.5f);
			}
			else
			{
				m_Timer = 0f;
			}
			break;
		case TutorialType.GrabThrow:
			if (!isCharacterGrabbingBox)
			{
				ChangeToTaskCountDown(TutorialType.Grab2, 0.5f);
			}
			else if (checkPoint2.isPressed)
			{
				ChangeToTaskCountDown(TutorialType.SensorPressed, 0.5f);
			}
			else
			{
				m_Timer = 0f;
			}
			break;
		case TutorialType.SensorPressed:
			if (currentLevel == 4 && !checkPoint1.isPressed)
			{
				TutorialType newTask = (isCharacterGrabbingBox ? TutorialType.Carry : TutorialType.Grab);
				ChangeToTaskCountDown(newTask, 0.5f);
			}
			else if (currentLevel == 5 && !checkPoint2.isPressed)
			{
				TutorialType newTask2 = (isCharacterGrabbingBox ? TutorialType.GrabThrow : TutorialType.Grab2);
				ChangeToTaskCountDown(newTask2, 0.5f);
			}
			else
			{
				m_Timer = 0f;
			}
			break;
		case TutorialType.PickUpWeapon:
			if (m_MainController.isWeaponEquipped)
			{
				SetTask(TutorialType.ReleaseHold);
			}
			break;
		case TutorialType.ReleaseHold:
			if (!m_PlayerControl.GetButton("Grab"))
			{
				SetTask(TutorialType.WeaponAttack);
			}
			break;
		case TutorialType.WeaponAttack:
			if (!m_MainController.isWeaponEquipped)
			{
				SetTask(TutorialType.PickUpWeapon);
			}
			break;
		case TutorialType.DropWeapon:
			if (!m_MainController.isWeaponEquipped)
			{
				m_LevelDoors[5].isPassable = true;
			}
			break;
		case TutorialType.AiFight:
			if (!m_AiFightStarted)
			{
				StartAiFight();
			}
			if (m_MainController.GetIsCharacterDead() && !m_ResettingAiFight)
			{
				ReviveCharacter();
			}
			if (m_AiMainController.GetIsCharacterDead())
			{
				m_LevelDoors[8].isPassable = true;
				SetTask(TutorialType.BeatAi);
			}
			if (!m_AiMainController.isConscious)
			{
				SetTask(TutorialType.AiPassOut);
			}
			break;
		case TutorialType.AiPassOut:
			if (m_AiMainController.isConscious)
			{
				HideTutorialTip();
				SingletonMonoBehaviour<TutorialSoundInterface>.singleton.HideSubtitle();
			}
			if (m_AiMainController.GetIsCharacterDead())
			{
				m_LevelDoors[8].isPassable = true;
				SetTask(TutorialType.BeatAi);
			}
			if (m_MainController.GetIsCharacterDead() && !m_ResettingAiFight)
			{
				ReviveCharacter();
			}
			break;
		}
	}

	private IEnumerator FinishTutorial()
	{
		yield return new WaitForSeconds(2f);
		float finishTimer = Time.unscaledTime - m_StartTime;
		string timeStr = GetTimeString(finishTimer);
		bool isTimeConfirmed = false;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "TutorialFinishTimeMsgBox"
		};
		GameObject messageBoxGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		OneButtonMessageBox oneButtonMessageBox = messageBoxGo.GetComponent<OneButtonMessageBox>();
		oneButtonMessageBox.SetText(timeStr);
		oneButtonMessageBox.SetOkButtonClickedAction(delegate
		{
			isTimeConfirmed = true;
		});
		yield return new WaitUntil(() => isTimeConfirmed);
		if (AccountManager.singleton.isAuthenticated && !AccountManager.singleton.accountInfo.isDisplayNameChanged)
		{
			SetTask(TutorialType.PickPlayerName);
			m_MainController.DisableInput();
			Object.FindObjectOfType<CamHolderRotator>().enabled = false;
			MenuUiRoot.ShowSetNameUi();
			yield return new WaitUntil(() => AccountManager.singleton.accountInfo.isDisplayNameChanged);
		}
		SetTask(TutorialType.Finish);
	}

	private string GetTimeString(float time)
	{
		string text = string.Empty;
		float num = time % 1f;
		num = (int)(num * 1000f);
		if (num < 100f)
		{
			text += "0";
		}
		if (num < 10f)
		{
			text += "0";
		}
		text += num;
		int num2 = (int)time % 60;
		text = num2 + "." + text;
		if (num2 < 10)
		{
			text = "0" + text;
		}
		int num3 = (int)time / 60 % 60;
		text = num3 + ":" + text;
		if (num3 < 10)
		{
			text = "0" + text;
		}
		int num4 = (int)time / 3600;
		text = num4 + ":" + text;
		if (num4 < 10)
		{
			text = "0" + text;
		}
		return text;
	}

	public void SetTask(TutorialType newTask)
	{
		Debug.Log($"[TutorialLevelManager] SetTask newTask:{newTask}");
		currentTask = newTask;
		m_Timer = 0f;
		switch (newTask)
		{
		case TutorialType.RotateCamera:
			m_StartTime = Time.unscaledTime;
			m_MainController.EnableInput();
			Object.FindObjectOfType<CamHolderRotator>().enabled = true;
			break;
		case TutorialType.StatusBar:
			CreateCharacterInGameStatusUiRoot();
			break;
		case TutorialType.PassOut:
			m_MainController.InstantKnockOut();
			break;
		case TutorialType.BreakGlass:
			if (Object.FindObjectOfType<TutorialGlass>() == null)
			{
				SetTask(TutorialType.PickUpWeapon);
				return;
			}
			break;
		}
		if (tutorialTips != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(tutorialTips.gameObject);
		}
		bool showTipImmediate = currentTask == TutorialType.AiPassOut || currentTask == TutorialType.PassOut;
		if (!SingletonMonoBehaviour<TutorialSoundInterface>.singleton.PlayNarration(currentTask, showTipImmediate, delegate
		{
			switch (currentTask)
			{
			case TutorialType.StatusBar:
				SetTask(TutorialType.StatusBar2);
				break;
			case TutorialType.StatusBar2:
				SetTask(TutorialType.Run);
				break;
			case TutorialType.PassOut:
				SetTask(TutorialType.HeavyPunch);
				break;
			case TutorialType.Finish:
				StartCoroutine(BackToHallSceneDelay());
				break;
			}
		}))
		{
			ShowTutorialTip(currentTask);
		}
	}

	private IEnumerator BackToHallSceneDelay()
	{
		yield return new WaitForSeconds(2f);
		SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "HallScene";
		if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(string.Empty))
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
				SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
			});
		}
	}

	public void SetLevel(int level)
	{
		currentLevel = level;
		if (currentLevel == 10)
		{
			StartCoroutine(FinishTutorial());
		}
	}

	public void ShowTutorialTip(TutorialType task)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "TutorialTips";
		createUiItemTask.parentTransform = m_MainCanvas.transform;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		tutorialTips = gameObject.GetComponent<TutorialTips>();
		tutorialTips.ShowTip(task);
	}

	public void HideTutorialTip()
	{
		if (tutorialTips != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(tutorialTips.gameObject);
			tutorialTips = null;
		}
	}

	private void ChangeToTaskCountDown(TutorialType newTask, float t)
	{
		m_Timer += Time.deltaTime;
		if (m_Timer > t)
		{
			SetTask(newTask);
		}
	}

	private void CreateCharacterInGameStatusUiRoot()
	{
		MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "CharacterInGameStatusUiRoot";
		createUiItemTask.parentTransform = m_MainCanvas.transform.Find("CharacterUiRoot");
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		CharacterInGameStatusUiRoot component = gameObject.GetComponent<CharacterInGameStatusUiRoot>();
		component.selfCharacter = mainController;
		component.camTargetManager = Object.FindObjectOfType<CamTargetManager>();
		string skinName = mainController.GetSkinName();
		if (AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic.ContainsKey(skinName))
		{
			component.skinParameterData = AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic[skinName];
		}
		RectTransform component2 = gameObject.GetComponent<RectTransform>();
		component2.anchorMin = new Vector2(0f, 1f);
		component2.anchorMax = new Vector2(0f, 1f);
		component2.anchoredPosition = characterUiStartPos;
		component2.localScale = characterUiStartScale;
		component2.DOAnchorPos(characterUiEndPos, characterUiMoveDuration).SetEase(characterUiMoveCurve);
		component2.DOScale(Vector3.one, characterUiScaleDuration).SetEase(characterUiScaleCurve);
		gameObject.transform.parent.GetComponent<CanvasGroup>().DOFade(1f, characterUiFadeInDuration);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<PlayStatistics>.singleton != null)
		{
			SingletonMonoBehaviour<PlayStatistics>.singleton.OnTutorialFinish();
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode = false;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene = null;
			SingletonMonoBehaviour<GamerInfoManager>.singleton.isExistAiGamer = false;
		}
	}

	public void SpawnAi()
	{
		GameObject character = null;
		GameObject gameObject = new GameObject("GamerInfo");
		GamerInfo gamerInfo = gameObject.AddComponent<GamerInfo>();
		gamerInfo.gamerName = "AiCharacter";
		gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedAi;
		gamerInfo.teamIndex = 1;
		StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("character", "Character", "AiCharacter", null, delegate(GameObject go)
		{
			character = go;
			m_AiMainController = character.GetComponent<MainController>();
			m_AiMainController.ChangeSoloSkin("Crocodile", 0);
			Vector3 position = m_SpawnPoints.GetChild(10).position;
			m_AiMainController.gamerInfo = gamerInfo;
			m_AiMainController.readyToPlay = true;
			m_AiMainController.localId = gamerInfo.localId;
			m_AiMainController.isInGame = true;
			m_AiMainController.isPlaying = true;
			m_AiMainController.PowerConsumptionSpeedMultiByGameSetting = 0.2f;
			m_AiMainController.physicCharacterController.SetCharacterPosition(position);
			m_AiMainController.physicCharacterController.ResetCharacterPose(new Vector3(-1f, 0f, 0f), Vector3.up);
			isSpawnCharacterComplete = true;
		}));
	}

	private void StartAiFight()
	{
		m_AiFightStarted = true;
		m_MainController.SetNegateStun(NegateStunState.NegateStunInTutorial, isNegateStun: false);
	}

	private void SpawnPlayer()
	{
		GameObject gameObject = new GameObject("GamerInfo");
		GamerInfo gamerInfo = gameObject.AddComponent<GamerInfo>();
		gamerInfo.gamerName = "TestCharacter";
		gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedCtrl;
		Vector3 spawnPos = m_SpawnPoints.GetChild(0).position;
		StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("character", "Character", "TestCharacter", null, delegate(GameObject character)
		{
			m_MainController = character.GetComponent<MainController>();
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlledCharacter(m_MainController);
			gamerInfo.isFirstPlayer = true;
			m_MainController.ChangeSoloSkin("Nemo", 0);
			m_MainController.teamIndex = gamerInfo.localId;
			m_MainController.gamerInfo = gamerInfo;
			m_MainController.readyToPlay = true;
			m_MainController.localId = gamerInfo.localId;
			m_MainController.isSelfControlled = true;
			m_MainController.isInGame = true;
			m_MainController.isPlaying = true;
			m_MainController.SetInvincible(InvincibleState.InvincibleInTutorial, isInvincible: true);
			m_MainController.SetNegateStun(NegateStunState.NegateStunInTutorial, isNegateStun: true);
			m_MainController.physicCharacterController.SetCharacterPosition(spawnPos);
			m_MainController.physicCharacterController.ResetCharacterPose(new Vector3(-1f, 0f, 0f), Vector3.up);
			m_MainController.DisableInput();
		}));
	}

	public void ReviveCharacter()
	{
		m_ResettingAiFight = true;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "FullScreenBlack"
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_FullScreenBlack = gameObject.GetComponent<FullScreenBlack>();
		m_FullScreenBlack.image.color = new Color(0f, 0f, 0f, 0f);
		HostedAiPlayerAgent hostedAiPlayerAgent = m_AiMainController.aiFacade.Agent as HostedAiPlayerAgent;
		if (hostedAiPlayerAgent != null)
		{
			hostedAiPlayerAgent.Freeze = true;
		}
		Sequence s = DOTween.Sequence();
		s.AppendInterval(1f);
		Tween tween = m_FullScreenBlack.image.DOFade(1f, 2f);
		tween.onComplete = delegate
		{
			m_AiMainController.ForceUngrabAll();
			Vector3 position = m_SpawnPoints.GetChild(8).position;
			m_MainController.ResetPosition(position);
			m_MainController.ComeBackToLife();
			position = m_SpawnPoints.GetChild(10).position;
			m_AiMainController.ResetPosition(position);
			m_AiMainController.ComeBackToLife();
		};
		s.Append(tween);
		s.AppendInterval(1f);
		Tween tween2 = m_FullScreenBlack.image.DOFade(0f, 2f);
		tween2.onComplete = delegate
		{
			if (hostedAiPlayerAgent != null)
			{
				hostedAiPlayerAgent.Freeze = false;
			}
			SetTask(TutorialType.AiFight);
			m_LevelDoors[8].isPassable = false;
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FullScreenBlack.gameObject);
			m_ResettingAiFight = false;
		};
		s.Append(tween2);
	}

	public void ResetCharacterPosition()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "FullScreenBlack"
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_FullScreenBlack = gameObject.GetComponent<FullScreenBlack>();
		m_FullScreenBlack.image.color = new Color(0f, 0f, 0f, 0f);
		HostedAiPlayerAgent hostedAiPlayerAgent = m_AiMainController.aiFacade.Agent as HostedAiPlayerAgent;
		if (hostedAiPlayerAgent != null)
		{
			hostedAiPlayerAgent.Freeze = true;
		}
		m_MainController.DisableInput();
		Sequence s = DOTween.Sequence();
		Tween tween = m_FullScreenBlack.image.DOFade(1f, 1f);
		tween.onComplete = delegate
		{
			m_AiMainController.ForceUngrabAll();
			m_MainController.ForceUngrabAll();
			Vector3 position = m_SpawnPoints.GetChild(currentLevel - 1).position;
			m_MainController.ResetPosition(position);
			m_MainController.ComeBackToLife();
		};
		s.Append(tween);
		s.AppendInterval(1f);
		Tween tween2 = m_FullScreenBlack.image.DOFade(0f, 1f);
		tween2.onComplete = delegate
		{
			if (hostedAiPlayerAgent != null)
			{
				hostedAiPlayerAgent.Freeze = currentLevel != 9;
			}
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FullScreenBlack.gameObject);
			m_MainController.EnableInput();
		};
		s.Append(tween2);
	}

	public void OnAdditiveSceneLoadDone()
	{
		isAdditiveSceneLoadedDone = true;
	}

	public MainController GetTutorialCharacter()
	{
		return m_MainController;
	}
}
