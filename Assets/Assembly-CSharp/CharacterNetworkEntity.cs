#define ENABLE_PROFILER
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Bolt;
using Character;
using I2.Loc;
using Network;
using Recreate.Scripts.Network.DeJitter;
using Replay;
using Ui;
using UnityEngine;
using UnityEngine.Profiling;

public class CharacterNetworkEntity : BaseNetworkEntity<ICharacterState>, MainController.IOnSpawnEffectCallback, PhysicCharacterController.ITooTiredToAttackCallback, MainController.IIndexChangedCallbacks, MainController.IHealthForDisplayChangedCallbacks, MainController.IDizzyForDisplayChangedCallbacks, MainController.IPowerForDisplayChangedCallbacks, MainController.IReadyToPlayChangedCallbacks, MainController.IKillNumberChangedCallbacks, MainController.IIsInMainLobbyChangedCallbacks, MainController.IDeathNumberChangedCallback, MainController.IIsInGameChangedCallback, MainController.IIsPlayingChangedCallback, MainController.IScoreChangedCallback, MainController.ISkinSourceChangedCallback, MainController.IIsOwnWeaponChangedCallback, MainController.IMaxPowerMultiByDrinkChangedCallback, MainController.IBuffMaskChangedCallback, MainController.IEyeStateChangedCallback, CharacterStates.IIsConsciousChangedCallback, SkinController.ISkinChangedCallbacks
{
	private class CharacterColorCallbacksOnServer : MainController.ISkinChangedCallbacks
	{
		private CharacterNetworkEntity m_Entity;

		public CharacterColorCallbacksOnServer(CharacterNetworkEntity entity)
		{
			m_Entity = entity;
		}

		void MainController.ISkinChangedCallbacks.OnSkinChanged(MainController mainController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
		{
			if (m_Entity.state.skinName != newSkinColorData.skinColorName)
			{
				m_Entity.state.skinName = newSkinColorData.skinColorName;
				Debug.LogFormat("[CharacterColorCallbacksOnServer] new state.skinName:{0}, mainController:{1}", m_Entity.state.skinName, mainController);
			}
		}
	}

	private GameObject GreenHead;

	private GameObject GreenChest;

	private GameObject GreenWaist;

	private GameObject GreenHip;

	private GameObject GreenLegL1;

	private GameObject GreenLegL2;

	private GameObject GreenLegR1;

	private GameObject GreenLegR2;

	private GameObject GreenUpperArmL;

	private GameObject GreenUpperArmR;

	private GameObject GreenForeArmL;

	private GameObject GreenForeArmR;

	private GameObject GreenFistL;

	private GameObject GreenFistR;

	private List<GameObject> AllParts;

	private RigidbodyFollowSkeleton m_HipRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_ChestRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_WaistRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_HeadRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_LegL1RigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_LegL2RigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_LegR1RigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_LegR2RigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_UpperArmLRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_UpperArmRRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_ForeArmLRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_ForeArmRRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_FistLRigidbodyFollowSkeleton;

	private RigidbodyFollowSkeleton m_FistRRigidbodyFollowSkeleton;

	private bool m_IsAwaked;

	private bool m_IsStarted;

	private bool m_IsSyncing;

	private GameObject observerPoint;

	private bool PlayerIsDead;

	private Color color;

	private PhysicCharacterController m_Controller;

	private CharacterStates m_CharacterStates;

	private int m_SkipInput = 0;

	private int m_InputErrorCount = 0;

	private const int MaxSkipCount = 128;

	private MainController m_MainController;

	private PhysicCharacterController m_PhysicCharacterController;

	private SkinController m_SkinController;

	private float lastInputTime;

	private CharacterColorCallbacksOnServer m_SkinCallbackOnServer;

	private bool m_IsRootPositionSyncDisabled;

	private Vector3 m_OldPosition;

	private Quaternion m_OldRotation;

	private EntityPriorityCalculator m_EntityPriorityCalculator;

	private float m_MaxBoundsSize;

	private Bounds m_EntityBounds;

	private int m_FixedFrameCount = -1;

	private int m_LastRecalculateFrameCount;

	private bool m_SyncDisabledOnClient;

	private bool m_DisableSyncForSlowMotion = false;

	private DeJitterBuffer<bool> m_IsConsciousBuf;

	private DeJitterBuffer<int> m_DizzyBuf;

	private DeJitterBuffer<int> m_EyeStateBuf;

	private DeJitterBuffer<int> m_HealthBuf;

	private DeJitterBuffer<byte> m_BufMaskBuf;

	private bool m_DebugDizzy;

	public MainController mainController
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

	private PhysicCharacterController physicCharacterController
	{
		get
		{
			if (m_PhysicCharacterController == null)
			{
				m_PhysicCharacterController = GetComponent<PhysicCharacterController>();
			}
			return m_PhysicCharacterController;
		}
	}

