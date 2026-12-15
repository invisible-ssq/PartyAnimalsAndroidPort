using System.Collections.Generic;
using Character;
using FMOD.Studio;
using Impact.Triggers;
using Replay;
using UnityEngine;

public class CharacterSoundManager : MonoBehaviour, MainController.IIsInGameChangedCallback, MainController.ICharacterHealthCallbacks, MainController.IIsOwnWeaponChangedCallback, BuffManager.IElectrifiedChangedCallback, BuffManager.IFrozenChangedCallback, BuffManager.IPowerUpChangedCallback, ReplayManager.IEnterReplayVideoCallbacks
{
	public class HitData
	{
		public Rigidbody rigidbody;

		public EventInstance eventInstance;

		public bool isBegin;

		public bool isPlaying;

		public HitData(EventInstance eventInstance)
		{
			this.eventInstance = eventInstance;
		}

		public void UpdateData(Rigidbody rigidbody, bool isBegin, bool isPlaying)
		{
			this.rigidbody = rigidbody;
			this.isBegin = isBegin;
			this.isPlaying = isPlaying;
		}
	}

	public enum BodyImpactType
	{
		Head,
		Body,
		Foot,
		Hand
	}

	public string electricSoundId;

	public string powerUpStartSoundId;

	public string powerUpEndSoundId;

	public string freezeSoundId;

	public string IceExplodeSoundId;

	public string dizzySoundId;

	public string dizzyForSelfSoundId;

	public string deadForSelfSoundId;

	private bool m_IsDizzy;

	private bool m_IsEnteringReplay = false;

	public const string kGround = "GROUND";

	public const string kLieDown = "LIE DOWN";

	public const string kIsCharacter = "IS CHARACTER";

	public const string kSpeed = "Speed";

	public const string kDizzyIntensity = "Dizzy";

	public const int kCharacterLayer = 8;

	private Dictionary<PARAMETER_ID, float> m_FmodParamDic = new Dictionary<PARAMETER_ID, float>();

	private Dictionary<string, float> characterParamsDicForCollision = new Dictionary<string, float>();

	private EventInstance m_HeadButtInstance;

	private EventInstance m_BodyInstance;

	private EventInstance m_LeftPunchInstance;

	private EventInstance m_RightPunchInstance;

	private EventInstance m_HeavyPunchInstance;

	private EventInstance m_LeftKickInstance;

	private EventInstance m_LeftFlyKickInstance;

	private EventInstance m_RightKickInstance;

	private EventInstance m_RightFlyKickInstance;

	private EventInstance m_RollInstance;

	private EventInstance m_DraggingInstance;

	private EventInstance m_FreezeInstance;

	private bool m_FreezeSoundSucceed;

	private EventInstance m_PowerUpStartInstance;

	private bool m_PowerUpStartSoundSucceed;

	private EventInstance m_ElectricInstance;

	private bool m_ElectricSoundSucceed;

	private PARAMETER_ID m_IsCharacterId;

	private PARAMETER_ID m_LieDownId;

	private PARAMETER_ID m_GroundId;

	private PARAMETER_ID m_Speed;

	private float m_LastPlayTime;

	private Collider[] dragCollideResult;

	private Rigidbody m_Head;

	private Rigidbody m_Chest;

	private Rigidbody m_Hip;

	private Rigidbody m_RightFist;

	private Rigidbody m_LeftFist;

	private Rigidbody m_LeftLeg;

	private Rigidbody m_RightLeg;

	private Queue<int> m_DizzyCache = new Queue<int>();

	private const int kCacheDizzyCount = 5;

	private const int kMinDizzyValue = -40;

	private const int kMaxDizzyValue = 10;

	private const int kLimitDizzyValue = -40;

	private const int kDeltaValue = 30;

	private bool m_IsJumping;

	private bool m_Jumped;

	private BuffManager m_CurrentBuffManager;

	private int m_JumpedValidTime = 0;

	private const int KJumpedValidTimes = 5;

	private const int kJumpingCheckTimes = 2;

	private const int kFixedUpdateFrameCount = 100;

	private const float KJumpHeight = 0.49f;

	public HashSet<GameObject> selfAllBodyParts = new HashSet<GameObject>();

	private const float kHitMoveSpeedThreshold = 2f;

	private const float kKickSpeedThreshold = 2f;

	private const float kFlyKickSpeedThreshold = 2f;

	private const float kHeavyPunchImpactThreshold = 45f;

	private const float kFlyKickImpactThreshold = 30f;

