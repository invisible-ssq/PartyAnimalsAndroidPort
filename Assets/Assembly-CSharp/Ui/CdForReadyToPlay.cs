using DG.Tweening;
using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CdForReadyToPlay : MonoBehaviour, GameControllerUtility.IStartCountingDownTimeChangedCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	private const float kShowBlackScreenRemainTime = 1.5f;

	private float m_CurrentCdTime;

	public Image iconImage;

	public Color iconNormalColor;

	public Color iconWarningColor;

	public Text countingDownTextTens;

	public Text countingDownTextOnes;

	public GameObject gameEndGo;

	public float animationTime = 0.2f;

	public string tickSoundId;

	public string tick2SoundId;

	private bool m_IsSetExtraAnimTime;

	private bool m_IsStarted;

	private bool m_IsCountingDownBegin = false;

	private bool m_IsObserverNeedTransition;

	private float m_LastCdTime { get; set; }

	private bool isCountingDownBegin
	{
		get
		{
			return m_IsCountingDownBegin;
		}
		set
		{
			if (m_IsCountingDownBegin != value)
			{
				m_IsCountingDownBegin = value;
				Debug.LogFormat("[CdForReadyToPlay] isCountingDownBegin: {0}", m_IsCountingDownBegin);
			}
		}
	}

	private void Start()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddStartCountingDownTimeChangedCallbacks(this);
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.startCountingDownTime;
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
			m_IsStarted = true;
		}
		SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition = false;
		SingletonMonoBehaviour<FullScreenTransition>.singleton.extraLobbyAnimTime = 0f;
		m_IsSetExtraAnimTime = false;
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<CharacterListManager>.singleton == null || SingletonMonoBehaviour<BaseGameController>.singleton == null || SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition)
		{
			return;
		}
		if (!m_IsStarted)
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
			{
				m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.startCountingDownTime;
				m_IsStarted = true;
				Debug.Log("[CdForReadyToPlay] m_IsStarted");
			}
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated && !SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersInGame)
		{
			iconImage.gameObject.SetActive(value: false);
			countingDownTextTens.gameObject.SetActive(value: false);
			countingDownTextOnes.gameObject.SetActive(value: false);
			gameEndGo.SetActive(value: true);
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown15 && !SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count <= 0)
		{
			m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.startCountingDownTime;
			return;
		}
		if (!isCountingDownBegin)
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap)
			{
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown30)
				{
					isCountingDownBegin = true;
				}
			}
			else if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.SecondOrAfterMap)
			{
				isCountingDownBegin = true;
			}
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton.isAdditiveSceneLoaded)
		{
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
			{
				if (!m_IsObserverNeedTransition)
				{
					Debug.LogFormat("[CdForReadyToPlay] currentGameState: {0}", SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState);
					if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown5)
					{
						SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition = true;
						SingletonMonoBehaviour<CameraSwitchController>.singleton.isDirty = true;
						SingletonMonoBehaviour<CameraSwitchController>.singleton.pauseSwitch = false;
						SubSceneLoader component = SingletonMonoBehaviour<GameStateManager>.singleton.GetComponent<SubSceneLoader>();
						component.lobbyArtSceneCouldUnload = true;
						SingletonMonoBehaviour<CameraSwitchController>.singleton.lobbyCamera.gameObject.SetActive(value: false);
						SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].unityCamera;
						SingletonMonoBehaviour<BaseGameController>.singleton.ProcessSceneWhenFullBlack();
						SingletonMonoBehaviour<FullScreenTransition>.singleton.EnableCurrentArtLightScene();
						SingletonMonoBehaviour<FullScreenTransition>.singleton.DisableLobbyArtScene();
					}
					else
					{
						m_IsObserverNeedTransition = true;
						SingletonMonoBehaviour<FullScreenTransition>.singleton.InitFullScreenTransitionLobby();
					}
				}
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersInGame && !SingletonMonoBehaviour<FullScreenTransition>.singleton.isTransitionGoing)
			{
				SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition = true;
				SingletonMonoBehaviour<CameraSwitchController>.singleton.isDirty = true;
				SingletonMonoBehaviour<CameraSwitchController>.singleton.pauseSwitch = false;
				SubSceneLoader component2 = SingletonMonoBehaviour<GameStateManager>.singleton.GetComponent<SubSceneLoader>();
				component2.lobbyArtSceneCouldUnload = true;
				if (SingletonMonoBehaviour<CameraSwitchController>.singleton.lobbyCamera != null)
				{
					SingletonMonoBehaviour<CameraSwitchController>.singleton.lobbyCamera.gameObject.SetActive(value: false);
				}
				SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].unityCamera;
				SingletonMonoBehaviour<BaseGameController>.singleton.ProcessSceneWhenFullBlack();
				SingletonMonoBehaviour<FullScreenTransition>.singleton.EnableCurrentArtLightScene();
				SingletonMonoBehaviour<FullScreenTransition>.singleton.DisableLobbyArtScene();
			}
		}
		if (isCountingDownBegin && m_CurrentCdTime > 0f)
		{
			m_CurrentCdTime -= Time.unscaledDeltaTime;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			GameStateManager.GameState currentGameState = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState;
			if (m_CurrentCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdForCouldReadyDefault && currentGameState >= GameStateManager.GameState.CountingDown15)
			{
				m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.cdForCouldReadyDefault;
			}
			if (m_CurrentCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame && currentGameState >= GameStateManager.GameState.CountingDown5)
			{
				m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame;
			}
			if (m_LastCdTime > 1.5f && m_CurrentCdTime <= 1.5f)
			{
				Debug.Log("[CdForReadyToPlay] ShowFullScreenTransitionLobby");
				SingletonMonoBehaviour<CameraSwitchController>.singleton.pauseSwitch = true;
				SingletonMonoBehaviour<FullScreenTransition>.singleton.ShowFullScreenTransitionLobby();
			}
		}
		else if (SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersReadyToPlay)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing && m_CurrentCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame)
			{
				m_CurrentCdTime = SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame;
			}
			if (m_LastCdTime > 1.5f && m_CurrentCdTime <= 1.5f)
			{
				Debug.Log("[CdForReadyToPlay] ShowFullScreenTransitionLobby");
				SingletonMonoBehaviour<CameraSwitchController>.singleton.pauseSwitch = true;
				SingletonMonoBehaviour<FullScreenTransition>.singleton.ShowFullScreenTransitionLobby();
			}
		}
		else if (m_LastCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame && m_CurrentCdTime <= (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame)
		{
			Debug.Log("[CdForReadyToPlay] ReadyToPlay");
			ReadyToPlayEvent readyToPlayEvent = new ReadyToPlayEvent();
			readyToPlayEvent.isReady = true;
			readyToPlayEvent.localIndex = 1;
			readyToPlayEvent.isAllReady = true;
			EventSender.SendClientToServerEvent(ServerEventId.ReadyToPlay, JsonUtility.ToJson(readyToPlayEvent));
		}
		if (m_IsSetExtraAnimTime)
		{
			m_IsSetExtraAnimTime = false;
			SingletonMonoBehaviour<FullScreenTransition>.singleton.extraLobbyAnimTime = ((float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame - m_CurrentCdTime) * 3f;
			Debug.LogFormat("[CdForReadyToPlay] GameStateChangeCallBack CountingDown5 extraLobbyAnimTime: {0}", SingletonMonoBehaviour<FullScreenTransition>.singleton.extraLobbyAnimTime);
		}
		if (m_CurrentCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame)
		{
			iconImage.color = iconNormalColor;
		}
		if (m_LastCdTime > (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame && m_CurrentCdTime <= (float)SingletonMonoBehaviour<BaseGameController>.singleton.cdSecondsToStartGame)
		{
			iconImage.DOColor(iconWarningColor, animationTime);
		}
		string text = Mathf.FloorToInt(m_CurrentCdTime).ToString("00");
		string text2 = text.Substring(0, 1);
		if (text2 != countingDownTextTens.text)
		{
			countingDownTextTens.text = text2;
		}
		string text3 = text.Substring(1, 1);
		if (text3 != countingDownTextOnes.text)
		{
			countingDownTextOnes.text = text3;
			if (text2 == "0")
			{
				if (text3 == "3" || text3 == "2" || text3 == "1")
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(tickSoundId);
				}
				if (text3 == "0")
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(tick2SoundId);
				}
			}
		}
		m_LastCdTime = m_CurrentCdTime;
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveStartCountingDownTimeChangedCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<FullScreenTransition>.singleton != null)
		{
			SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition = false;
		}
	}

	void GameControllerUtility.IStartCountingDownTimeChangedCallbacks.OnStartCountingDownTimeChanged(int countingDownTime)
	{
		Debug.LogFormat("[CdForReadyToPlay] OnStartCountingDownTimeChanged:{0}", countingDownTime);
		m_CurrentCdTime = countingDownTime;
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if ((SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode) && gameState == GameStateManager.GameState.CountingDown5)
		{
			m_IsSetExtraAnimTime = true;
		}
	}
}