	public bool disableSyncForSloMotion
	{
		get
		{
			return m_DisableSyncForSlowMotion;
		}
		set
		{
			if (m_DisableSyncForSlowMotion != value)
			{
				m_DisableSyncForSlowMotion = value;
				Debug.Log($"[CharacterNetworkEntity] disableSyncForSloMotion:{m_DisableSyncForSlowMotion}");
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_IsAwaked = true;
		if (!BoltNetwork.isRunning)
		{
			mainController.localManipulateCharacterEnabled = true;
			UnityEngine.Object.Destroy(this);
			return;
		}
		InitRigiBodiesList();
		m_Controller = GetComponent<PhysicCharacterController>();
		m_CharacterStates = GetComponent<CharacterStates>();
		if (BoltNetwork.isClient)
		{
			mainController.autoGenerateSkin = false;
			m_DizzyBuf = new DeJitterBuffer<int>(10, base.name);
			m_EyeStateBuf = new DeJitterBuffer<int>(1, base.name);
			m_IsConsciousBuf = new DeJitterBuffer<bool>(initValue: true, base.name);
			m_HealthBuf = new DeJitterBuffer<int>(100, base.name);
			m_BufMaskBuf = new DeJitterBuffer<byte>(0, base.name);
			m_HeadRigidbodyFollowSkeleton = mainController.rigidbodyHeadTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_ChestRigidbodyFollowSkeleton = mainController.rigidbodyChestTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_WaistRigidbodyFollowSkeleton = mainController.rigidbodyWaistTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_HipRigidbodyFollowSkeleton = mainController.rigidbodyHipTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_LegL1RigidbodyFollowSkeleton = mainController.rigidbodyLegL1Transform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_LegL2RigidbodyFollowSkeleton = mainController.rigidbodyLegL2Transform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_LegR1RigidbodyFollowSkeleton = mainController.rigidbodyLegR1Transform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_LegR2RigidbodyFollowSkeleton = mainController.rigidbodyLegR2Transform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_UpperArmLRigidbodyFollowSkeleton = mainController.rigidbodyUpperArmLTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_UpperArmRRigidbodyFollowSkeleton = mainController.rigidbodyUpperArmRTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_ForeArmLRigidbodyFollowSkeleton = mainController.rigidbodyForeArmLTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_ForeArmRRigidbodyFollowSkeleton = mainController.rigidbodyForeArmRTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_FistLRigidbodyFollowSkeleton = mainController.rigidbodyFistLTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_FistRRigidbodyFollowSkeleton = mainController.rigidbodyFistRTransform.gameObject.AddComponent<RigidbodyFollowSkeleton>();
			m_HeadRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonHead01);
			m_ChestRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonChest01);
			m_WaistRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonWaist02);
			m_HipRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonHip);
			m_LegL1RigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonLThigh);
			m_LegL2RigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonLCalf01);
			m_LegR1RigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonRThigh);
			m_LegR2RigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonRCalf01);
			m_UpperArmLRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonUpperArmL01);
			m_UpperArmRRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonUpperArmR01);
			m_ForeArmLRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonForeArmL01);
			m_ForeArmRRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonForeArmR01);
			m_FistLRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonForeArmL01);
			m_FistRRigidbodyFollowSkeleton.CalLocalPosAndRotation(mainController.skeletonForeArmR01);
			m_SkinController = GetComponent<SkinController>();
			if (m_SkinController != null)
			{
				SkinColorData currentSkinColorData = m_SkinController.currentSkinColorData;
				if (currentSkinColorData.skinColorGo != null)
				{
					SetRigidbodyFollowSkeletonTarget(currentSkinColorData.skinColorGo);
				}
				m_SkinController.AddSkinChangedCallback(this);
			}
		}
		m_EntityPriorityCalculator = new EntityPriorityCalculator();
		mainController.isLatencyOn = false;
		AutoCreateSingleton<CharacterNetworkEntityManager>.singleton.AddCharacterNetworkEntity(this);
	}

	private void Start()
	{
		m_IsStarted = true;
	}

	public void FixedUpdateClientLogic()
	{
		if (!m_IsAwaked || !m_IsStarted || !m_IsAttached || !BoltNetwork.isClient)
		{
			return;
		}
		if (m_SyncDisabledOnClient || disableSyncForSloMotion)
		{
			m_DizzyBuf.CalcValueInFixedUpdate(base.state.Dizzy);
			m_EyeStateBuf.CalcValueInFixedUpdate(base.state.eyeState);
			m_IsConsciousBuf.CalcValueInFixedUpdate(base.state.isConscious);
			m_HealthBuf.CalcValueInFixedUpdate(base.state.healthForDisplay);
			m_BufMaskBuf.CalcValueInFixedUpdate(Convert.ToByte(base.state.buffMask));
			return;
		}
		mainController.dizzyForDisplay = m_DizzyBuf.CalcValueInFixedUpdate(base.state.Dizzy);
		mainController.eyeState = (MainController.EyeState)m_EyeStateBuf.CalcValueInFixedUpdate(base.state.eyeState);
		mainController.isConscious = m_IsConsciousBuf.CalcValueInFixedUpdate(base.state.isConscious);
		mainController.healthForDisplay = m_HealthBuf.CalcValueInFixedUpdate(base.state.healthForDisplay);
		mainController.powerForDisplay = base.state.Power;
		mainController.isInGame = base.state.isInGame;
		mainController.isPlaying = base.state.isPlaying;
		mainController.buffMask = m_BufMaskBuf.CalcValueInFixedUpdate(Convert.ToByte(base.state.buffMask));
		mainController.score = base.state.score;
		mainController.maxPowerMultiByDrink = base.state.maxPowerMultiByDrink;
		mainController.skinSource = (AccountInfoInGame.SkinSourceType)base.state.skinSource;
		mainController.isOwnWeapon = base.state.isOwnWeapon;
		if (mainController.healthForDisplay <= 0)
		{
			PlayerIsDead = true;
		}
		else if (PlayerIsDead)
		{
			PlayerIsDead = false;
		}
	}

	public void UpdateServerLogic(float intervalTime)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting && mainController != null && mainController.isInputEnable && mainController.clientId != "AiClientId" && !mainController.GetIsCharacterDead() && mainController.gamerInfo != null)
		{
			mainController.gamerInfo.afkTime += intervalTime;
		}
	}

	public void FixedUpdateServerLogic()
	{
		m_FixedFrameCount++;
	}

	private void OnGUI()
	{
		if (m_DebugDizzy && base.entity.hasControl)
		{
			GUIStyle gUIStyle = new GUIStyle
			{
				fontSize = 30,
				normal = 
				{
					textColor = Color.red
				}
			};
			GUIStyle gUIStyle2 = new GUIStyle
			{
				fontSize = 30,
				normal = 
				{
					textColor = Color.blue
				}
			};
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 400, 300f, 20f), $"Dizzy = {mainController.dizzyForDisplay}", (mainController.dizzyForDisplay < 0) ? gUIStyle : gUIStyle2);
			GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 360, 300f, 20f), $"isConscious = {mainController.isConscious}", mainController.isConscious ? gUIStyle2 : gUIStyle);
		}
	}

	private void OnDestroy()
	{
		if (mainController != null)
		{
			mainController.isLatencyOn = true;
			mainController.RemoveSkinChangedCallback(m_SkinCallbackOnServer);
		}
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveTooTiredToDoSthCallback(this);
		}
		if (m_SkinController != null)
		{
			m_SkinController.RemoveSkinChangedCallback(this);
		}
		AutoCreateSingleton<CharacterNetworkEntityManager>.singleton.RemoveCharacterNetworkEntity(this);
	}

	public override void Attached()
	{
		base.Attached();
		BindTransforms();
		if (BoltNetwork.isClient)
		{
			foreach (GameObject allPart in AllParts)
			{
				Rigidbody component = allPart.GetComponent<Rigidbody>();
				component.collisionDetectionMode = CollisionDetectionMode.Discrete;
				component.isKinematic = true;
			}
			base.state.AddCallback("index", OnIndexChangedC);
			base.state.AddCallback("readyToPlay", OnReadyToPlayChangedC);
			base.state.AddCallback("skinName", OnSkinChangedC);
			base.state.AddCallback("killNumber", OnPlayerKillNumberChanged);
			base.state.AddCallback("isInMainLobby", OnIsInMainLobbyChangedC);
			base.state.AddCallback("deathNumber", OnDeathNumberChangedC);
			lastInputTime = Time.realtimeSinceStartup;
			PhysicsDummyModeManager.IsPaused = true;
			mainController.DisableInput();
			UnityEngine.Object.Destroy(mainController.physicCharacterController.GreenFistL.GetComponent<Boost>());
			UnityEngine.Object.Destroy(mainController.physicCharacterController.GreenFistR.GetComponent<Boost>());
			UnityEngine.Object.Destroy(mainController.physicCharacterController.GreenLegL2.GetComponent<Boost>());
			UnityEngine.Object.Destroy(mainController.physicCharacterController.GreenLegR2.GetComponent<Boost>());
			UnityEngine.Object.Destroy(mainController.physicCharacterController.GreenHead.GetComponent<Boost>());
			base.state.OnpowerNotEnough = OnPowerNotEnoughC;
		}
		if (BoltNetwork.isServer)
		{
			m_SkinCallbackOnServer = new CharacterColorCallbacksOnServer(this);
			mainController.AddSkinChangedCallback(m_SkinCallbackOnServer);
			mainController.AddSpawnEffectCallback(this);
			physicCharacterController.AddTooTiredToDoSthCallback(this);
			base.state.index = mainController.index;
			base.state.healthForDisplay = mainController.healthForDisplay;
			base.state.Dizzy = mainController.dizzyForDisplay;
			base.state.Power = mainController.powerForDisplay;
			base.state.readyToPlay = mainController.readyToPlay;
			base.state.killNumber = mainController.killNumber;
			base.state.isInMainLobby = mainController.isInMainLobby;
			base.state.deathNumber = mainController.deathNumber;
			base.state.isInGame = mainController.isInGame;
			base.state.isPlaying = mainController.isPlaying;
			base.state.score = mainController.score;
			base.state.skinSource = (int)mainController.skinSource;
			base.state.isOwnWeapon = mainController.isOwnWeapon;
			base.state.maxPowerMultiByDrink = Mathf.RoundToInt(mainController.maxPowerMultiByDrink);
			base.state.buffMask = mainController.buffMask;
			base.state.eyeState = (int)mainController.eyeState;
			base.state.isConscious = m_CharacterStates.isConscious;
			mainController.AddIndexChangedCallback(this);
			mainController.AddHealthForDisplayChangedCallbacks(this);
			mainController.AddDizzyForDisplayChangedCallback(this);
			mainController.AddPowerForDisplayChangedCallback(this);
			mainController.AddReadyToPlayChangedCallback(this);
			mainController.AddKillNumberChangedCallback(this);
			mainController.AddIsInMainLobbyChangedCallback(this);
			mainController.AddDeathNumberChangedCallback(this);
			mainController.AddIsInGameChangedCallback(this);
			mainController.AddIsPlayingChangedCallback(this);
			mainController.AddScoreChangedCallback(this);
			mainController.AddSkinSourceChangedCallback(this);
			mainController.AddIsOwnWeaponChangedCallback(this);
			mainController.AddMaxPowerMultiByDrinkChangedCallback(this);
			mainController.AddBuffMaskChangedCallback(this);
			mainController.AddEyeStateChangedCallback(this);
			m_CharacterStates.AddIsConsciousChangedCallback(this);
			Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
			Transform transform = base.transform;
			Vector3 size = HelperUtil.GetBoundsOfColliders(componentsInChildren).size;
			m_MaxBoundsSize = ((size.x > size.y) ? size.x : size.y);
			m_MaxBoundsSize = ((m_MaxBoundsSize > size.z) ? m_MaxBoundsSize : size.z);
		}
	}

	public override void Detached()
	{
		base.Detached();
		if (mainController != null)
		{
			mainController.RemoveIndexChangedCallback(this);
			mainController.RemoveHealthForDisplayChangedCallback(this);
			mainController.RemoveDizzyForDisplayChangedCallback(this);
			mainController.RemovePowerForDisplayChangedCallback(this);
			mainController.RemoveReadyToPlayChangedCallback(this);
			mainController.RemoveKillNumberChangedCallback(this);
			mainController.RemoveIsInMainLobbyChangedCallback(this);
			mainController.RemoveDeathNumberChangedCallback(this);
			mainController.RemoveIsInGameChangedCallback(this);
			mainController.RemoveIsPlayingChangedCallback(this);
			mainController.RemoveScoreChangedCallback(this);
			mainController.RemoveSkinSourceChangedCallback(this);
			mainController.RemoveIsOwnWeaponChangedCallback(this);
			mainController.RemoveMaxPowerMultiByDrinkChangedCallback(this);
			mainController.RemoveBuffMaskChangedCallback(this);
			mainController.RemoveEyeStateChangedCallback(this);
		}
		if (m_CharacterStates != null)
		{
			m_CharacterStates.RemoveIsConsciousChangedCallback(this);
		}
	}

	private void OnPowerNotEnoughC()
	{
		if (physicCharacterController != null)
		{
			physicCharacterController.BroadcastTooTiredToDoSth(physicCharacterController);
		}
	}

	public override void ControlGained()
	{
		if (Debug.isDebugBuild)
		{
			mainController.skeletonHip.gameObject.AddComponent<PositionReporter>();
		}
		if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlledCharacter(mainController);
			base.state.AddCallback("Power", OnPowerChangedC);
		}
		mainController.isSelfControlled = true;
	}

	public override float CalculateEventPriority(BoltConnection connection, Bolt.Event evnt)
	{
		return 1f;
	}

	private void RecalculateBounds()
	{
		Profiler.BeginSample("RecalculateBounds");
		m_EntityBounds = new Bounds(mainController.skeletonHip.position, Vector3.one * m_MaxBoundsSize);
		Profiler.EndSample();
	}

	public override void SimulateController()
	{
		if (m_SkipInput-- > 0)
		{
			return;
		}
		mainController.GetInputData();
		if (!mainController.readyToPlay && SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.Ongoing && (SingletonMonoBehaviour<LoadingScene>.singleton == null || !SingletonMonoBehaviour<LoadingScene>.singleton.isLoading))
		{
			SendChangeSkinEvent();
		}
		bool flag = false;
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ending && SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
		{
			flag = true;
		}
		else if (mainController.isPlaying)
		{
			flag = true;
		}
		if (!m_IsAttached)
		{
			flag = false;
		}
		if (SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera == null)
		{
			flag = false;
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		ICharacherCommandInput characherCommandInput = CharacherCommand.Create();
		characherCommandInput.moveX = mainController.inputData.moveX;
		characherCommandInput.moveY = mainController.inputData.moveY;
		characherCommandInput.jump = mainController.inputData.jump;
		characherCommandInput.punch = mainController.inputData.punch;
		characherCommandInput.grab = mainController.inputData.grab;
		characherCommandInput.headbutt = mainController.inputData.headbutt;
		characherCommandInput.kick = mainController.inputData.kick;
		characherCommandInput.run = mainController.inputData.run;
		characherCommandInput.mouseAction = mainController.inputData.mouseAction;
		if (mainController.isInputEnable && mainController.readyToPlay && mainController.isInGame && base.state.isConscious && !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && mainController.simulateHeadMove != null)
		{
			mainController.simulateHeadMove.moveX = characherCommandInput.moveX;
			mainController.simulateHeadMove.moveY = characherCommandInput.moveY;
			mainController.simulateHeadMove.jump = characherCommandInput.jump;
		}
		if (Math.Abs(characherCommandInput.moveX) > float.Epsilon || Math.Abs(characherCommandInput.moveY) > float.Epsilon || characherCommandInput.jump || characherCommandInput.grab || characherCommandInput.kick || characherCommandInput.run || characherCommandInput.grab || characherCommandInput.punch || characherCommandInput.mouseAction)
		{
			lastInputTime = Time.realtimeSinceStartup;
		}
		else if (Time.realtimeSinceStartup - lastInputTime > 100000f)
		{
			RandomInput(characherCommandInput);
		}
		if (Debug.isDebugBuild)
		{
			if (characherCommandInput.grab)
			{
				AutoCreateSingleton<InputDisplayer>.singleton.EnqueueLocalInput('P');
			}
			if (characherCommandInput.headbutt)
			{
				AutoCreateSingleton<InputDisplayer>.singleton.EnqueueLocalInput('H');
			}
			if (characherCommandInput.jump)
			{
				AutoCreateSingleton<InputDisplayer>.singleton.EnqueueLocalInput('J');
			}
			if (characherCommandInput.kick)
			{
				AutoCreateSingleton<InputDisplayer>.singleton.EnqueueLocalInput('K');
			}
		}
		if (!base.entity.QueueInput(characherCommandInput))
		{
			m_InputErrorCount++;
			m_SkipInput = 2;
			for (int i = 0; i < m_InputErrorCount - 1; i++)
			{
				if (m_SkipInput >= 128)
				{
					break;
				}
				m_SkipInput *= 2;
			}
			Debug.LogWarningFormat("[CharacterNetworkEntity] Command queue is full, wait for {0} frames.", m_SkipInput);
			if (m_SkipInput == 128)
			{
				StartCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.CheckInternetConnection());
				base.entity.ClearCommandQueue();
				Debug.LogWarning("[CharacterNetworkEntity] Command queue is full and waited for maximum frames, clear the queue.");
				m_InputErrorCount = 0;
				m_SkipInput = 0;
				base.entity.QueueInput(characherCommandInput);
			}
		}
		else
		{
			m_InputErrorCount = 0;
			m_SkipInput = 0;
		}
	}

	public override void ExecuteCommand(Command command, bool resetState)
	{
		if (!mainController.isInputEnable)
		{
			return;
		}
		CharacherCommand characherCommand = (CharacherCommand)command;
		if (!resetState && BoltNetwork.isServer && ((SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ending && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard) || (mainController.readyToPlay && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.WinnerGenerated)))
		{
			characherCommand.Input.moveX = ((Mathf.Abs(characherCommand.Input.moveX) < 0.01f) ? 0f : characherCommand.Input.moveX);
			characherCommand.Input.moveY = ((Mathf.Abs(characherCommand.Input.moveY) < 0.01f) ? 0f : characherCommand.Input.moveY);
			if (mainController.gamerInfo != null && (characherCommand.Input.jump || characherCommand.Input.punch || characherCommand.Input.grab || characherCommand.Input.headbutt || characherCommand.Input.kick || characherCommand.Input.run || characherCommand.Input.moveX != 0f || characherCommand.Input.moveY != 0f || characherCommand.Input.mouseAction))
			{
				mainController.gamerInfo.ResetAfkTime();
			}
			mainController.inputData.moveX = characherCommand.Input.moveX;
			mainController.inputData.moveY = characherCommand.Input.moveY;
			mainController.inputData.jump = characherCommand.Input.jump;
			mainController.inputData.headbutt = characherCommand.Input.headbutt;
			mainController.inputData.kick = characherCommand.Input.kick;
			mainController.inputData.punch = characherCommand.Input.punch;
			mainController.inputData.grab = characherCommand.Input.grab;
			mainController.inputData.run = characherCommand.Input.run;
			mainController.inputData.mouseAction = characherCommand.Input.mouseAction;
			mainController.ForceManipulateCharacter();
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[mainController:{0}", mainController);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	private void InitRigiBodiesList()
	{
		GreenHead = base.transform.Find("GreenHead").gameObject;
		GreenChest = base.transform.Find("GreenChest").gameObject;
		GreenWaist = base.transform.Find("GreenWaist").gameObject;
		GreenHip = base.transform.Find("GreenHip").gameObject;
		GreenLegL1 = base.transform.Find("GreenLegL1").gameObject;
		GreenLegL2 = base.transform.Find("GreenLegL2").gameObject;
		GreenLegR1 = base.transform.Find("GreenLegR1").gameObject;
		GreenLegR2 = base.transform.Find("GreenLegR2").gameObject;
		GreenUpperArmL = base.transform.Find("GreenUpperArmL").gameObject;
		GreenUpperArmR = base.transform.Find("GreenUpperArmR").gameObject;
		GreenForeArmL = base.transform.Find("GreenForeArmL").gameObject;
		GreenForeArmR = base.transform.Find("GreenForeArmR").gameObject;
		GreenFistL = base.transform.Find("GreenFistL").gameObject;
		GreenFistR = base.transform.Find("GreenFistR").gameObject;
		AllParts = new List<GameObject>
		{
			GreenHead, GreenChest, GreenWaist, GreenHip, GreenLegL1, GreenLegL2, GreenLegR1, GreenLegR2, GreenUpperArmL, GreenUpperArmR,
			GreenForeArmL, GreenForeArmR, GreenFistL, GreenFistR
		};
	}

	private void OnPlayerKillNumberChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ICharacterState characterState = (ICharacterState)state;
		mainController.killNumber = characterState.killNumber;
	}

	private void BindTransforms()
	{
		m_IsSyncing = true;
		base.state.SetTransforms(base.state.HipTransform, mainController.skeletonHip);
		base.state.SetTransforms(base.state.LegL1Transform, mainController.skeletonLCalf01);
		base.state.SetTransforms(base.state.LegR1Transform, mainController.skeletonRCalf01);
		base.state.SetTransforms(base.state.ChestTransform, mainController.skeletonChest01);
		base.state.SetTransforms(base.state.HeadTransform, mainController.skeletonHead01);
		base.state.SetTransforms(base.state.ForeArmLTransform, mainController.skeletonForeArmL01);
		base.state.SetTransforms(base.state.ForeArmRTransform, mainController.skeletonForeArmR01);
	}

	private void UnbindTransform()
	{
		m_IsSyncing = false;
		base.state.SetTransforms(base.state.HipTransform, null);
		base.state.SetTransforms(base.state.LegL1Transform, null);
		base.state.SetTransforms(base.state.LegR1Transform, null);
		base.state.SetTransforms(base.state.ChestTransform, null);
		base.state.SetTransforms(base.state.HeadTransform, null);
		base.state.SetTransforms(base.state.ForeArmLTransform, null);
		base.state.SetTransforms(base.state.ForeArmRTransform, null);
	}

	private IEnumerator ShowDelayed()
	{
		yield return new WaitForEndOfFrame();
		mainController.Show();
	}

	private void OnIndexChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ICharacterState characterState = (ICharacterState)state;
		mainController.index = characterState.index;
	}

	private void OnReadyToPlayChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ICharacterState characterState = (ICharacterState)state;
		mainController.readyToPlay = characterState.readyToPlay;
	}

	private void OnPowerChangedC()
	{
		mainController.powerForDisplay = base.state.Power;
	}

	private void OnSkinChangedC()
	{
		Debug.LogFormat("[CharacterNetworkEntity] OnSkinChangedC, skinName:{0}, this:{1}", base.state.skinName, this);
		if (string.IsNullOrEmpty(base.state.skinName))
		{
			return;
		}
		string[] array = base.state.skinName.Split('-');
		if (array.Length == 3)
		{
			string skinName = array[0];
			int colorIndex = int.Parse(array[2]);
			if (array[1] == "Solo")
			{
				mainController.ChangeSoloSkin(skinName, colorIndex);
			}
			else if (array[1] == "Team1")
			{
				mainController.ChangeTeamSkin(skinName, 1, colorIndex);
			}
			else if (array[1] == "Team2")
			{
				mainController.ChangeTeamSkin(skinName, 2, colorIndex);
			}
		}
	}

	private void OnIsInMainLobbyChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ICharacterState characterState = (ICharacterState)state;
		mainController.isInMainLobby = characterState.isInMainLobby;
	}

	private void OnDeathNumberChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ICharacterState characterState = (ICharacterState)state;
		mainController.deathNumber = characterState.deathNumber;
	}

	private void SendChangeSkinEvent()
	{
		MainController.InputValueType inputValueType = mainController.GetInputValueType(mainController.inputData.lobbyX, mainController.inputData.lobbyY);
		PlayerChangeSkinEvent playerChangeSkinEvent = new PlayerChangeSkinEvent();
		playerChangeSkinEvent.localIndex = mainController.localId;
		CharacterChangeColorEvent characterChangeColorEvent = new CharacterChangeColorEvent();
		characterChangeColorEvent.localIndex = mainController.localId;
		switch (inputValueType)
		{
		case MainController.InputValueType.PositiveHorizontal:
		{
			SkinData nextValidSkinData = mainController.GetNextValidSkinData();
			playerChangeSkinEvent.skinShortCode = nextValidSkinData.shortCode;
			EventSender.SendClientToServerEvent(ServerEventId.ChangeSkin, JsonUtility.ToJson(playerChangeSkinEvent));
			break;
		}
		case MainController.InputValueType.NegativeHorizontal:
		{
			SkinData prevValidSkinData = mainController.GetPrevValidSkinData();
			playerChangeSkinEvent.skinShortCode = prevValidSkinData.shortCode;
			EventSender.SendClientToServerEvent(ServerEventId.ChangeSkin, JsonUtility.ToJson(playerChangeSkinEvent));
			break;
		}
		case MainController.InputValueType.PositiveVertical:
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				string cannot_change_color_in_Team_Mode2 = ScriptLocalization.Tips.Cannot_change_color_in_Team_Mode;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(cannot_change_color_in_Team_Mode2);
			}
			else
			{
				characterChangeColorEvent.isNext = true;
				EventSender.SendClientToServerEvent(ServerEventId.ChangeColor, JsonUtility.ToJson(characterChangeColorEvent));
			}
			break;
		case MainController.InputValueType.NegativeVertical:
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				string cannot_change_color_in_Team_Mode = ScriptLocalization.Tips.Cannot_change_color_in_Team_Mode;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(cannot_change_color_in_Team_Mode);
			}
			else
			{
				characterChangeColorEvent.isNext = false;
				EventSender.SendClientToServerEvent(ServerEventId.ChangeColor, JsonUtility.ToJson(characterChangeColorEvent));
			}
			break;
		}
	}

	private void RandomInput(ICharacherCommandInput input)
	{
		input.moveX = UnityEngine.Random.Range(-1f, 1f);
		input.moveY = UnityEngine.Random.Range(-1f, 1f);
		input.jump = UnityEngine.Random.Range(0f, 100f) < 0.1f;
		input.grab = UnityEngine.Random.Range(0f, 100f) < 1f;
		input.headbutt = UnityEngine.Random.Range(0f, 100f) < 0.01f;
		input.kick = input.jump && UnityEngine.Random.Range(0f, 100f) < 30f;
	}

	public void DisableSyncC()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("Should not call on server");
		}
		if (mainController != null)
		{
			Debug.LogFormat("[CharacterNetworkEntity] DisableSyncC, mainController:{0}", mainController);
		}
		else
		{
			Debug.LogFormat("[CharacterNetworkEntity] DisableSyncC");
		}
		m_SyncDisabledOnClient = true;
		UnbindTransform();
	}

	public void EnableSyncC()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("Should not call on server");
		}
		if (mainController != null)
		{
			Debug.LogFormat("[CharacterNetworkEntity] EnableSyncC, mainController:{0}", mainController);
		}
		else
		{
			Debug.LogFormat("[CharacterNetworkEntity] EnableSyncC");
		}
		m_SyncDisabledOnClient = false;
		BindTransforms();
	}

	public bool IsSyncing()
	{
		return m_IsSyncing;
	}

	private void SetRigidbodyFollowSkeletonTarget(GameObject go)
	{
		CharacterSkinRoot component = go.GetComponent<CharacterSkinRoot>();
		if (component != null)
		{
			m_HeadRigidbodyFollowSkeleton.targetToFollow = component.head01;
			m_ChestRigidbodyFollowSkeleton.targetToFollow = component.chest01;
			m_WaistRigidbodyFollowSkeleton.targetToFollow = component.waist02;
			m_HipRigidbodyFollowSkeleton.targetToFollow = component.hip;
			m_LegL1RigidbodyFollowSkeleton.targetToFollow = component.lThigh;
			m_LegL2RigidbodyFollowSkeleton.targetToFollow = component.lCalfL01;
			m_LegR1RigidbodyFollowSkeleton.targetToFollow = component.rThigh;
			m_LegR2RigidbodyFollowSkeleton.targetToFollow = component.rCalf01;
			m_UpperArmLRigidbodyFollowSkeleton.targetToFollow = component.lUpperArm01;
			m_UpperArmRRigidbodyFollowSkeleton.targetToFollow = component.rUpperArm01;
			m_ForeArmLRigidbodyFollowSkeleton.targetToFollow = component.lForeArm01;
			m_ForeArmRRigidbodyFollowSkeleton.targetToFollow = component.rForeArm01;
			m_FistLRigidbodyFollowSkeleton.targetToFollow = component.lForeArm01;
			m_FistRRigidbodyFollowSkeleton.targetToFollow = component.rForeArm01;
		}
	}

	void MainController.IOnSpawnEffectCallback.OnSpawnEffect(int index, int level)
	{
		if (BoltNetwork.isClient)
		{
			throw new InvalidOperationException();
		}
		HitEffectEvent hitEffectEvent = HitEffectEvent.Create(base.entity, EntityTargets.EveryoneExceptOwner);
		hitEffectEvent.index = index;
		hitEffectEvent.hitLevel = level;
		hitEffectEvent.Send();
	}

	void PhysicCharacterController.ITooTiredToAttackCallback.OnTooTiredToDoSth(PhysicCharacterController MCFOLNMFCPN)
	{
		base.state.powerNotEnough();
	}

	void MainController.IIndexChangedCallbacks.OnIndexChanged(MainController mainController, int index)
	{
		base.state.index = index;
	}

	void MainController.IHealthForDisplayChangedCallbacks.OnHealthForDisplayChanged(int healthForDisplay)
	{
		base.state.healthForDisplay = healthForDisplay;
	}

	void MainController.IDizzyForDisplayChangedCallbacks.OnDizzyForDisplayChanged(MainController mainController, int dizzyForDisplay)
	{
		base.state.Dizzy = dizzyForDisplay;
	}

	void MainController.IPowerForDisplayChangedCallbacks.OnPowerForDisplayChanged(MainController mainController, int powerForDisplay)
	{
		base.state.Power = powerForDisplay;
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		base.state.readyToPlay = readyToPlay;
	}

	void MainController.IKillNumberChangedCallbacks.OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber)
	{
		base.state.killNumber = newKillNumber;
	}

	void MainController.IIsInMainLobbyChangedCallbacks.OnIsInMainLobbyChanged(MainController mainController, bool isInMainLobby)
	{
		base.state.isInMainLobby = isInMainLobby;
	}

	void MainController.IDeathNumberChangedCallback.OnDeathNumberChanged(MainController mainController, int oriDeathNumber, int newDeathNumber)
	{
		base.state.deathNumber = newDeathNumber;
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController mainController, bool isInGame)
	{
		base.state.isInGame = isInGame;
	}

	void MainController.IIsPlayingChangedCallback.OnIsPlayingChanged(MainController mainController, bool isPlaying)
	{
		base.state.isPlaying = isPlaying;
	}

	void MainController.IScoreChangedCallback.OnScoreChanged(MainController mainController, int score)
	{
		base.state.score = score;
	}

	void MainController.ISkinSourceChangedCallback.OnSkinSourceChanged(MainController mainController, AccountInfoInGame.SkinSourceType skinSourceType)
	{
		base.state.skinSource = (int)skinSourceType;
	}

	void MainController.IIsOwnWeaponChangedCallback.OnIsOwnWeaponChanged(MainController mainController, bool isOwnWeapon)
	{
		base.state.isOwnWeapon = isOwnWeapon;
	}

	void MainController.IMaxPowerMultiByDrinkChangedCallback.OnMaxPowerMultiByDrinkChanged(float maxPowerMultiByDrink)
	{
		base.state.maxPowerMultiByDrink = Mathf.RoundToInt(maxPowerMultiByDrink);
	}

	void MainController.IBuffMaskChangedCallback.OnBuffMaskChanged(MainController mainController, byte buffMask)
	{
		base.state.buffMask = buffMask;
	}

	void MainController.IEyeStateChangedCallback.OnEyeStateChanged(MainController mainController, MainController.EyeState eyeState)
	{
		base.state.eyeState = (int)eyeState;
	}

	void CharacterStates.IIsConsciousChangedCallback.OnIsConsciousChanged(CharacterStates characterStates)
	{
		base.state.isConscious = characterStates.isConscious;
	}

	void SkinController.ISkinChangedCallbacks.OnSkinChanged(SkinController skinController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
	{
		if (newSkinColorData != null && newSkinColorData.skinColorGo != null)
		{
			SetRigidbodyFollowSkeletonTarget(newSkinColorData.skinColorGo);
		}
	}

	public void ResetStateValue()
	{
		mainController.killNumber = base.state.killNumber;
		mainController.healthForDisplay = base.state.healthForDisplay;
		mainController.deathNumber = base.state.deathNumber;
		mainController.isConscious = base.state.isConscious;
		mainController.eyeState = (MainController.EyeState)base.state.eyeState;
		mainController.skinSource = (AccountInfoInGame.SkinSourceType)base.state.skinSource;
	}
}