	private const float kImpactL1Threshold = 500f;

	private const float kImpactL2Threshold = 3000f;

	private const float kDraggingThreshold = 2f;

	private bool m_IsPlayingDraggingSound;

	private float m_DraggingDuration;

	private const float kMinDraggingInterval = 0.5f;

	private readonly int m_CheckTiming = 3;

	private int m_FixedFrameCount = 100;

	private const float kMaxDraggingSpeed = 60f;

	private const float kMaxImpact = 10000f;

	private int m_DebugAll = 100;

	private int m_DebugTime = 200;

	private float m_LeftMinVelocity = float.MaxValue;

	private float m_RightMinVelocity = float.MaxValue;

	private float m_HeadMinVelocity = float.MaxValue;

	private float m_LeftMaxVelocity = 0f;

	private float m_RightMaxVelocity = 0f;

	private float m_HeadMaxVelocity = 0f;

	private List<float> m_LeftFistData = new List<float>();

	private List<float> m_RightFistData = new List<float>();

	private List<float> m_HeadData = new List<float>();

	private List<float> m_BodyData = new List<float>();

	private List<float> m_LeftLegData = new List<float>();

	private List<float> m_RightLegData = new List<float>();

	[Header("DEBUG SOUND LOG")]
	private bool m_PrintHeadProcess;

	private bool m_PrintBodyProcess;

	private bool m_PrintHandProcess;

	private bool m_PrintFootProcess;

	public List<ImpactCollisionTrigger3D> characterImpactCollisionTrigger3Ds = new List<ImpactCollisionTrigger3D>();

	public bool printHeadImpact;

	public bool printBodyImpact;

	public bool printHandImpact;

	public bool printFootImpact;

	public bool isDizzy
	{
		get
		{
			return m_IsDizzy;
		}
		set
		{
			if (m_IsDizzy != value)
			{
				m_IsDizzy = value;
				if (m_IsDizzy)
				{
					PlayDizzySound(mainController.dizzyForDisplay);
				}
			}
		}
	}

	public MainController mainController { get; set; }

	public PhysicCharacterController physicCharacterController { get; set; }

	public SkinParameterData skinParameterData { get; set; }

