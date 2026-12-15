#define ENABLE_PROFILER
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using I2.Loc;
using NeoAi;
using Recreate.Scripts.Character;
using Recreate.Scripts.Network.Account;
using Replay;
using Ui;
using UnityEngine;
using UnityEngine.Profiling;

namespace Character;

public class MainController : CharacterBase, PhysicCharacterController.IWeaponGrabbedChangedCallback, CharacterStates.ICharacterHealthChangedCallback, CharacterStates.ICharacterDizzyChangedCallback, CharacterStates.ICharacterPowerChangedCallback, PhysicCharacterController.IHitSomeoneCallback, PhysicCharacterController.IGrabSomeoneCallback, PhysicCharacterController.IBothHandsReleaseCharacterCallback, GamerInfo.IAiDifficultyChangedCallback, GamerInfo.ILocalIndexChangedCallback, SkinController.ISkinChangedCallbacks, GamerInfo.IIndexChangedCallback, GamerInfo.ITeamIndexChangedCallback, GamerInfo.IGamerNameChangedCallback, GamerInfo.ILocalIdChangedCallback, GamerInfo.IAiCtrlTypeChangedCallback, CharacterStates.IIsConsciousChangedCallback
{
	public class InputData
	{
		public float lobbyX;

		public float lobbyY;

		public float moveX;

		public float moveY;

		public bool jump;

		public bool punch;

		public bool grab;

		public bool headbutt;

		public bool kick;

		public bool run;

		public bool mouseAction;

		public void Clear()
		{
			lobbyX = 0f;
			lobbyY = 0f;
			moveX = 0f;
			moveY = 0f;
			jump = false;
			punch = false;
			grab = false;
			headbutt = false;
			kick = false;
			run = false;
			mouseAction = false;
		}
	}

	public enum InputValueType
	{
		Invalid,
		PositiveHorizontal,
		NegativeHorizontal,
		PositiveVertical,
		NegativeVertical
	}

	public enum KilledBy
	{
		Unknown,
		Character,
		Harvester
	}

	public interface ISkinChangedCallbacks
	{
		void OnSkinChanged(MainController mainController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData);
	}

	public interface IDizzyStateChangedCallback
	{
		void OnDizzyStateChanged(MainController mainController, bool isDizzy);
	}