	public bool isSelf => mainController.isSelfControlled && mainController.clientId != "AiClientId";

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
				if (!m_IsJumping)
				{
					jumped = true;
				}
			}
		}
	}

	public bool jumped
	{
		get
		{
			return m_Jumped;
		}
		set
		{
			if (m_Jumped != value)
			{
				m_Jumped = value;
				if (m_Jumped)
				{
					m_JumpedValidTime = 6;
				}
			}
		}
	}

	public BuffManager currentBuffManager
	{
		get
		{
			return m_CurrentBuffManager;
		}
		set
		{
			if (m_CurrentBuffManager != value)
			{
				if (m_CurrentBuffManager != null)
				{
					m_CurrentBuffManager.RemoveElectrifiedChangedCallback(this);
					m_CurrentBuffManager.RemoveFrozenChangedCallback(this);
					m_CurrentBuffManager.RemovePowerUpChangedCallback(this);
				}
				m_CurrentBuffManager = value;
				if (m_CurrentBuffManager != null)
				{
					m_CurrentBuffManager.AddElectrifiedChangedCallback(this);
					m_CurrentBuffManager.AddFrozenChangedCallback(this);
					m_CurrentBuffManager.AddPowerUpChangedCallback(this);
				}
			}
		}
	}

	public bool printHeadProcess
	{
		get
		{
			return m_PrintHeadProcess;
		}
		set
		{
			if (m_PrintHeadProcess != value)
			{
				m_PrintHeadProcess = value;
				if (m_PrintHeadProcess)
				{
					m_DebugAll = 0;
				}
			}
		}
	}

	public bool printBodyProcess
	{
		get
		{
			return m_PrintBodyProcess;
		}
		set
		{
			if (m_PrintBodyProcess != value)
			{
				m_PrintBodyProcess = value;
				if (m_PrintBodyProcess)
				{
					m_DebugAll = 0;
				}
			}
		}
	}

	public bool printHandProcess
	{
		get
		{
			return m_PrintHandProcess;
		}
		set
		{
			if (m_PrintHandProcess != value)
			{
				m_PrintHandProcess = value;
				if (m_PrintHandProcess)
				{
					m_DebugAll = 0;
				}
			}
		}
	}

	public bool printFootProcess
	{
		get
		{
			return m_PrintFootProcess;
		}
		set
		{
			if (m_PrintFootProcess != value)
			{
				m_PrintFootProcess = value;
				if (m_PrintFootProcess)
				{
					m_DebugAll = 0;
				}
			}
		}
	}

	private void Awake()
	{
		mainController = GetComponent<MainController>();
		physicCharacterController = mainController.physicCharacterController;
		m_Head = physicCharacterController.GreenHead.GetComponent<Rigidbody>();
		m_Chest = mainController.chestRigidbody;
		m_Hip = physicCharacterController.GreenHip.GetComponent<Rigidbody>();
		m_RightFist = physicCharacterController.GreenFistR.GetComponent<Rigidbody>();
		m_LeftFist = physicCharacterController.GreenFistL.GetComponent<Rigidbody>();
		m_LeftLeg = physicCharacterController.GreenLegL2.GetComponent<Rigidbody>();
		m_RightLeg = physicCharacterController.GreenLegR2.GetComponent<Rigidbody>();
		selfAllBodyParts = physicCharacterController.AllBodyParts;
		InitCharacterParamsForCollision();
		if (freezeSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_FreezeSoundSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(freezeSoundId, out m_FreezeInstance);
		}
		if (powerUpStartSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_PowerUpStartSoundSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(powerUpStartSoundId, out m_PowerUpStartInstance);
		}
		if (electricSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_ElectricSoundSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(electricSoundId, out m_ElectricInstance);
		}
	}

	private void Start()
	{
		IsInGameChangedImpl(mainController, mainController.isInGame);
		mainController.AddIsInGameChangedCallback(this);
		mainController.AddPlayerCallbacks(this);
		mainController.AddIsOwnWeaponChangedCallback(this);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddEnterReplayVideoCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_ElectricInstance, release: true);
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_FreezeInstance, release: true);
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_PowerUpStartInstance, release: true);
		}
		mainController.RemoveIsInGameChangedCallback(this);
		mainController.RemovePlayerCallback(this);
		mainController.RemoveIsOwnWeaponChangedCallback(this);
		if (skinParameterData != null && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.UnloadBank(skinParameterData.customBankName);
		}
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveEnterReplayVideoCallbacks(this);
		}
	}

	private void FixedUpdate()
	{
		m_FixedFrameCount++;
		m_FixedFrameCount %= 100;
		if (m_FixedFrameCount % 2 == 0)
		{
			isJumping = !Physics.Raycast(m_Hip.transform.position, Vector3.down, 0.49f, -257);
			if (jumped && m_JumpedValidTime > 0)
			{
				m_JumpedValidTime--;
				if (m_JumpedValidTime == 0)
				{
					jumped = false;
				}
			}
		}
		isDizzy = mainController.dizzyForDisplay <= 0;
		if (m_DizzyCache.Count > 5)
		{
			m_DizzyCache.Dequeue();
		}
		m_DizzyCache.Enqueue(mainController.dizzyForDisplay);
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
		}
	}

	private void IsInGameChangedImpl(MainController controller, bool isInGame)
	{
		Debug.LogFormat("[CharacterSoundManager] IsInGameChangedImpl mainController: {0}, isInGame: {1}", controller.name, isInGame);
	}

	public Dictionary<string, float> GetCharacterParamsForCollision(bool isFromSelfPlayer)
	{
		characterParamsDicForCollision["GROUND"] = ((!jumped) ? 1 : 0);
		characterParamsDicForCollision["LIE DOWN"] = ((!mainController.isConscious) ? 1 : 0);
		characterParamsDicForCollision["IS CHARACTER"] = (isFromSelfPlayer ? 1 : 0);
		return characterParamsDicForCollision;
	}

	private void InitCharacterParamsForCollision()
	{
		characterParamsDicForCollision.Add("GROUND", 0f);
		characterParamsDicForCollision.Add("LIE DOWN", 0f);
		characterParamsDicForCollision.Add("IS CHARACTER", 0f);
	}

	public Rigidbody GetCharacterChest()
	{
		return m_Chest;
	}

	private void InitFmodParamDic()
	{
		m_FmodParamDic.Clear();
		m_FmodParamDic.Add(m_GroundId, (!jumped) ? 1 : 0);
		m_FmodParamDic.Add(m_LieDownId, (!mainController.isConscious) ? 1 : 0);
		m_FmodParamDic.Add(m_IsCharacterId, 0f);
		m_FmodParamDic.Add(m_Speed, GetSpeed(m_Chest));
	}

	private float GetSpeed(Rigidbody bodyPart)
	{
		return bodyPart.velocity.sqrMagnitude;
	}

	private float GetSpeedRelateToBody(Rigidbody bodyPart)
	{
		return Mathf.Abs(bodyPart.velocity.sqrMagnitude - m_Hip.velocity.sqrMagnitude);
	}

	private void PlayDizzySound(float currentDizzy)
	{
		if (dizzySoundId == "" || SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || currentDizzy < -40f || m_IsEnteringReplay)
		{
			return;
		}
		float dizzyIntensityNormalize = GetDizzyIntensityNormalize(currentDizzy);
		Debug.LogFormat("[CharacterSoundManager] PlayDizzySound currentDizzy: {0}, cached dizzy: {1}, dizzyIntensity: {2}", currentDizzy, m_DizzyCache.Peek(), dizzyIntensityNormalize);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(dizzySoundId, m_Chest.transform, "Dizzy", dizzyIntensityNormalize);
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(mainController))
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(dizzyForSelfSoundId, m_Chest.transform, m_Chest, "Dizzy", dizzyIntensityNormalize);
			}
		}
	}

	private void PlayDeadForSelfSound()
	{
		if (!(deadForSelfSoundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && mainController.isConscious && !m_IsEnteringReplay && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(deadForSelfSoundId, m_Chest.transform, m_Chest);
			Debug.LogFormat("[CharacterSoundManager] PlayDeadForSelfSound mainController: {0}", mainController);
		}
	}

	private float GetDizzyIntensityNormalize(float currentDizzy)
	{
		if (m_DizzyCache.Count == 0)
		{
			return 0f;
		}
		float num = Mathf.Abs((float)m_DizzyCache.Peek() - currentDizzy);
		return Mathf.Clamp01(num / 30f);
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController controller, bool isInGame)
	{
		IsInGameChangedImpl(controller, isInGame);
	}

	void BuffManager.IElectrifiedChangedCallback.OnElectrifiedChanged(bool isElectrified)
	{
		Debug.LogFormat("[CharacterSoundManager] OnElectrifiedChanged: {0}", isElectrified);
		if (isElectrified)
		{
			if (m_ElectricSoundSucceed)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_ElectricInstance, m_Chest.transform, m_Chest);
			}
		}
		else if (m_ElectricSoundSucceed)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_ElectricInstance, release: false);
		}
	}

	void BuffManager.IFrozenChangedCallback.OnFrozenChanged(bool isFrozen)
	{
		Debug.LogFormat("[CharacterSoundManager] OnFrozenChanged: {0}", isFrozen);
		if (isFrozen)
		{
			if (m_FreezeSoundSucceed)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_FreezeInstance, m_Chest.transform, m_Chest);
			}
			return;
		}
		if (m_FreezeSoundSucceed)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_FreezeInstance, release: false);
		}
		SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(IceExplodeSoundId, m_Chest.transform, m_Chest);
	}

	void BuffManager.IPowerUpChangedCallback.OnPowerUpChanged(bool isPowerUp)
	{
		Debug.LogFormat("[CharacterSoundManager] OnPowerUpChanged: {0}", isPowerUp);
		if (isPowerUp)
		{
			if (m_PowerUpStartSoundSucceed)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_PowerUpStartInstance, m_Chest.transform, m_Chest);
			}
			return;
		}
		if (m_PowerUpStartSoundSucceed)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_PowerUpStartInstance, release: false);
		}
		SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(powerUpEndSoundId, m_Chest.transform, m_Chest);
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController controller)
	{
		PlayDeadForSelfSound();
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController controller)
	{
	}

	void MainController.IIsOwnWeaponChangedCallback.OnIsOwnWeaponChanged(MainController controller, bool isOwned)
	{
		if (controller != mainController || isOwned)
		{
			return;
		}
		for (int i = 0; i < characterImpactCollisionTrigger3Ds.Count; i++)
		{
			ImpactCollisionTrigger3D impactCollisionTrigger3D = characterImpactCollisionTrigger3Ds[i];
			if ((bool)impactCollisionTrigger3D)
			{
				impactCollisionTrigger3D.excludeCollisionGameObjects.Clear();
			}
		}
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoStart()
	{
		m_IsEnteringReplay = true;
	}

	void ReplayManager.IEnterReplayVideoCallbacks.OnEnterReplayVideoEnd()
	{
		m_IsEnteringReplay = false;
	}
}