	public interface IKillNumberChangedCallbacks
	{
		void OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber);
	}

	public interface IDeathNumberChangedCallback
	{
		void OnDeathNumberChanged(MainController mainController, int oriDeathNumber, int newDeathNumber);
	}

	public interface ICharacterTeamIndexChangedCallbacks
	{
		void OnCharacterTeamIndexChanged(MainController mainController, int newTeamIndex);
	}

	public interface IIsConsciousChangedCallback
	{
		void OnIsConsciousChanged(MainController mainController, MainController hitter, bool isConscious);
	}

	public interface IScoreChangedCallback
	{
		void OnScoreChanged(MainController mainController, int score);
	}

	public interface IReadyToPlayChangedCallbacks
	{
		void OnReadyToPlayChanged(MainController mainController, bool readyToPlay);
	}

	public interface IIsPlayingChangedCallback
	{
		void OnIsPlayingChanged(MainController mainController, bool isPlaying);
	}

	public interface IIsInGameChangedCallback
	{
		void OnIsInGameChanged(MainController mainController, bool isInGame);
	}

	public interface ILocalIdChangeCallbacks
	{
		void OnLocalIdChanged(MainController mainController, int localId);
	}

	public interface IIndexChangedCallbacks
	{
		void OnIndexChanged(MainController mainController, int index);
	}

	public interface ILocalIndexChangedCallbacks
	{
		void OnLocalIndexChanged(MainController mainController, int localIndex);
	}

	public interface ICharacterStateChangeCallbacks
	{
		void OnCharacterNameChanged(MainController mainController);
	}

	public interface ICharacterHealthCallbacks
	{
		void OnPlayerDead(MainController mainController);

		void OnPlayerRevived(MainController mainController);
	}

	public interface IHealthForDisplayChangedCallbacks
	{
		void OnHealthForDisplayChanged(int healthForDisplay);
	}

	public interface IPowerForDisplayChangedCallbacks
	{
		void OnPowerForDisplayChanged(MainController mainController, int powerForDisplay);
	}

	public interface IPowerExhaustionChangedCallback
	{
		void OnPowerExhaustionChanged(MainController mainController);
	}

	public interface IDizzyForDisplayChangedCallbacks
	{
		void OnDizzyForDisplayChanged(MainController mainController, int dizzyForDisplay);
	}

	public interface IMaxPowerMultiByDrinkChangedCallback
	{
		void OnMaxPowerMultiByDrinkChanged(float maxPowerMultiByDrink);
	}

	public interface ICameraShakeCallback
	{
		void ShakeCamera(int level);
	}

	public interface IOnSpawnEffectCallback
	{
		void OnSpawnEffect(int index, int level);
	}

	public interface IIsInMainLobbyChangedCallbacks
	{
		void OnIsInMainLobbyChanged(MainController mainController, bool isInMainLobby);
	}

	public interface IGamerInfoAssignedCallbacks
	{
		void OnGamerInfoAssigned(MainController mainController);
	}

	public interface IAboutToDestroyCallbacks
	{
		void OnAboutToDestroy(MainController mainController);
	}

	public interface ISkinSourceChangedCallback
	{
		void OnSkinSourceChanged(MainController mainController, AccountInfoInGame.SkinSourceType skinSourceType);
	}

	public interface IIsOwnWeaponChangedCallback
	{
		void OnIsOwnWeaponChanged(MainController mainController, bool isOwnWeapon);
	}

	public interface IBuffMaskChangedCallback
	{
		void OnBuffMaskChanged(MainController mainController, byte buffMask);
	}

	public interface IEyeStateChangedCallback
	{
		void OnEyeStateChanged(MainController mainController, EyeState eyeState);
	}

	public enum EyeState
	{
		Idle,
		Normal,
		Hard,
		Harder,
		Passout
	}

	private const float kDefaultAntiElectrifiedMinDuration = 0.05f;

	private const float kDefaultAntiElectrifiedMaxDuration = 3f;

	private const float kDefaultAntiElectrifiedRiseSpeed = 0.1f;

	private const float kDefaultAntiElectrifiedDropSpeed = 0.25f;

	public bool isApplyDebugKillNumber = false;

	public int debugKillNumber = 1;

	public SimulateHeadMove simulateHeadMove;

	private HashSet<ISkinChangedCallbacks> m_SkinChangedCallbackses = new HashSet<ISkinChangedCallbacks>();

	private HashSet<IDizzyStateChangedCallback> m_DizzyStateChangedCallbacks = new HashSet<IDizzyStateChangedCallback>();

	private HashSet<IKillNumberChangedCallbacks> m_KillNumberChangedCallbackses = new HashSet<IKillNumberChangedCallbacks>();

	private HashSet<IDeathNumberChangedCallback> m_DeathNumberChangedCallbacks = new HashSet<IDeathNumberChangedCallback>();

	private HashSet<ICharacterTeamIndexChangedCallbacks> m_CharacterTeamIndexChangedCallbackses = new HashSet<ICharacterTeamIndexChangedCallbacks>();

	private HashSet<IIsConsciousChangedCallback> m_IsConsciousChangedCallbacks = new HashSet<IIsConsciousChangedCallback>();

	private HashSet<IScoreChangedCallback> m_ScoreChangedCallbacks = new HashSet<IScoreChangedCallback>();

	private HashSet<IReadyToPlayChangedCallbacks> m_ReadyToPlayChangedCallbackses = new HashSet<IReadyToPlayChangedCallbacks>();

	private HashSet<IIsPlayingChangedCallback> m_IsPlayingChangedCallbacks = new HashSet<IIsPlayingChangedCallback>();

	private HashSet<IIsInGameChangedCallback> m_IsInGameChangedCallbacks = new HashSet<IIsInGameChangedCallback>();

	private HashSet<ILocalIdChangeCallbacks> m_LocalIdChangeCallbackses = new HashSet<ILocalIdChangeCallbacks>();

	private HashSet<IIndexChangedCallbacks> m_IndexChangedCallbackses = new HashSet<IIndexChangedCallbacks>();

	private HashSet<ILocalIndexChangedCallbacks> m_LocalIndexChangedCallbackses = new HashSet<ILocalIndexChangedCallbacks>();

	private HashSet<ICharacterStateChangeCallbacks> m_CharacterStateChangeCallbackses = new HashSet<ICharacterStateChangeCallbacks>();

	private HashSet<ICharacterHealthCallbacks> m_CharacterHealthCallbackses = new HashSet<ICharacterHealthCallbacks>();

	private HashSet<IHealthForDisplayChangedCallbacks> m_HealthForDisplayChangedCallbackses = new HashSet<IHealthForDisplayChangedCallbacks>();

	private HashSet<IPowerForDisplayChangedCallbacks> m_PowerForDisplayChangedCallbackses = new HashSet<IPowerForDisplayChangedCallbacks>();

	private HashSet<IPowerExhaustionChangedCallback> m_PowerExhaustionChangedCallbacks = new HashSet<IPowerExhaustionChangedCallback>();

	private HashSet<IDizzyForDisplayChangedCallbacks> m_DizzyForDisplayChangedCallbackses = new HashSet<IDizzyForDisplayChangedCallbacks>();

	private HashSet<IMaxPowerMultiByDrinkChangedCallback> m_MaxPowerMultiByDrinkChangedCallbacks = new HashSet<IMaxPowerMultiByDrinkChangedCallback>();

	private HashSet<ICameraShakeCallback> m_CameraShakeCallbacks = new HashSet<ICameraShakeCallback>();

	private readonly HashSet<IOnSpawnEffectCallback> m_SpawnEffectCallbacks = new HashSet<IOnSpawnEffectCallback>();

	private HashSet<IIsInMainLobbyChangedCallbacks> m_IsInMainLobbyChangedCallbackses = new HashSet<IIsInMainLobbyChangedCallbacks>();

	private HashSet<IGamerInfoAssignedCallbacks> m_GamerInfoAssignedCallbackses = new HashSet<IGamerInfoAssignedCallbacks>();

	private HashSet<IAboutToDestroyCallbacks> m_AboutToDestroyCallbackses = new HashSet<IAboutToDestroyCallbacks>();

	private HashSet<ISkinSourceChangedCallback> m_SkinSourceChangedCallbacks = new HashSet<ISkinSourceChangedCallback>();

	private HashSet<IIsOwnWeaponChangedCallback> m_IsOwnWeaponChangedCallbacks = new HashSet<IIsOwnWeaponChangedCallback>();

	private HashSet<IBuffMaskChangedCallback> m_BuffMaskChangedCallbacks = new HashSet<IBuffMaskChangedCallback>();

	private HashSet<IEyeStateChangedCallback> m_EyeStateChangedCallbacks = new HashSet<IEyeStateChangedCallback>();

	private InvincibleState m_InvincibleState = InvincibleState.Vincible;

	private NegateStunState m_NegateStunState = NegateStunState.Normal;

	private AccountInfoInGame.SkinSourceType m_SkinSource = AccountInfoInGame.SkinSourceType.Unknown;

	private bool m_IsOwnWeapon = false;

	public InputData inputData = new InputData();

	private Action<int> m_OnCharacterIndexChanged = null;

	private int m_Index = 0;

	private int m_KillIndex = 0;

	private Action<int> m_OnCharacterTeamIndexChanged = null;

	private int m_TeamIndex = 0;

	private int m_Score = 0;

	private string m_Client = string.Empty;

	private bool m_IsAboutToDestroy;

	private GamerInfo m_GamerInfo;

	private bool m_IsInMainLobby = false;

	public float replayEnabledTime = 0f;

	public bool isSelfControlled = false;

	public bool autoGenerateSkin = true;

	private bool m_IsInputConsumed;

	[SerializeField]
	private int m_LocalIdEditor = 0;

	private int m_LocalId = -1;

	private int m_LocalIndex = 0;

	private string m_PlayerName;

	private int m_KillNumber;

	private int m_DeathNumber;

	private string m_TeamName;

	private int m_HealthForDisplay = 200;

	private int m_PowerForDisplay = 200;

	private int m_DizzyForDisplay = 10;

	public int highForDisplay = 200;

	private SkinParameterData m_SkinParameterData = null;

	private bool m_IsReadyToPlay = false;

	private bool m_IsPlaying = false;

	private bool m_IsInGame = false;

	[SerializeField]
	protected AiMainFacade.AiCtrlType m_AiCtrlType = AiMainFacade.AiCtrlType.Unknown;

	private bool m_IsLatencyOn = false;

	[Header("Components")]
	public SkinController skinController;

	public KdaForPlayer kdaForPlayer;

	public PhysicCharacterController physicCharacterController;

	public CharacterStates characterStates;

	public HitWaterSprayEffect hitWaterSprayEffect;

	public CharacterSoundManager characterSoundManager;

	[Header("Rigidbody Transform")]
	public Transform rigidbodyHeadTransform;

	public Transform rigidbodyChestTransform;

	public Transform rigidbodyWaistTransform;

	public Transform rigidbodyHipTransform;

	public Transform rigidbodyLegL1Transform;

	public Transform rigidbodyLegL2Transform;

	public Transform rigidbodyLegR1Transform;

	public Transform rigidbodyLegR2Transform;

	public Transform rigidbodyUpperArmLTransform;

	public Transform rigidbodyUpperArmRTransform;

	public Transform rigidbodyForeArmLTransform;

	public Transform rigidbodyForeArmRTransform;

	public Transform rigidbodyFistLTransform;

	public Transform rigidbodyFistRTransform;

	[Header("Skeleton Transform")]
	public Transform skeletonHead01;

	public Transform skeletonChest01;

	public Transform skeletonWaist02;

	public Transform skeletonHip;

	public Transform skeletonLArm;

	public Transform skeletonLThigh;

	public Transform skeletonLCalf01;

	public Transform skeletonUpperArmL01;

	public Transform skeletonForeArmL01;

	public Transform skeletonRArm;

	public Transform skeletonRThigh;

	public Transform skeletonRCalf01;

	public Transform skeletonUpperArmR01;

	public Transform skeletonForeArmR01;

	[Header("Rigidbody")]
	public Rigidbody hipRigidbody;

	public Rigidbody chestRigidbody;

	private EyeState m_EyeState = EyeState.Normal;

	private byte m_BuffMask = 0;

	private KilledBy m_KilledBy = KilledBy.Unknown;

	private bool m_IsJumping;

	private bool m_IsAirBorneLastFrame;

	public bool localManipulateCharacterEnabled = false;

	private float m_MaxPowerMultiByGameSetting = 1f;

	private float m_MaxPowerMultiByDrink = 1f;

	private float m_MaxPowerMultiByMechanics = 1f;

	private float m_maxPowerMultiByDrinkDuration = 0f;

	private float m_PowerConsumptionSpeedMultiByGameSetting = 1f;

	private float m_PowerConsumptionSpeedMultiByEnvir = 1f;

	private float m_PowerConsumptionSpeedMultiByDrink = 1f;

	private float m_powerConsumptionSpeedMultiByDrinkDuration = 0f;

	private bool m_IsLocalInputEnable = true;

	private bool m_IsInputEnable = true;

	private Vector3 m_LocalXDir;

	private Vector3 m_LocalYDir;

	private float[] m_MoveXs;

	private float[] m_MoveYs;

	private bool[] m_Jumps;

	private bool[] m_Punches;

	private bool[] m_Headbutts;

	private bool[] m_Kicks;

	private bool[] m_Runs;

	private bool[] m_Grabs;

	private bool[] m_MouseActions;

	private int m_IndexToWriteInput;

	private int m_IndexToReadInput;

	private int m_Sl = 3;

	private float m_PowerRegenSpeedMultiByGameSetting = 1f;

	private float m_PowerRegenSpeedMultiByEnvir = 1f;

	private float m_PowerRegenSpeedMultiByDrink = 1f;

	private float m_powerRegenSpeedMultiByDrinkDuration = 0f;

	private InvincibleState invincibleState
	{
		get
		{
			return m_InvincibleState;
		}
		set
		{
			if (m_InvincibleState != value)
			{
				m_InvincibleState = value;
				characterStates.forceInvincible = value > InvincibleState.Vincible;
				Debug.LogFormat("New invincible state for {0}: {1}", m_PlayerName, Convert.ToString((int)invincibleState, 2).PadLeft(4, '0'));
			}
		}
	}

	private NegateStunState negateStunState
	{
		get
		{
			return m_NegateStunState;
		}
		set
		{
			if (m_NegateStunState != value)
			{
				m_NegateStunState = value;
				characterStates.forceImmuneToDizzy = value > NegateStunState.Normal;
				Debug.LogFormat("New negate stun state for {0}: {1}", m_PlayerName, Convert.ToString((int)negateStunState, 2).PadLeft(4, '0'));
			}
		}
	}

	public AccountInfoInGame.SkinSourceType skinSource
	{
		get
		{
			return m_SkinSource;
		}
		set
		{
			if (m_SkinSource == value)
			{
				return;
			}
			m_SkinSource = value;
			Debug.Log($"[MainController] skinSource:{m_SkinSource}, this:{this}");
			foreach (ISkinSourceChangedCallback skinSourceChangedCallback in m_SkinSourceChangedCallbacks)
			{
				skinSourceChangedCallback.OnSkinSourceChanged(this, m_SkinSource);
			}
		}
	}

	public bool isOwnWeapon
	{
		get
		{
			return m_IsOwnWeapon;
		}
		set
		{
			if (m_IsOwnWeapon == value)
			{
				return;
			}
			m_IsOwnWeapon = value;
			Debug.Log($"[MainController] isOwnWeapon:{m_IsOwnWeapon} this:{this}");
			foreach (IIsOwnWeaponChangedCallback isOwnWeaponChangedCallback in m_IsOwnWeaponChangedCallbacks)
			{
				isOwnWeaponChangedCallback.OnIsOwnWeaponChanged(this, m_IsOwnWeapon);
			}
		}
	}

	public bool isWeaponEquipped => physicCharacterController.WeaponGrabbed;

	public int index
	{
		get
		{
			return m_Index;
		}
		set
		{
			if (m_Index == value)
			{
				return;
			}
			m_Index = value;
			Debug.LogFormat("[MainController] new index:{0} for MainController:{1}", m_Index, this);
			foreach (IIndexChangedCallbacks indexChangedCallbackse in m_IndexChangedCallbackses)
			{
				indexChangedCallbackse.OnIndexChanged(this, m_Index);
			}
			if (m_OnCharacterIndexChanged != null)
			{
				m_OnCharacterIndexChanged(m_Index);
			}
		}
	}

	public int killerIndex
	{
		get
		{
			return m_KillIndex;
		}
		set
		{
			if (m_KillIndex != value)
			{
				m_KillIndex = value;
				Debug.LogFormat("[MainController] new killerIndex:{0} for MainController:{1}", m_KillIndex, this);
			}
		}
	}

	public int teamIndex
	{
		get
		{
			return m_TeamIndex;
		}
		set
		{
			if (m_TeamIndex == value)
			{
				return;
			}
			m_TeamIndex = value;
			Debug.LogFormat("[MainController] new teamIndex:{0} for MainController:{1}", m_TeamIndex, this);
			foreach (ICharacterTeamIndexChangedCallbacks characterTeamIndexChangedCallbackse in m_CharacterTeamIndexChangedCallbackses)
			{
				characterTeamIndexChangedCallbackse.OnCharacterTeamIndexChanged(this, m_TeamIndex);
			}
			teamName = string.Format("{0}{1}", "Team", m_TeamIndex);
			if (m_OnCharacterTeamIndexChanged != null)
			{
				m_OnCharacterTeamIndexChanged(m_TeamIndex);
			}
		}
	}

	public int score
	{
		get
		{
			return m_Score;
		}
		set
		{
			if (m_Score == value)
			{
				return;
			}
			m_Score = value;
			Debug.LogFormat("[MainController] score:{0} this:{1}", m_Score, this);
			foreach (IScoreChangedCallback scoreChangedCallback in m_ScoreChangedCallbacks)
			{
				scoreChangedCallback.OnScoreChanged(this, m_Score);
			}
		}
	}

	public string clientId
	{
		get
		{
			if (gamerInfo != null)
			{
				m_Client = gamerInfo.accountId;
			}
			return m_Client;
		}
	}

	public bool isAboutToDestroy
	{
		get
		{
			return m_IsAboutToDestroy;
		}
		set
		{
			if (m_IsAboutToDestroy == value)
			{
				return;
			}
			m_IsAboutToDestroy = value;
			Debug.LogFormat("[MainController] new isAboutToDestroy:{0}", m_IsAboutToDestroy);
			foreach (IAboutToDestroyCallbacks aboutToDestroyCallbackse in m_AboutToDestroyCallbackses)
			{
				aboutToDestroyCallbackse.OnAboutToDestroy(this);
			}
		}
	}

	public GamerInfo gamerInfo
	{
		get
		{
			return m_GamerInfo;
		}
		set
		{
			if (!(m_GamerInfo != value))
			{
				return;
			}
			if (m_GamerInfo != null)
			{
				m_GamerInfo.RemoveAiDifficultyChangedCallback(this);
				m_GamerInfo.RemoveLocalIndexChangedCallback(this);
				m_GamerInfo.RemoveIndexChangedCallback(this);
				m_GamerInfo.RemoveTeamIndexChangedCallback(this);
				m_GamerInfo.RemoveGamerNameChangedCallback(this);
				m_GamerInfo.RemoveLocalIdChangedCallback(this);
				m_GamerInfo.RemoveAiCtrlTypeChangedCallback(this);
			}
			m_GamerInfo = value;
			Debug.LogFormat("[MainController] new gamerInfo:{0} for MainController:{1}", (m_GamerInfo == null) ? "null" : m_GamerInfo.ToString(), this);
			if (!(m_GamerInfo != null))
			{
				return;
			}
			teamIndex = m_GamerInfo.teamIndex;
			playerName = m_GamerInfo.gamerName;
			localId = m_GamerInfo.localId;
			localIndex = m_GamerInfo.localIndex;
			SetAiDiffculty();
			if (aiFacade != null)
			{
				aiFacade.CtrlType = m_GamerInfo.aiCtrlType;
			}
			m_GamerInfo.AddAiDifficultyChangedCallback(this);
			m_GamerInfo.AddLocalIndexChangedCallback(this);
			m_GamerInfo.AddIndexChangedCallback(this);
			m_GamerInfo.AddTeamIndexChangedCallback(this);
			m_GamerInfo.AddGamerNameChangedCallback(this);
			m_GamerInfo.AddLocalIdChangedCallback(this);
			m_GamerInfo.AddAiCtrlTypeChangedCallback(this);
			foreach (IGamerInfoAssignedCallbacks gamerInfoAssignedCallbackse in m_GamerInfoAssignedCallbackses)
			{
				gamerInfoAssignedCallbackse.OnGamerInfoAssigned(this);
			}
		}
	}

	public bool isInMainLobby
	{
		get
		{
			return m_IsInMainLobby;
		}
		set
		{
			if (m_IsInMainLobby == value)
			{
				return;
			}
			m_IsInMainLobby = value;
			Debug.LogFormat("[MainController] new isInMainLobby:{0} for MainController:{1}", m_IsInMainLobby, this);
			foreach (IIsInMainLobbyChangedCallbacks isInMainLobbyChangedCallbackse in m_IsInMainLobbyChangedCallbackses)
			{
				isInMainLobbyChangedCallbackse.OnIsInMainLobbyChanged(this, m_IsInMainLobby);
			}
		}
	}

	public int localId
	{
		get
		{
			return m_LocalId;
		}
		set
		{
			if (m_LocalId == value)
			{
				return;
			}
			m_LocalId = value;
			Debug.LogFormat("[MainController] new localId:{0} for MainController:{1}", m_LocalId, this);
			foreach (ILocalIdChangeCallbacks localIdChangeCallbackse in m_LocalIdChangeCallbackses)
			{
				localIdChangeCallbackse.OnLocalIdChanged(this, m_LocalId);
			}
			if (m_LocalId < 4)
			{
				base.player = new CharacterInputPlayer(m_LocalId, this);
			}
		}
	}

	public int localIndex
	{
		get
		{
			return m_LocalIndex;
		}
		set
		{
			if (m_LocalIndex == value)
			{
				return;
			}
			m_LocalIndex = value;
			Debug.LogFormat("[MainController] new localIndex:{0} for MainController:{1}", m_LocalIndex, this);
			foreach (ILocalIndexChangedCallbacks localIndexChangedCallbackse in m_LocalIndexChangedCallbackses)
			{
				localIndexChangedCallbackse.OnLocalIndexChanged(this, m_LocalIndex);
			}
		}
	}

	public string playerName
	{
		get
		{
			return m_PlayerName;
		}
		private set
		{
			if (!(m_PlayerName != value))
			{
				return;
			}
			m_PlayerName = value;
			Debug.LogFormat("[MainController] new playerName:{0}, this:{1}", value, this);
			foreach (ICharacterStateChangeCallbacks characterStateChangeCallbackse in m_CharacterStateChangeCallbackses)
			{
				characterStateChangeCallbackse.OnCharacterNameChanged(this);
			}
			base.gameObject.name = m_PlayerName;
		}
	}

	public int killNumber
	{
		get
		{
			return m_KillNumber;
		}
		set
		{
			if (value == m_KillNumber)
			{
				return;
			}
			int oriKillNumber = m_KillNumber;
			m_KillNumber = value;
			Debug.LogFormat("[MainController] killNumber:{0} this:{1}", m_KillNumber, this);
			foreach (IKillNumberChangedCallbacks killNumberChangedCallbackse in m_KillNumberChangedCallbackses)
			{
				killNumberChangedCallbackse.OnKillNumberChanged(this, oriKillNumber, value);
			}
		}
	}

	public float deathTimer { get; set; }

	private float m_OnGroundTimer { get; set; }

	public int deathNumber
	{
		get
		{
			return m_DeathNumber;
		}
		set
		{
			if (value == m_DeathNumber)
			{
				return;
			}
			int oriDeathNumber = m_DeathNumber;
			m_DeathNumber = value;
			Debug.LogFormat("[MainController] deathNumber:{0} this:{1}", m_DeathNumber, this);
			foreach (IDeathNumberChangedCallback deathNumberChangedCallback in m_DeathNumberChangedCallbacks)
			{
				deathNumberChangedCallback.OnDeathNumberChanged(this, oriDeathNumber, m_DeathNumber);
			}
		}
	}

	public bool isTrainingAgent { get; set; }

	public string teamName
	{
		get
		{
			return m_TeamName;
		}
		private set
		{
			if (value != m_TeamName)
			{
				m_TeamName = value;
			}
		}
	}

	public int healthForDisplay
	{
		get
		{
			return m_HealthForDisplay;
		}
		set
		{
			if (m_HealthForDisplay == value)
			{
				return;
			}
			float num = m_HealthForDisplay;
			m_HealthForDisplay = value;
			if (num > 0f && m_HealthForDisplay <= 0)
			{
				maxPowerMultiByDrinkDuration = 0f;
				InvokeCharacterDeadCallbacks(isDead: true);
			}
			else if (num <= 0f && m_HealthForDisplay > 0)
			{
				InvokeCharacterDeadCallbacks(isDead: false);
			}
			foreach (IHealthForDisplayChangedCallbacks healthForDisplayChangedCallbackse in m_HealthForDisplayChangedCallbackses)
			{
				healthForDisplayChangedCallbackse.OnHealthForDisplayChanged(m_HealthForDisplay);
			}
		}
	}

	public int powerForDisplay
	{
		get
		{
			return m_PowerForDisplay;
		}
		set
		{
			if (m_PowerForDisplay == value)
			{
				return;
			}
			m_PowerForDisplay = value;
			foreach (IPowerForDisplayChangedCallbacks powerForDisplayChangedCallbackse in m_PowerForDisplayChangedCallbackses)
			{
				powerForDisplayChangedCallbackse.OnPowerForDisplayChanged(this, m_PowerForDisplay);
			}
			if (m_PowerForDisplay > 0)
			{
				return;
			}
			foreach (IPowerExhaustionChangedCallback powerExhaustionChangedCallback in m_PowerExhaustionChangedCallbacks)
			{
				powerExhaustionChangedCallback.OnPowerExhaustionChanged(this);
			}
		}
	}

	public int dizzyForDisplay
	{
		get
		{
			return m_DizzyForDisplay;
		}
		set
		{
			if (m_DizzyForDisplay == value)
			{
				return;
			}
			int num = m_DizzyForDisplay;
			m_DizzyForDisplay = value;
			hitWaterSprayEffect.DizzyForDisplay = value;
			if (num > 0 && m_DizzyForDisplay <= 0)
			{
				foreach (IDizzyStateChangedCallback dizzyStateChangedCallback in m_DizzyStateChangedCallbacks)
				{
					dizzyStateChangedCallback.OnDizzyStateChanged(this, isDizzy: true);
				}
			}
			else if (num <= 0 && m_DizzyForDisplay > 0)
			{
				foreach (IDizzyStateChangedCallback dizzyStateChangedCallback2 in m_DizzyStateChangedCallbacks)
				{
					dizzyStateChangedCallback2.OnDizzyStateChanged(this, isDizzy: false);
				}
			}
			foreach (IDizzyForDisplayChangedCallbacks dizzyForDisplayChangedCallbackse in m_DizzyForDisplayChangedCallbackses)
			{
				dizzyForDisplayChangedCallbackse.OnDizzyForDisplayChanged(this, m_DizzyForDisplay);
			}
		}
	}

	public bool isConscious
	{
		get
		{
			return characterStates != null && characterStates.isConscious;
		}
		set
		{
			if (characterStates != null)
			{
				characterStates.isConscious = value;
			}
		}
	}

	public List<Rigidbody> rigidbodies => physicCharacterController.rigidbodies;

	public SkinParameterData skinParameterData
	{
		get
		{
			return m_SkinParameterData;
		}
		set
		{
			if (m_SkinParameterData != value)
			{
				m_SkinParameterData = value;
			}
		}
	}

	public Vector3 characterVelocity
	{
		get
		{
			if (hipRigidbody != null)
			{
				return hipRigidbody.velocity;
			}
			return Vector3.zero;
		}
	}

	public bool readyToPlay
	{
		get
		{
			return m_IsReadyToPlay;
		}
		set
		{
			if (m_IsReadyToPlay == value)
			{
				return;
			}
			m_IsReadyToPlay = value;
			Debug.LogFormat("[MainController] readyToPlay:{0} this:{1}", m_IsReadyToPlay, this);
			foreach (IReadyToPlayChangedCallbacks readyToPlayChangedCallbackse in m_ReadyToPlayChangedCallbackses)
			{
				readyToPlayChangedCallbackse.OnReadyToPlayChanged(this, value);
			}
		}
	}

	public bool isPlaying
	{
		get
		{
			return m_IsPlaying;
		}
		set
		{
			if (m_IsPlaying == value)
			{
				return;
			}
			m_IsPlaying = value;
			Debug.LogFormat("[MainController] isPlaying:{0} this:{1}:", m_IsPlaying, this);
			foreach (IIsPlayingChangedCallback isPlayingChangedCallback in m_IsPlayingChangedCallbacks)
			{
				isPlayingChangedCallback.OnIsPlayingChanged(this, m_IsPlaying);
			}
		}
	}

	public bool isInGame
	{
		get
		{
			return m_IsInGame;
		}
		set
		{
			if (m_IsInGame == value)
			{
				return;
			}
			m_IsInGame = value;
			foreach (IIsInGameChangedCallback isInGameChangedCallback in m_IsInGameChangedCallbacks)
			{
				isInGameChangedCallback.OnIsInGameChanged(this, m_IsInGame);
			}
			Debug.LogFormat("[MainController] new isInGame:{0} for MainController:{1}", m_IsInGame, this);
			if (m_IsInGame)
			{
				string skinName = GetSkinName();
				if (!string.IsNullOrEmpty(skinName) && AutoCreateSingleton<SkinLoadManager>.singleton != null && AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic.ContainsKey(skinName))
				{
					skinParameterData = AutoCreateSingleton<SkinLoadManager>.singleton.allSkinParameterDataDic[skinName];
				}
				else
				{
					skinParameterData = SkinParameterData.defaultSkinParameterData;
				}
				float num = (float)skinParameterData.maxHealth / 100f;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
				{
					num *= SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio;
				}
				SetMaxHealth(num);
				float num2 = (float)skinParameterData.maxPower / 100f;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
				{
					num2 *= SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio;
				}
				maxPowerMultiByGameSetting = num2;
				float num3 = (float)skinParameterData.powerConsumptionSpeed / 100f;
				if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
				{
					num3 *= SingletonMonoBehaviour<BaseGameController>.singleton.powerConsumptionRatio;
				}
				PowerConsumptionSpeedMultiByGameSetting = num3;
				float num4 = (float)skinParameterData.powerRegenerationSpeed / 100f;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
				{
					num4 *= SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio;
				}
				PowerRegenSpeedMultiByGameSetting = num4;
				float healthRecoverSpeed = (float)skinParameterData.healthRecoverSpeed / 100f;
				SetHealthRecoverSpeed(healthRecoverSpeed);
				float num5 = (float)skinParameterData.dizzyRecoverSpeed / 100f;
				characterStates.DizzyRocoverSpeed *= num5;
				float num6 = (float)skinParameterData.antiElectrifiedMinDuration / 100f;
				characterStates.SetAntiElectrifiedMinDuration(num6 * 0.05f);
				float num7 = (float)skinParameterData.antiElectrifiedMaxDuration / 100f;
				characterStates.SetAntiElectrifiedMaxDuration(num7 * 3f);
				float num8 = (float)skinParameterData.antiElectrifiedRiseSpeed / 100f;
				characterStates.SetAntiElectrifiedRiseSpeed(num8 * 0.1f);
				float num9 = (float)skinParameterData.antiElectrifiedDropSpeed / 100f;
				characterStates.SetAntiElectrifiedDropSpeed(num9 * 0.25f);
			}
		}
	}

	public Transform skinHipTransform => (skinController != null) ? skinController.skinHipTransform : null;

	public Vector3 skinPos
	{
		get
		{
			if (skinHipTransform != null)
			{
				return skinHipTransform.position + Vector3.up * 0.3f;
			}
			return Vector3.zero;
		}
	}

	public Vector3 skinHipPos => (skinHipTransform != null) ? skinHipTransform.position : Vector3.zero;

	public GameObject grabbedWeapon
	{
		get
		{
			if (physicCharacterController != null)
			{
				return physicCharacterController.grabbedWeaponGo;
			}
			return null;
		}
	}

	public AiMainFacade aiFacade { get; private set; }

	public bool isLatencyOn
	{
		get
		{
			return m_IsLatencyOn;
		}
		set
		{
			if (m_IsLatencyOn != value)
			{
				m_IsLatencyOn = value;
				if (value)
				{
					ResetInputCache();
				}
			}
		}
	}

	public EyeState eyeState
	{
		get
		{
			return m_EyeState;
		}
		set
		{
			if (m_EyeState == value)
			{
				return;
			}
			skinController.EyeState = value;
			m_EyeState = value;
			foreach (IEyeStateChangedCallback eyeStateChangedCallback in m_EyeStateChangedCallbacks)
			{
				eyeStateChangedCallback.OnEyeStateChanged(this, m_EyeState);
			}
		}
	}

	public byte buffMask
	{
		get
		{
			return m_BuffMask;
		}
		set
		{
			if (m_BuffMask == value)
			{
				return;
			}
			skinController.BuffMask = value;
			m_BuffMask = value;
			foreach (IBuffMaskChangedCallback buffMaskChangedCallback in m_BuffMaskChangedCallbacks)
			{
				buffMaskChangedCallback.OnBuffMaskChanged(this, m_BuffMask);
			}
		}
	}

	public KilledBy killedBy
	{
		get
		{
			return m_KilledBy;
		}
		set
		{
			if (m_KilledBy != value)
			{
				m_KilledBy = value;
				Debug.LogFormat("[MainController] new killedBy:{0} for MainController:{1}", m_KilledBy, this);
			}
		}
	}

	public bool isJumping
	{
		get
		{
			return m_IsJumping;
		}
		set
		{
			if (m_IsJumping != value)
			{
				m_IsJumping = value;
				Debug.LogFormat("[MainController] m_IsJumping: {0}", m_IsJumping);
			}
		}
	}

	public bool isGrabbingByBothHands => physicCharacterController.ObjectGrabbedByLeftHand != null && physicCharacterController.ObjectGrabbedByRightHand != null;

	public float maxPowerMultiByGameSetting
	{
		get
		{
			return m_MaxPowerMultiByGameSetting;
		}
		set
		{
			if (value != m_MaxPowerMultiByGameSetting)
			{
				m_MaxPowerMultiByGameSetting = value;
				UpdateMaxPower();
			}
		}
	}

	public float maxPowerMultiByDrink
	{
		get
		{
			return m_MaxPowerMultiByDrink;
		}
		set
		{
			if (value == m_MaxPowerMultiByDrink)
			{
				return;
			}
			m_MaxPowerMultiByDrink = value;
			Debug.Log($"[MainController] maxPowerMultiByDrink:{m_MaxPowerMultiByDrink} this:{this}");
			foreach (IMaxPowerMultiByDrinkChangedCallback maxPowerMultiByDrinkChangedCallback in m_MaxPowerMultiByDrinkChangedCallbacks)
			{
				maxPowerMultiByDrinkChangedCallback.OnMaxPowerMultiByDrinkChanged(m_MaxPowerMultiByDrink);
			}
			UpdateMaxPower();
		}
	}

	public float maxPowerMultiByMechanics
	{
		get
		{
			return m_MaxPowerMultiByMechanics;
		}
		set
		{
			if (value != m_MaxPowerMultiByMechanics)
			{
				m_MaxPowerMultiByMechanics = value;
				Debug.Log($"[MainController] maxPowerMultiByMechanics:{m_MaxPowerMultiByMechanics} this:{this}");
				UpdateMaxPower();
			}
		}
	}

	public float maxPowerMultiByDrinkDuration
	{
		get
		{
			return m_maxPowerMultiByDrinkDuration;
		}
		set
		{
			if (m_maxPowerMultiByDrinkDuration != value)
			{
				if (value <= 0f)
				{
					maxPowerMultiByDrink = 1f;
				}
				m_maxPowerMultiByDrinkDuration = value;
			}
		}
	}

	public float PowerConsumptionSpeedMultiByGameSetting
	{
		get
		{
			return m_PowerConsumptionSpeedMultiByGameSetting;
		}
		set
		{
			if (value != m_PowerConsumptionSpeedMultiByGameSetting)
			{
				m_PowerConsumptionSpeedMultiByGameSetting = value;
				UpdatePowerConsumptionSpeed();
			}
		}
	}

	public float PowerConsumptionSpeedMultiByEnvir
	{
		get
		{
			return m_PowerConsumptionSpeedMultiByEnvir;
		}
		set
		{
			if (value != m_PowerConsumptionSpeedMultiByEnvir)
			{
				m_PowerConsumptionSpeedMultiByEnvir = value;
				UpdatePowerConsumptionSpeed();
			}
		}
	}

	public float PowerConsumptionSpeedMultiByDrink
	{
		get
		{
			return m_PowerConsumptionSpeedMultiByDrink;
		}
		set
		{
			if (value != m_PowerConsumptionSpeedMultiByDrink)
			{
				m_PowerConsumptionSpeedMultiByDrink = value;
				UpdatePowerConsumptionSpeed();
			}
		}
	}

	public float powerConsumptionSpeedMultiByDrinkDuration
	{
		get
		{
			return m_powerConsumptionSpeedMultiByDrinkDuration;
		}
		set
		{
			if (m_powerConsumptionSpeedMultiByDrinkDuration != value)
			{
				if (value <= 0f)
				{
					PowerConsumptionSpeedMultiByDrink = 1f;
				}
				m_powerConsumptionSpeedMultiByDrinkDuration = value;
			}
		}
	}

	public bool isLocalInputEnable
	{
		get
		{
			return m_IsLocalInputEnable;
		}
		set
		{
			m_IsLocalInputEnable = value;
			if (!value)
			{
				inputData.Clear();
				SendInputToPhysicCharacterController();
			}
		}
	}

	public bool isInputEnable
	{
		get
		{
			return m_IsInputEnable;
		}
		private set
		{
			if (m_IsInputEnable != value)
			{
				m_IsInputEnable = value;
				Debug.LogFormat("[MainController] new isInputEnable:{0} for mainController:{1}", m_IsInputEnable, this);
				if (!m_IsInputEnable)
				{
					inputData.Clear();
					SendInputToPhysicCharacterController();
				}
			}
		}
	}

	public float PowerRegenSpeedMultiByGameSetting
	{
		get
		{
			return m_PowerRegenSpeedMultiByGameSetting;
		}
		set
		{
			if (value != m_PowerRegenSpeedMultiByGameSetting)
			{
				m_PowerRegenSpeedMultiByGameSetting = value;
				UpdatePowerRegenSpeed();
			}
		}
	}

	public float PowerRegenSpeedMultiByEnvir
	{
		get
		{
			return m_PowerRegenSpeedMultiByEnvir;
		}
		set
		{
			if (value != m_PowerRegenSpeedMultiByEnvir)
			{
				m_PowerRegenSpeedMultiByEnvir = value;
				UpdatePowerRegenSpeed();
			}
		}
	}

	public float PowerRegenSpeedMultiByDrink
	{
		get
		{
			return m_PowerRegenSpeedMultiByDrink;
		}
		set
		{
			if (value != m_PowerRegenSpeedMultiByDrink)
			{
				m_PowerRegenSpeedMultiByDrink = value;
				UpdatePowerRegenSpeed();
			}
		}
	}

	public float powerRegenSpeedMultiByDrinkDuration
	{
		get
		{
			return m_powerRegenSpeedMultiByDrinkDuration;
		}
		set
		{
			if (m_powerRegenSpeedMultiByDrinkDuration != value)
			{
				if (value <= 0f)
				{
					PowerRegenSpeedMultiByDrink = 1f;
				}
				m_powerRegenSpeedMultiByDrinkDuration = value;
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

	public void AddDizzyStateChangedCallback(IDizzyStateChangedCallback callback)
	{
		m_DizzyStateChangedCallbacks.Add(callback);
	}

	public void RemoveDizzyStateChangedCallback(IDizzyStateChangedCallback callback)
	{
		m_DizzyStateChangedCallbacks.Remove(callback);
	}

	public void AddKillNumberChangedCallback(IKillNumberChangedCallbacks callbacks)
	{
		m_KillNumberChangedCallbackses.Add(callbacks);
	}

	public void RemoveKillNumberChangedCallback(IKillNumberChangedCallbacks callbacks)
	{
		m_KillNumberChangedCallbackses.Remove(callbacks);
	}

	public void AddDeathNumberChangedCallback(IDeathNumberChangedCallback callback)
	{
		m_DeathNumberChangedCallbacks.Add(callback);
	}

	public void RemoveDeathNumberChangedCallback(IDeathNumberChangedCallback callback)
	{
		m_DeathNumberChangedCallbacks.Remove(callback);
	}

	public void AddCharacterTeamIndexChangeCallback(ICharacterTeamIndexChangedCallbacks callbacks)
	{
		m_CharacterTeamIndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveCharacterTeamIndexChangeCallback(ICharacterTeamIndexChangedCallbacks callbacks)
	{
		m_CharacterTeamIndexChangedCallbackses.Remove(callbacks);
	}

	public void AddIsConsciousChangedCallback(IIsConsciousChangedCallback callback)
	{
		m_IsConsciousChangedCallbacks.Add(callback);
	}

	public void RemoveIsConsciousChangedCallback(IIsConsciousChangedCallback callback)
	{
		m_IsConsciousChangedCallbacks.Remove(callback);
	}

	public void AddScoreChangedCallback(IScoreChangedCallback callback)
	{
		m_ScoreChangedCallbacks.Add(callback);
	}

	public void RemoveScoreChangedCallback(IScoreChangedCallback callback)
	{
		m_ScoreChangedCallbacks.Remove(callback);
	}

	public void AddReadyToPlayChangedCallback(IReadyToPlayChangedCallbacks callbacks)
	{
		m_ReadyToPlayChangedCallbackses.Add(callbacks);
	}

	public void RemoveReadyToPlayChangedCallback(IReadyToPlayChangedCallbacks callbacks)
	{
		m_ReadyToPlayChangedCallbackses.Remove(callbacks);
	}

	public void AddIsPlayingChangedCallback(IIsPlayingChangedCallback callback)
	{
		m_IsPlayingChangedCallbacks.Add(callback);
	}

	public void RemoveIsPlayingChangedCallback(IIsPlayingChangedCallback callback)
	{
		m_IsPlayingChangedCallbacks.Remove(callback);
	}

	public void AddIsInGameChangedCallback(IIsInGameChangedCallback callback)
	{
		m_IsInGameChangedCallbacks.Add(callback);
	}

	public void RemoveIsInGameChangedCallback(IIsInGameChangedCallback callback)
	{
		m_IsInGameChangedCallbacks.Remove(callback);
	}

	public void AddLocalIdChangeCallback(ILocalIdChangeCallbacks callbacks)
	{
		m_LocalIdChangeCallbackses.Add(callbacks);
	}

	public void RemoveLocalIdChangeCallback(ILocalIdChangeCallbacks callbacks)
	{
		m_LocalIdChangeCallbackses.Remove(callbacks);
	}

	public void AddIndexChangedCallback(IIndexChangedCallbacks callbacks)
	{
		m_IndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveIndexChangedCallback(IIndexChangedCallbacks callbacks)
	{
		m_IndexChangedCallbackses.Remove(callbacks);
	}

	public void AddLocalIndexChangedCallback(ILocalIndexChangedCallbacks callbacks)
	{
		m_LocalIndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveLocalIndexChangedCallback(ILocalIndexChangedCallbacks callbacks)
	{
		m_LocalIndexChangedCallbackses.Remove(callbacks);
	}

	public void AddCharacterStatChangeCallback(ICharacterStateChangeCallbacks callbacks)
	{
		m_CharacterStateChangeCallbackses.Add(callbacks);
	}

	public void RemoveCharacterStatChangeCallback(ICharacterStateChangeCallbacks callbacks)
	{
		m_CharacterStateChangeCallbackses.Remove(callbacks);
	}

	public void AddPlayerCallbacks(ICharacterHealthCallbacks callbacks)
	{
		m_CharacterHealthCallbackses.Add(callbacks);
	}

	public void RemovePlayerCallback(ICharacterHealthCallbacks callbacks)
	{
		m_CharacterHealthCallbackses.Remove(callbacks);
	}

	public void AddHealthForDisplayChangedCallbacks(IHealthForDisplayChangedCallbacks callbacks)
	{
		m_HealthForDisplayChangedCallbackses.Add(callbacks);
	}

	public void RemoveHealthForDisplayChangedCallback(IHealthForDisplayChangedCallbacks callbacks)
	{
		m_HealthForDisplayChangedCallbackses.Remove(callbacks);
	}

	public void AddPowerForDisplayChangedCallback(IPowerForDisplayChangedCallbacks callbacks)
	{
		m_PowerForDisplayChangedCallbackses.Add(callbacks);
	}

	public void RemovePowerForDisplayChangedCallback(IPowerForDisplayChangedCallbacks callbacks)
	{
		m_PowerForDisplayChangedCallbackses.Remove(callbacks);
	}

	public void AddPowerExhaustionChangedCallback(IPowerExhaustionChangedCallback callback)
	{
		m_PowerExhaustionChangedCallbacks.Add(callback);
	}

	public void RemovePowerExhaustionChangedCallback(IPowerExhaustionChangedCallback callback)
	{
		m_PowerExhaustionChangedCallbacks.Remove(callback);
	}

	public void AddDizzyForDisplayChangedCallback(IDizzyForDisplayChangedCallbacks callbacks)
	{
		m_DizzyForDisplayChangedCallbackses.Add(callbacks);
	}

	public void RemoveDizzyForDisplayChangedCallback(IDizzyForDisplayChangedCallbacks callbacks)
	{
		m_DizzyForDisplayChangedCallbackses.Remove(callbacks);
	}

	public void AddMaxPowerMultiByDrinkChangedCallback(IMaxPowerMultiByDrinkChangedCallback callback)
	{
		m_MaxPowerMultiByDrinkChangedCallbacks.Add(callback);
	}

	public void RemoveMaxPowerMultiByDrinkChangedCallback(IMaxPowerMultiByDrinkChangedCallback callback)
	{
		m_MaxPowerMultiByDrinkChangedCallbacks.Remove(callback);
	}

	public void AddCameraShakeCallback(ICameraShakeCallback callback)
	{
		m_CameraShakeCallbacks.Add(callback);
	}

	public void RemoveCameraShakeCallback(ICameraShakeCallback callback)
	{
		m_CameraShakeCallbacks.Remove(callback);
	}

	public void AddSpawnEffectCallback(IOnSpawnEffectCallback callback)
	{
		m_SpawnEffectCallbacks.Add(callback);
	}

	public void RemoveSpawnEffectCallback(IOnSpawnEffectCallback callback)
	{
		m_SpawnEffectCallbacks.Remove(callback);
	}

	public void AddIsInMainLobbyChangedCallback(IIsInMainLobbyChangedCallbacks callbacks)
	{
		m_IsInMainLobbyChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsInMainLobbyChangedCallback(IIsInMainLobbyChangedCallbacks callbacks)
	{
		m_IsInMainLobbyChangedCallbackses.Remove(callbacks);
	}

	public void AddGamerInfoAssignedCallback(IGamerInfoAssignedCallbacks callbacks)
	{
		m_GamerInfoAssignedCallbackses.Add(callbacks);
	}

	public void RemoveGamerInfoAssignedCallback(IGamerInfoAssignedCallbacks callbacks)
	{
		m_GamerInfoAssignedCallbackses.Remove(callbacks);
	}

	public void AddAboutToDestroyCallback(IAboutToDestroyCallbacks callbacks)
	{
		m_AboutToDestroyCallbackses.Add(callbacks);
	}

	public void RemoveAboutToDestroyCallback(IAboutToDestroyCallbacks callbacks)
	{
		m_AboutToDestroyCallbackses.Remove(callbacks);
	}

	public void AddSkinSourceChangedCallback(ISkinSourceChangedCallback callback)
	{
		m_SkinSourceChangedCallbacks.Add(callback);
	}

	public void RemoveSkinSourceChangedCallback(ISkinSourceChangedCallback callback)
	{
		m_SkinSourceChangedCallbacks.Remove(callback);
	}

	public void AddIsOwnWeaponChangedCallback(IIsOwnWeaponChangedCallback callback)
	{
		m_IsOwnWeaponChangedCallbacks.Add(callback);
	}

	public void RemoveIsOwnWeaponChangedCallback(IIsOwnWeaponChangedCallback callback)
	{
		m_IsOwnWeaponChangedCallbacks.Remove(callback);
	}

	public void AddBuffMaskChangedCallback(IBuffMaskChangedCallback callback)
	{
		m_BuffMaskChangedCallbacks.Add(callback);
	}

	public void RemoveBuffMaskChangedCallback(IBuffMaskChangedCallback callback)
	{
		m_BuffMaskChangedCallbacks.Remove(callback);
	}

	public void AddEyeStateChangedCallback(IEyeStateChangedCallback callback)
	{
		m_EyeStateChangedCallbacks.Add(callback);
	}

	public void RemoveEyeStateChangedCallback(IEyeStateChangedCallback callback)
	{
		m_EyeStateChangedCallbacks.Remove(callback);
	}

	public void SetPower(float power)
	{
		characterStates.SetCurrentPower(power);
	}

	public float GetPower()
	{
		return characterStates.Power;
	}

	private void Reset()
	{
		physicCharacterController = GetComponent<PhysicCharacterController>();
		characterStates = GetComponent<CharacterStates>();
		skinController = GetComponent<SkinController>();
		kdaForPlayer = GetComponent<KdaForPlayer>();
		hitWaterSprayEffect = GetComponent<HitWaterSprayEffect>();
		characterSoundManager = GetComponent<CharacterSoundManager>();
		rigidbodyHeadTransform = base.transform.Find("GreenHead");
		rigidbodyChestTransform = base.transform.Find("GreenChest");
		rigidbodyWaistTransform = base.transform.Find("GreenWaist");
		rigidbodyHipTransform = base.transform.Find("GreenHip");
		rigidbodyLegL1Transform = base.transform.Find("GreenLegL1");
		rigidbodyLegL2Transform = base.transform.Find("GreenLegL2");
		rigidbodyLegR1Transform = base.transform.Find("GreenLegR1");
		rigidbodyLegR2Transform = base.transform.Find("GreenLegR2");
		rigidbodyUpperArmLTransform = base.transform.Find("GreenUpperArmL");
		rigidbodyUpperArmRTransform = base.transform.Find("GreenUpperArmR");
		rigidbodyForeArmLTransform = base.transform.Find("GreenForeArmL");
		rigidbodyForeArmRTransform = base.transform.Find("GreenForeArmR");
		rigidbodyFistLTransform = base.transform.Find("GreenFistL");
		rigidbodyFistRTransform = base.transform.Find("GreenFistR");
		Transform transform = base.transform.Find("SkeletonRoot");
		skeletonHip = transform.Find("Body_hip");
		skeletonChest01 = skeletonHip.Find("Body_Chest_01");
		skeletonWaist02 = skeletonHip.Find("Body_Waist_02");
		skeletonLThigh = skeletonHip.Find("Body_L_Thigh");
		skeletonLCalf01 = skeletonHip.Find("Body_Calf_L_01");
		skeletonRThigh = skeletonHip.Find("Body_R_Thigh");
		skeletonRCalf01 = skeletonHip.Find("Body_Calf_R_01");
		skeletonHead01 = skeletonChest01.Find("Body_Head_01");
		skeletonLArm = skeletonChest01.Find("Body_L_Arm");
		skeletonRArm = skeletonChest01.Find("Body_R_Arm");
		skeletonUpperArmL01 = skeletonLArm.Find("Body_UpperArm_L_01");
		skeletonForeArmL01 = skeletonLArm.Find("Body_ForeArm_L_01");
		skeletonUpperArmR01 = skeletonRArm.Find("Body_UpperArm_R_01");
		skeletonForeArmR01 = skeletonRArm.Find("Body_ForeArm_R_01");
		hipRigidbody = rigidbodyHipTransform.GetComponent<Rigidbody>();
		chestRigidbody = rigidbodyChestTransform.GetComponent<Rigidbody>();
	}

	protected override void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.trainAgentType == StaticGameInfo.TrainAgentType.Unknown)
		{
			GameObject gameObject = new GameObject("AiMainFacde");
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			aiFacade = gameObject.AddComponent<AiMainFacade>();
			aiFacade.CtrlType = m_AiCtrlType;
			aiFacade.RegisterCharacterIndexChange(ref m_OnCharacterIndexChanged, ref m_OnCharacterTeamIndexChanged);
		}
		InitializeInputCache();
		base.Awake();
		localId = 0;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<CharacterReplayHelper>();
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddNewPlayer(this);
		}
		skinController.AddSkinChangedCallback(this);
	}

	private void Start()
	{
		physicCharacterController.AddWeaponGrabbedChangedCallback(this);
		physicCharacterController.AddHitSomeoneCallBack(this);
		physicCharacterController.AddGrabSomeoneCallback(this);
		physicCharacterController.AddBothHandsReleaseCharacterCallback(this);
		characterStates.AddCharacterHealthChangedCallback(this);
		characterStates.AddCharacterDizzyChangedCallback(this);
		characterStates.AddCharacterPowerChangedCallback(this);
		characterStates.AddIsConsciousChangedCallback(this);
		skinController.AddSkinChangedCallback(this);
		base.gameObject.AddComponent<EyeStateController>();
		base.gameObject.AddComponent<BuffController>();
	}

	protected override void FixedUpdate()
	{
		Profiler.BeginSample("Input Player");
		if (clientId != "AiClientId")
		{
			base.FixedUpdate();
		}
		Profiler.EndSample();
		Profiler.BeginSample("Get Input Data");
		if (isInputEnable)
		{
			GetInputData();
		}
		Profiler.EndSample();
		Profiler.BeginSample("Send Input");
		if (localManipulateCharacterEnabled)
		{
			ManipulateCharacter();
		}
		ChangeSkinByInput();
		Profiler.EndSample();
		if (maxPowerMultiByDrinkDuration > 0f)
		{
			maxPowerMultiByDrinkDuration = Mathf.Max(0f, maxPowerMultiByDrinkDuration - Time.fixedDeltaTime);
		}
		if (powerConsumptionSpeedMultiByDrinkDuration > 0f)
		{
			powerConsumptionSpeedMultiByDrinkDuration = Mathf.Max(0f, powerConsumptionSpeedMultiByDrinkDuration - Time.fixedDeltaTime);
		}
		if (powerRegenSpeedMultiByDrinkDuration > 0f)
		{
			powerRegenSpeedMultiByDrinkDuration = Mathf.Max(0f, powerRegenSpeedMultiByDrinkDuration - Time.fixedDeltaTime);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (kdaForPlayer != null)
		{
			kdaForPlayer.UpdateLogic();
		}
		if (isApplyDebugKillNumber)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(teamIndex, debugKillNumber);
			isApplyDebugKillNumber = false;
		}
		if (index > 0 && this.gamerInfo == null)
		{
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				if (gamerInfo.index == index)
				{
					this.gamerInfo = gamerInfo;
					break;
				}
			}
		}
		if (isSelfControlled && replayEnabledTime == 0f && SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing && readyToPlay)
		{
			replayEnabledTime = Time.realtimeSinceStartup + (float)GlobalVariables.kReplayTime;
		}
		if ((float)healthForDisplay > 0f)
		{
			deathTimer = 0f;
		}
		else
		{
			deathTimer += Time.unscaledDeltaTime;
		}
		if (autoGenerateSkin && skinController != null && string.IsNullOrEmpty(skinController.GetCurrentSkinName()))
		{
			if (this.gamerInfo != null && !string.IsNullOrEmpty(this.gamerInfo.skinName))
			{
				string skinName = this.gamerInfo.skinName;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
				{
					string[] array = skinName.Split('-');
					if (array.Length == 3)
					{
						string skinName2 = array[0];
						int colorIndex = int.Parse(array[2]);
						if (array[1] == "Solo")
						{
							ChangeSoloSkin(skinName2, colorIndex);
						}
					}
				}
				else if (teamIndex != 0)
				{
					string[] array2 = skinName.Split('-');
					if (array2.Length == 3)
					{
						string skinName3 = array2[0];
						ChangeTeamSkin(skinName3, teamIndex, 0);
					}
				}
			}
			else
			{
				string nextUnusedSkinNameAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetNextUnusedSkinNameAll();
				ChangeSkinBySkinName(nextUnusedSkinNameAll);
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			if (readyToPlay && !physicCharacterController.IsAirBorne && m_IsAirBorneLastFrame && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.TeleportCharacters)
			{
				SingletonMonoBehaviour<ReplayManager>.singleton.MarkReplayStartPoint();
				SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState = GameStateManager.GameState.Ongoing;
				SingletonMonoBehaviour<GameStateManager>.singleton.StartRound();
			}
			m_IsAirBorneLastFrame = physicCharacterController.IsAirBorne;
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState > GameStateManager.GameState.TeleportCharacters)
			{
				if (!physicCharacterController.IsAirBorne && GetIsInvincibleAfterResetPosition())
				{
					m_OnGroundTimer += Time.deltaTime;
					if (m_OnGroundTimer > 0.5f)
					{
						SetInvincible(InvincibleState.InvincibleAfterResetPosition, isInvincible: false);
						SetNegateStun(NegateStunState.NegateStunWhenTeleport, isNegateStun: false);
						if (!isInputEnable && (float)healthForDisplay > 0f)
						{
							EnableInput();
						}
					}
				}
				else
				{
					m_OnGroundTimer = 0f;
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.G) && KMInput.GetKey(KeyCode.LeftControl))
		{
			Debug.Log(base.gameObject.name + " IsAirBorne is" + physicCharacterController.IsAirBorne);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		gamerInfo = null;
		m_ReadyToPlayChangedCallbackses.Clear();
		m_IsInGameChangedCallbacks.Clear();
		m_LocalIdChangeCallbackses.Clear();
		m_LocalIndexChangedCallbackses.Clear();
		m_CharacterStateChangeCallbackses.Clear();
		m_KillNumberChangedCallbackses.Clear();
		m_DeathNumberChangedCallbacks.Clear();
		m_CharacterHealthCallbackses.Clear();
		m_HealthForDisplayChangedCallbackses.Clear();
		m_CameraShakeCallbacks.Clear();
		m_IsInMainLobbyChangedCallbackses.Clear();
		m_CharacterTeamIndexChangedCallbackses.Clear();
		m_ScoreChangedCallbacks.Clear();
		m_AboutToDestroyCallbackses.Clear();
		m_MaxPowerMultiByDrinkChangedCallbacks.Clear();
		m_SkinSourceChangedCallbacks.Clear();
		m_DizzyStateChangedCallbacks.Clear();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemovePlayer(this);
		}
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveWeaponGrabbedChangedCallback(this);
			physicCharacterController.RemoveHitSomeoneCallBack(this);
			physicCharacterController.RemoveGrabSomeoneCallback(this);
			physicCharacterController.RemoveBothHandsReleaseCharacterCallback(this);
		}
		if (skinController != null)
		{
			skinController.RemoveSkinChangedCallback(this);
		}
		if (characterStates != null)
		{
			characterStates.RemoveIsConsciousChangedCallback(this);
		}
	}

	private bool ChangeSoloSkinByColorIndex(int colorIndex)
	{
		string currentSkinName = skinController.GetCurrentSkinName();
		return ChangeSoloSkin(currentSkinName, colorIndex);
	}

	private bool ChangeTeamSkinByColorIndex(int colorIndex)
	{
		string currentSkinName = skinController.GetCurrentSkinName();
		return ChangeTeamSkin(currentSkinName, colorIndex);
	}

	public void ChangeSkinBySkinName(string skinName)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			int recommendSkinColorSoloAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloAll(skinName);
			ChangeSoloSkin(skinName, recommendSkinColorSoloAll);
		}
		else
		{
			ChangeTeamSkin(skinName, 0);
		}
	}

	public bool ChangeSoloSkinBySkinIndex(int skinIndex)
	{
		SkinData skinDataByIndex = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByIndex(skinIndex);
		if (skinDataByIndex != null)
		{
			int currentSkinColor = skinController.GetCurrentSkinColor();
			return ChangeSoloSkin(skinDataByIndex.name, currentSkinColor);
		}
		return false;
	}

	public bool ChangeSoloSkin(string skinName, int colorIndex)
	{
		Debug.LogFormat("[MainController] ChangeSoloSkin skinName:{0}, colorIndex:{1}", skinName, colorIndex);
		return skinController.ChangeSoloSkin(skinName, colorIndex);
	}

	public bool ChangeTeamSkin(string skinName, int colorIndex)
	{
		Debug.LogFormat("[MainController] ChangeTeamSkin skinName:{0}, colorIndex:{1}", skinName, colorIndex);
		return skinController.ChangeTeamSkin(skinName, teamIndex, colorIndex);
	}

	public bool ChangeTeamSkin(string skinName, int _teamIndex, int colorIndex)
	{
		Debug.LogFormat("[MainController] ChangeTeamSkin skinName:{0}, teamIndex:{1}, colorIndex:{2}", skinName, _teamIndex, colorIndex);
		return skinController.ChangeTeamSkin(skinName, _teamIndex, colorIndex);
	}

	public void Show()
	{
		skinController.Show();
	}

	public void Hide()
	{
		skinController.Hide();
	}

	public SkinColorData GetCurrentSkinColorData()
	{
		if (skinController != null)
		{
			return skinController.currentSkinColorData;
		}
		return null;
	}

	public string GetSkinColorName()
	{
		if (skinController != null)
		{
			return skinController.currentSkinColorData.skinColorName;
		}
		return string.Empty;
	}

	public string GetSkinName()
	{
		if (skinController != null)
		{
			return skinController.currentSkinColorData.skinName;
		}
		return string.Empty;
	}

	public Sprite GetPortarit()
	{
		if (skinController != null)
		{
			return skinController.currentSkinColorData.sprite;
		}
		return null;
	}

	public void ChangeToPrevColorNewVersion()
	{
		if (!(skinController != null))
		{
			return;
		}
		string text = string.Empty;
		int currentColorIndex = 0;
		SkinColorData currentSkinColorData = GetCurrentSkinColorData();
		if (currentSkinColorData != null)
		{
			text = currentSkinColorData.skinName;
			currentColorIndex = currentSkinColorData.colorIndex;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.CountingDown5)
			{
				int prevRecommendSkinColorPerson = SingletonMonoBehaviour<CharacterListManager>.singleton.GetPrevRecommendSkinColorPerson(text, currentColorIndex, isSolo: true, 0);
				MainController aiWithSkinNameColor = SingletonMonoBehaviour<CharacterListManager>.singleton.GetAiWithSkinNameColor(text, prevRecommendSkinColorPerson);
				if (aiWithSkinNameColor != null)
				{
					int recommendSkinColorSoloAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloAll(text);
					aiWithSkinNameColor.ChangeSoloSkin(text, recommendSkinColorSoloAll);
				}
				ChangeSoloSkinByColorIndex(prevRecommendSkinColorPerson);
			}
			else
			{
				int prevRecommendSkinColorAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetPrevRecommendSkinColorAll(text, currentColorIndex, isSolo: true, 0);
				ChangeSoloSkinByColorIndex(prevRecommendSkinColorAll);
			}
		}
		else
		{
			int prevRecommendSkinColorAll2 = SingletonMonoBehaviour<CharacterListManager>.singleton.GetPrevRecommendSkinColorAll(text, currentColorIndex, isSolo: false, teamIndex);
			ChangeTeamSkinByColorIndex(prevRecommendSkinColorAll2);
		}
	}

	public void ChangeToNextColorNewVersion()
	{
		if (!(skinController != null))
		{
			return;
		}
		string text = string.Empty;
		int currentColorIndex = 0;
		SkinColorData currentSkinColorData = GetCurrentSkinColorData();
		if (currentSkinColorData != null)
		{
			text = currentSkinColorData.skinName;
			currentColorIndex = currentSkinColorData.colorIndex;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.CountingDown5)
			{
				int nextRecommendSkinColorPerson = SingletonMonoBehaviour<CharacterListManager>.singleton.GetNextRecommendSkinColorPerson(text, currentColorIndex, isSolo: true, 0);
				MainController aiWithSkinNameColor = SingletonMonoBehaviour<CharacterListManager>.singleton.GetAiWithSkinNameColor(text, nextRecommendSkinColorPerson);
				if (aiWithSkinNameColor != null)
				{
					int recommendSkinColorSoloAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloAll(text);
					aiWithSkinNameColor.ChangeSoloSkin(text, recommendSkinColorSoloAll);
				}
				ChangeSoloSkinByColorIndex(nextRecommendSkinColorPerson);
			}
			else
			{
				int nextRecommendSkinColorAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetNextRecommendSkinColorAll(text, currentColorIndex, isSolo: true, 0);
				ChangeSoloSkinByColorIndex(nextRecommendSkinColorAll);
			}
		}
		else
		{
			int nextRecommendSkinColorAll2 = SingletonMonoBehaviour<CharacterListManager>.singleton.GetNextRecommendSkinColorAll(text, currentColorIndex, isSolo: false, teamIndex);
			ChangeTeamSkinByColorIndex(nextRecommendSkinColorAll2);
		}
	}

	public void EnableInput()
	{
		isInputEnable = true;
	}

	public void DisableInput()
	{
		isInputEnable = false;
	}

	public void ResetPosition(Vector3 newPos)
	{
		Debug.LogFormat("[MainController] ResetPosition newPos:{0}, this:{1}", newPos, this);
		SetInvincible(InvincibleState.InvincibleAfterResetPosition, isInvincible: true);
		if (physicCharacterController != null)
		{
			physicCharacterController.SetCharacterPosition(newPos);
		}
	}

	public void ComeBackToLife()
	{
		killedBy = KilledBy.Unknown;
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveAllProjectileOnThisCharacter();
			physicCharacterController.MakeCharacterComeBackToLife();
		}
	}

	public void DoDamage(float damage)
	{
	}

	public void InstantKill()
	{
		if (characterStates.Health > 0f)
		{
		}
		physicCharacterController.MakeCharacterDead();
	}

	public void ChangeDizzyBy(float delta)
	{
		characterStates.ChangeDizzyBy(delta);
	}

	public void InstantKnockOut()
	{
		float num = (float)dizzyForDisplay / 10f;
		float delta = -3f - num;
		characterStates.ChangeDizzyBy(delta);
	}

	public void InstantKillByHarvester()
	{
		killedBy = KilledBy.Harvester;
		physicCharacterController.MakeCharacterDead();
		SetDizzyForKillByScene();
	}

	public void SetDizzyForKillByScene()
	{
		characterStates.ChangeDizzyBy(-10f);
	}

	public void SetHealthRecoverSpeed(float healthRecoverSpeed)
	{
		characterStates.HealthRecoverSpeed = healthRecoverSpeed;
	}

	private void UpdateMaxPower()
	{
		SetMaxPower(maxPowerMultiByGameSetting * maxPowerMultiByDrink * maxPowerMultiByMechanics);
	}

	private void SetMaxPower(float power)
	{
		characterStates.MaxPower = power;
	}

	private void UpdatePowerConsumptionSpeed()
	{
		SetPowerConsumptionSpeed(PowerConsumptionSpeedMultiByGameSetting * PowerConsumptionSpeedMultiByDrink * PowerConsumptionSpeedMultiByEnvir);
	}

	private void SetPowerConsumptionSpeed(float speed)
	{
		if (characterStates.AntiPowerLose != speed)
		{
			Debug.LogFormat("[MainController] SetPowerConsumptionSpeed speed:{0} for mainController:{1}", speed, this);
			characterStates.AntiPowerLose = speed;
		}
	}

	public void ChangeHealthBy(float delta)
	{
		characterStates.ChangeHealth(delta);
	}

	public void SetBalance(float balance)
	{
		characterStates.SetBalanceValue(balance);
	}

	public void SetMaxHealth(float health)
	{
		characterStates.MaxHealth = health;
	}

	public float GetMaxHealth()
	{
		return characterStates.MaxHealth;
	}

	public void SetDizzyRecoverSpeed(float recoverSpeed)
	{
		characterStates.DizzyRocoverSpeed = recoverSpeed;
	}

	public void ForceUnfrozen()
	{
		if (characterStates != null)
		{
			characterStates.IsFrozen = false;
		}
	}

	public void SetInvincible(InvincibleState type, bool isInvincible)
	{
		if (isInvincible)
		{
			invincibleState |= type;
		}
		else
		{
			invincibleState &= ~type;
		}
	}

	public void SetNegateStun(NegateStunState type, bool isNegateStun)
	{
		if (isNegateStun)
		{
			negateStunState |= type;
		}
		else
		{
			negateStunState &= ~type;
		}
	}

	public bool GetIsInvincibleAfterResetPosition()
	{
		return (invincibleState & InvincibleState.InvincibleAfterResetPosition) > InvincibleState.Vincible;
	}

	public bool GetIsCharacterDead()
	{
		return healthForDisplay <= 0;
	}

	public void InvokeCharacterDeadCallbacks(bool isDead)
	{
		if (isDead)
		{
			Debug.LogFormat("[MainController] Character dead:{0}", this);
			{
				foreach (ICharacterHealthCallbacks characterHealthCallbackse in m_CharacterHealthCallbackses)
				{
					characterHealthCallbackse.OnPlayerDead(this);
				}
				return;
			}
		}
		Debug.LogFormat("[MainController] Character revived:{0}", this);
		killerIndex = 0;
		foreach (ICharacterHealthCallbacks characterHealthCallbackse2 in m_CharacterHealthCallbackses)
		{
			characterHealthCallbackse2.OnPlayerRevived(this);
		}
	}

	public void ForceSkinPositionAndRotation(Vector3 position, Quaternion rotation)
	{
		skinController.ForcePositionAndRotation(position, rotation);
	}

	public void ResetSkinPositionAndRotation()
	{
		skinController.ResetSkinPositionAndRotation();
	}

	public void ResetCharacterPose(Vector3 forward, Vector3 up)
	{
		if (physicCharacterController != null)
		{
			physicCharacterController.ResetCharacterPose(forward, up);
		}
	}

	public void CharacterDropWeapon()
	{
		physicCharacterController.CharacterDropWeapon();
	}

	public void ForceUngrabAll()
	{
		physicCharacterController.ForceToUngrab();
		physicCharacterController.CharacterDropWeapon();
	}

	private void SetAiDiffculty()
	{
		if (gamerInfo == null || aiFacade == null)
		{
			Debug.LogErrorFormat("[MainController] SetAiDiffculty gamerInfo or aiFacade is null.");
			return;
		}
		Debug.LogFormat("[MainController] SetAiDiffculty:{0}", gamerInfo.aiDifficulty);
		switch (gamerInfo.aiDifficulty)
		{
		case GlobalVariables.AiDifficulty.Easy:
			aiFacade.AiDifficulty = Difficulty.Easy;
			break;
		case GlobalVariables.AiDifficulty.Normal:
			aiFacade.AiDifficulty = Difficulty.Normal;
			break;
		case GlobalVariables.AiDifficulty.Hard:
			aiFacade.AiDifficulty = Difficulty.Hard;
			break;
		default:
			aiFacade.AiDifficulty = Difficulty.Normal;
			break;
		}
	}

	public void ResetInputCache(int cacheNum)
	{
		m_Sl = cacheNum;
		m_MoveXs = new float[cacheNum + 1];
		m_MoveYs = new float[cacheNum + 1];
		m_Jumps = new bool[cacheNum + 1];
		m_Punches = new bool[cacheNum + 1];
		m_Headbutts = new bool[cacheNum + 1];
		m_Kicks = new bool[cacheNum + 1];
		m_Runs = new bool[cacheNum + 1];
		m_Grabs = new bool[cacheNum + 1];
		m_MouseActions = new bool[cacheNum + 1];
	}

	private void InitializeInputCache()
	{
		m_MoveXs = new float[m_Sl + 1];
		m_MoveYs = new float[m_Sl + 1];
		m_Jumps = new bool[m_Sl + 1];
		m_Punches = new bool[m_Sl + 1];
		m_Headbutts = new bool[m_Sl + 1];
		m_Kicks = new bool[m_Sl + 1];
		m_Runs = new bool[m_Sl + 1];
		m_Grabs = new bool[m_Sl + 1];
		m_MouseActions = new bool[m_Sl + 1];
	}

	private void CacheInputAndRead(Vector3 _localXDir, Vector3 _localYDir)
	{
		if (m_IndexToWriteInput < m_Sl)
		{
			m_IndexToWriteInput++;
		}
		else
		{
			m_IndexToWriteInput = 0;
		}
		Vector2 moveValue = base.player.GetMoveValue();
		m_MoveXs[m_IndexToWriteInput] = (moveValue.x * _localXDir).x + (moveValue.y * _localYDir).x;
		m_MoveYs[m_IndexToWriteInput] = (moveValue.x * _localXDir).z + (moveValue.y * _localYDir).z;
		m_Jumps[m_IndexToWriteInput] = base.player.GetButton(2);
		m_Punches[m_IndexToWriteInput] = base.player.GetButton(3);
		m_Headbutts[m_IndexToWriteInput] = base.player.GetButton(4);
		m_Kicks[m_IndexToWriteInput] = base.player.GetButton(5);
		m_Runs[m_IndexToWriteInput] = base.player.GetButton(6);
		m_Grabs[m_IndexToWriteInput] = base.player.GetButton(9);
		m_MouseActions[m_IndexToWriteInput] = base.player.GetButton(73);
		if (isInputEnable && isConscious && isInGame && simulateHeadMove != null && isLocalInputEnable && SingletonMonoBehaviour<GameStateManager>.singleton != null && !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && Math.Pow(m_MoveXs[m_IndexToWriteInput], 2.0) + Math.Pow(m_MoveYs[m_IndexToWriteInput], 2.0) > 0.1 && "AiClientId" != clientId)
		{
			simulateHeadMove.moveX = m_MoveXs[m_IndexToWriteInput];
			simulateHeadMove.moveY = m_MoveYs[m_IndexToWriteInput];
			simulateHeadMove.jump = m_Jumps[m_IndexToWriteInput];
		}
		if (m_IndexToWriteInput == m_Sl)
		{
			m_IndexToReadInput = 0;
		}
		else
		{
			m_IndexToReadInput = m_IndexToWriteInput + 1;
		}
		inputData.moveX = m_MoveXs[m_IndexToReadInput];
		inputData.moveY = m_MoveYs[m_IndexToReadInput];
		inputData.jump = m_Jumps[m_IndexToReadInput];
		inputData.punch = m_Punches[m_IndexToReadInput];
		inputData.grab = m_Grabs[m_IndexToReadInput];
		inputData.headbutt = m_Headbutts[m_IndexToReadInput];
		inputData.kick = m_Kicks[m_IndexToReadInput];
		inputData.run = m_Runs[m_IndexToReadInput];
		inputData.mouseAction = m_MouseActions[m_IndexToReadInput];
	}

	private void ResetArray<T>(T[] array)
	{
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = default(T);
		}
	}

	private void ResetInputCache()
	{
		ResetArray(m_MoveXs);
		ResetArray(m_MoveYs);
		ResetArray(m_Jumps);
		ResetArray(m_Punches);
		ResetArray(m_Headbutts);
		ResetArray(m_Kicks);
		ResetArray(m_Runs);
		ResetArray(m_Grabs);
		ResetArray(m_MouseActions);
	}

	public void GetInputData()
	{
		if (isSelfControlled && isLocalInputEnable && !(SingletonMonoBehaviour<CameraManager>.singleton == null) && !(SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera == null) && !("AiClientId" == clientId))
		{
			m_LocalXDir = Vector3.ProjectOnPlane(SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera.transform.right, Vector3.up).normalized;
			m_LocalYDir = Vector3.ProjectOnPlane(SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera.transform.forward, Vector3.up).normalized;
			if (!isLatencyOn)
			{
				Vector2 moveValue = base.player.GetMoveValue();
				TouchGamepad.TouchState touch = TouchGamepad.GetState();
				moveValue.x += touch.moveX;
				moveValue.y += touch.moveY;
				inputData.moveX = (moveValue.x * m_LocalXDir).x + (moveValue.y * m_LocalYDir).x;
				inputData.moveY = (moveValue.x * m_LocalXDir).z + (moveValue.y * m_LocalYDir).z;
				inputData.moveX = Mathf.Clamp(inputData.moveX, -1f, 1f);
				inputData.moveY = Mathf.Clamp(inputData.moveY, -1f, 1f);
				inputData.jump = base.player.GetButton(2) || touch.jump;
				inputData.punch = base.player.GetButton(3) || touch.punch;
				inputData.grab = base.player.GetButton(9) || touch.grab;
				inputData.headbutt = base.player.GetButton(4) || touch.headbutt;
				inputData.kick = base.player.GetButton(5) || touch.kick;
				inputData.run = base.player.GetButton(6) || touch.run;
				inputData.mouseAction = base.player.GetButton(73) || touch.mouseAction;
			}
			else
			{
				CacheInputAndRead(m_LocalXDir, m_LocalYDir);
			}
			Vector2 lobbySelectValue = base.player.GetLobbySelectValue();
			inputData.lobbyX = lobbySelectValue.x;
			inputData.lobbyY = lobbySelectValue.y;
		}
	}

	public InputValueType GetInputValueType(float moveX, float moveY)
	{
		float num = 0.1f;
		float num2 = 0.4f;
		InputValueType result = InputValueType.Invalid;
		float num3 = Mathf.Abs(moveX);
		float num4 = Mathf.Abs(moveY);
		if (num3 > num2)
		{
			if (!m_IsInputConsumed)
			{
				m_IsInputConsumed = true;
				result = ((moveX > 0f) ? InputValueType.PositiveHorizontal : InputValueType.NegativeHorizontal);
			}
		}
		else if (num4 > num2)
		{
			if (!m_IsInputConsumed)
			{
				m_IsInputConsumed = true;
				result = ((!(moveY > 0f)) ? InputValueType.NegativeVertical : InputValueType.PositiveVertical);
			}
		}
		else if (num3 < num && num3 < num)
		{
			m_IsInputConsumed = false;
		}
		return result;
	}

	private void SendInputToPhysicCharacterController()
	{
		if ((!(aiFacade != null) || !aiFacade.aiCtrl) && !isTrainingAgent)
		{
			if (base.player != null)
			{
				base.player.ConvertMouseAction(inputData);
			}
			physicCharacterController.MoveX = inputData.moveX;
			physicCharacterController.MoveY = inputData.moveY;
			physicCharacterController.Jump = inputData.jump;
			physicCharacterController.Punch = inputData.punch;
			physicCharacterController.Grab = inputData.grab;
			physicCharacterController.Headbutt = inputData.headbutt;
			physicCharacterController.Kick = inputData.kick;
			physicCharacterController.Run = inputData.run;
		}
	}

	public bool IsConsciousAndDoingSthInAir()
	{
		return physicCharacterController.CBasicState == PhysicCharacterController.CharacterBasicState.Normal && (physicCharacterController.MoveX != 0f || physicCharacterController.MoveY != 0f || physicCharacterController.Punch || physicCharacterController.Headbutt || physicCharacterController.Kick);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[playerName:{0}", playerName);
		stringBuilder.AppendFormat(", InstanceID:{0}", GetInstanceID());
		stringBuilder.AppendFormat(", index:{0}", index);
		stringBuilder.AppendFormat(", clientId:{0}", clientId);
		stringBuilder.AppendFormat(", localId:{0}", localId);
		stringBuilder.AppendFormat(", teamIndex:{0}", teamIndex);
		return stringBuilder.ToString();
	}

	private void UpdatePowerRegenSpeed()
	{
		SetPowerRegenSpeed(PowerRegenSpeedMultiByGameSetting * PowerRegenSpeedMultiByDrink * PowerRegenSpeedMultiByEnvir);
	}

	private void SetPowerRegenSpeed(float value)
	{
		characterStates.PowerRecoverSpeed = value;
	}

	public void ForceCharacterGrabbingMeToUngrab()
	{
		physicCharacterController.ForceCharacterGrabbingMeToUngrab();
	}

	public void RemoveAllProjectileOnThisCharacter()
	{
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveAllProjectileOnThisCharacter();
		}
	}

	public SkinData GetPrevValidSkinData()
	{
		string skinName = GetSkinName();
		int num = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinIndex(skinName);
		SkinData skinDataByIndex;
		do
		{
			num--;
			if (num < 0)
			{
				num = AutoCreateSingleton<SkinLoadManager>.singleton.totalSkinCount - 1;
			}
			skinDataByIndex = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByIndex(num);
		}
		while (skinDataByIndex.getWay != 0 && !AutoCreateSingleton<ItemManager>.singleton.OwnItem(skinDataByIndex.shortCode));
		return skinDataByIndex;
	}

	public SkinData GetNextValidSkinData()
	{
		string skinName = GetSkinName();
		int num = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinIndex(skinName);
		SkinData skinDataByIndex;
		do
		{
			num++;
			if (num >= AutoCreateSingleton<SkinLoadManager>.singleton.totalSkinCount)
			{
				num = 0;
			}
			skinDataByIndex = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByIndex(num);
		}
		while (skinDataByIndex.getWay != 0 && !AutoCreateSingleton<ItemManager>.singleton.OwnItem(skinDataByIndex.shortCode));
		return skinDataByIndex;
	}

	public void AddKillSomeoneCallback(PhysicCharacterController.IKillSomeoneCallback killSomeoneCallback)
	{
		if (physicCharacterController != null)
		{
			physicCharacterController.AddKillSomeoneCallback(killSomeoneCallback);
		}
	}

	public void RemoveKillSomeoneCallback(PhysicCharacterController.IKillSomeoneCallback killSomeoneCallback)
	{
		if (physicCharacterController != null)
		{
			physicCharacterController.RemoveKillSomeoneCallback(killSomeoneCallback);
		}
	}

	public void ChangeSkinPerson(string skinName)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.CountingDown5)
			{
				int recommendSkinColorSoloPerson = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloPerson(skinName);
				MainController aiWithSkinNameColor = SingletonMonoBehaviour<CharacterListManager>.singleton.GetAiWithSkinNameColor(skinName, recommendSkinColorSoloPerson);
				if (aiWithSkinNameColor != null)
				{
					int recommendSkinColorSoloAll = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloAll(skinName);
					aiWithSkinNameColor.ChangeSoloSkin(skinName, recommendSkinColorSoloAll);
				}
				ChangeSoloSkin(skinName, recommendSkinColorSoloPerson);
			}
			else
			{
				int recommendSkinColorSoloAll2 = SingletonMonoBehaviour<CharacterListManager>.singleton.GetRecommendSkinColorSoloAll(skinName);
				ChangeSoloSkin(skinName, recommendSkinColorSoloAll2);
			}
		}
		else
		{
			ChangeTeamSkin(skinName, 0);
		}
	}

	public void ForceManipulateCharacter()
	{
		ManipulateCharacter();
	}

	private void ManipulateCharacter()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			bool flag = false;
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ending && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
			{
				flag = true;
			}
			else if (readyToPlay && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.WinnerGenerated && (SingletonMonoBehaviour<BaseGameController>.singleton == null || !SingletonMonoBehaviour<BaseGameController>.singleton.isWaitForGoToManipulateCharacter))
			{
				flag = true;
			}
			if (flag)
			{
				SendInputToPhysicCharacterController();
			}
		}
	}

	private void ChangeSkinByInput()
	{
		if (readyToPlay || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode || (!(SingletonMonoBehaviour<LoadingScene>.singleton == null) && SingletonMonoBehaviour<LoadingScene>.singleton.isLoading))
		{
			return;
		}
		switch (GetInputValueType(inputData.lobbyX, inputData.lobbyY))
		{
		case InputValueType.PositiveHorizontal:
		{
			SkinData nextValidSkinData = GetNextValidSkinData();
			ChangeSkinPerson(nextValidSkinData.name);
			break;
		}
		case InputValueType.NegativeHorizontal:
		{
			SkinData prevValidSkinData = GetPrevValidSkinData();
			ChangeSkinPerson(prevValidSkinData.name);
			break;
		}
		case InputValueType.PositiveVertical:
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				string cannot_change_color_in_Team_Mode2 = ScriptLocalization.Tips.Cannot_change_color_in_Team_Mode;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(cannot_change_color_in_Team_Mode2);
			}
			else
			{
				ChangeToNextColorNewVersion();
			}
			break;
		case InputValueType.NegativeVertical:
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				string cannot_change_color_in_Team_Mode = ScriptLocalization.Tips.Cannot_change_color_in_Team_Mode;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(cannot_change_color_in_Team_Mode);
			}
			else
			{
				ChangeToPrevColorNewVersion();
			}
			break;
		}
	}

	public void PlayRandomMoves(int index)
	{
		physicCharacterController.PlayRandomMovement(index);
	}

	void PhysicCharacterController.IWeaponGrabbedChangedCallback.OnWeaponGrabbedChanged(bool isWeaponGrabbed, WeaponType weaponType)
	{
		isOwnWeapon = isWeaponGrabbed;
	}

	void CharacterStates.ICharacterHealthChangedCallback.OnCharacterHealthChanged(int health)
	{
		healthForDisplay = health;
	}

	void CharacterStates.ICharacterDizzyChangedCallback.OnCharacterDizzyChanged(int dizzy)
	{
		dizzyForDisplay = dizzy;
	}

	void CharacterStates.ICharacterPowerChangedCallback.OnCharacterPowerChanged(int power)
	{
		powerForDisplay = power;
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		KdaForPlayer component = victimPcc.GetComponent<KdaForPlayer>();
		if (component != null)
		{
			component.AddNewCollider(this);
		}
	}

	void GamerInfo.IIndexChangedCallback.OnIndexChanged(GamerInfo gamerInfo)
	{
		index = gamerInfo.index;
	}

	void GamerInfo.ITeamIndexChangedCallback.OnTeamIndexChanged(GamerInfo gamerInfo)
	{
		teamIndex = gamerInfo.teamIndex;
	}

	void GamerInfo.IGamerNameChangedCallback.OnGamerNameChanged(GamerInfo gamerInfo)
	{
		playerName = gamerInfo.gamerName;
	}

	void GamerInfo.ILocalIdChangedCallback.OnLocalIdChanged(GamerInfo gamerInfo)
	{
		localId = gamerInfo.localId;
	}

	void GamerInfo.IAiCtrlTypeChangedCallback.OnAiCtrlTypeChanged(GamerInfo gamerInfo)
	{
		if (aiFacade != null)
		{
			aiFacade.CtrlType = gamerInfo.aiCtrlType;
		}
	}

	void PhysicCharacterController.IGrabSomeoneCallback.OnGrabSomeone(PhysicCharacterController physicCharacterController)
	{
	}

	void PhysicCharacterController.IBothHandsReleaseCharacterCallback.OnBothHandsReleaseCharacter(PhysicCharacterController physicCharacterController)
	{
		KdaForPlayer component = physicCharacterController.GetComponent<KdaForPlayer>();
		if (component != null)
		{
			component.AddNewCollider(this);
		}
	}

	void GamerInfo.IAiDifficultyChangedCallback.OnAiDifficultyChanged(GamerInfo gamerInfo)
	{
		SetAiDiffculty();
	}

	void GamerInfo.ILocalIndexChangedCallback.OnLocalIndexChanged(GamerInfo gamerInfo)
	{
		localIndex = gamerInfo.localIndex;
	}

	void SkinController.ISkinChangedCallbacks.OnSkinChanged(SkinController skinController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
	{
		if (gamerInfo != null)
		{
			gamerInfo.skinName = newSkinColorData.skinColorName;
		}
		foreach (ISkinChangedCallbacks skinChangedCallbackse in m_SkinChangedCallbackses)
		{
			skinChangedCallbackse.OnSkinChanged(this, oriSkinColorData, newSkinColorData);
		}
	}

	void CharacterStates.IIsConsciousChangedCallback.OnIsConsciousChanged(CharacterStates characterStates)
	{
		MainController hitter = null;
		if (!characterStates.isConscious)
		{
			List<KdaForPlayer.KillerProperty> lastCollidersGoList = kdaForPlayer.lastCollidersGoList;
			if (lastCollidersGoList.Count > 0)
			{
				hitter = lastCollidersGoList.Last().mainController;
			}
		}
		foreach (IIsConsciousChangedCallback isConsciousChangedCallback in m_IsConsciousChangedCallbacks)
		{
			isConsciousChangedCallback.OnIsConsciousChanged(this, hitter, characterStates.isConscious);
		}
	}
}
