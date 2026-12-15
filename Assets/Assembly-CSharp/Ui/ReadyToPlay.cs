using Character;
using DG.Tweening;
using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ReadyToPlay : SbBehaviour, GameStateManager.IGamePhaseChangeCallBacks, CharacterListManager.IIsSelfControlledCharacterInMainLobbyChangedCallbacks, CharacterListManager.IIsAllControlledCharactersReadyToPlayChangedCallbacks, LoadingScene.IIsLoadingChangedCallback
{
	private enum IconState
	{
		None,
		ReadyIconState,
		UnreadyIconState
	}

	public Color readyIconNormalColor;

	public Color readyIconBoxNormalColor;

	public Color readyTextNormalColor;

	public Text readyIcon;

	public Image readyIconBox;

	public Text readyText;

	public float startCanvasDelay;

	public string readyToPlayString;

	public string joinGameString;

	public CanvasGroup readyBGCanvasGroup;

	public CanvasGroup unreadyBGCanvasGroup;

	public CanvasGroup readyUiCanvasGroup;

	public CanvasGroup joinUiCanvasGroup;

	public CanvasGroup startingCanvasGroup;

	public CanvasGroup changeHeroRoot;

	public CanvasGroup changeWeaponRoot;

	public float animationTime;

	public float targetY;

	public float normalBrightRadio = 1f;

	public float pressBrightRadio = 0.8f;

	public Vector3 pressDownScaleRadio = new Vector3(0.9f, 0.9f, 0.9f);

	public Vector3 pressUpScaleRadio = Vector3.one;

	public Material sharedMaterial;

	private CanvasGroup m_CurrentUiGroup;

	private Sequence m_ButtonTransition;

	private Sequence m_ButtonClickAnim;

	private CustomEventEmitter m_CustomEventEmitter;

	private bool m_IsReadyToPlay;

	private static readonly int s_MatBright = Shader.PropertyToID("_Bright");

	private bool m_IsLoading = false;

	private IconState m_IconState = IconState.None;

	protected override void Start()
	{
		base.Start();
		m_CurrentUiGroup = readyBGCanvasGroup;
		m_SpriteButton.TweenToDisabled(disabled: true);
		sharedMaterial.SetFloat(s_MatBright, 1f);
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
		UpdateButtonState();
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddIsSelfControlledCharacterInMainLobbyChangeCallback(this);
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddIsAllControlledCharactersReadyToPlayChangedCallback(this);
		m_IsLoading = SingletonMonoBehaviour<LoadingScene>.singleton.isLoading;
		SingletonMonoBehaviour<LoadingScene>.singleton.AddIsLoadingChangedCallback(this);
	}

	private void Update()
	{
		if (m_IsLoading)
		{
			return;
		}
		foreach (MainController allControlledCharacter in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
		{
			CharacterInputPlayer player = allControlledCharacter.player;
			if (player != null)
			{
				bool readyToPlay = allControlledCharacter.readyToPlay;
				if (player.GetButtonDown(59))
				{
					CharacterReadyToPlay(!readyToPlay, allControlledCharacter.localIndex);
				}
			}
		}
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_ButtonTransition);
		HelperUtil.KillTween(m_ButtonClickAnim);
		sharedMaterial.SetFloat(s_MatBright, 1f);
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveIsSelfControlledCharacterInMainLobbyChangeCallback(this);
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveIsAllControlledCharactersReadyToPlayChangedCallback(this);
		}
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.RemoveIsLoadingChangedCallback(this);
		}
	}

	private void ButtonClickAnim()
	{
		bool isBrightenIcon = m_IconState == IconState.ReadyIconState;
		HelperUtil.KillTween(m_ButtonClickAnim);
		m_ButtonClickAnim = DOTween.Sequence();
		m_ButtonClickAnim.Append(sharedMaterial.DOFloat(pressBrightRadio, "_Bright", animationTime / 3f));
		m_ButtonClickAnim.Join(base.transform.DOScale(pressDownScaleRadio, animationTime / 3f));
		m_ButtonClickAnim.OnComplete(delegate
		{
			if (m_ButtonClickAnim != null && sharedMaterial != null && base.transform != null && readyIcon != null && readyText != null && readyIconBox != null)
			{
				m_ButtonClickAnim.Append(sharedMaterial.DOFloat(normalBrightRadio, "_Bright", animationTime / 3f));
				m_ButtonClickAnim.Join(base.transform.DOScale(pressUpScaleRadio, animationTime / 3f));
				if (isBrightenIcon)
				{
					m_ButtonClickAnim.Join(readyIcon.DOColor(readyIconNormalColor, animationTime / 3f));
					m_ButtonClickAnim.Join(readyText.DOColor(readyTextNormalColor, animationTime / 3f));
					m_ButtonClickAnim.Join(readyIconBox.DOColor(readyIconBoxNormalColor, animationTime / 3f));
				}
			}
		});
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		UpdateButtonState();
	}

	void CharacterListManager.IIsAllControlledCharactersReadyToPlayChangedCallbacks.OnIsAllControlledCharactersReadyToPlayChanged(bool isAllControlledCharactersReadyToPlay)
	{
		m_IsReadyToPlay = isAllControlledCharactersReadyToPlay;
		UpdateButtonState();
	}

	void LoadingScene.IIsLoadingChangedCallback.OnIsLoadingChanged(LoadingScene loadingScene)
	{
		m_IsLoading = loadingScene.isLoading;
	}

	private void CharacterReadyToPlay(bool isReady, int localIndex)
	{
		ReadyToPlayEvent readyToPlayEvent = new ReadyToPlayEvent();
		readyToPlayEvent.isReady = isReady;
		readyToPlayEvent.localIndex = localIndex;
		readyToPlayEvent.isAllReady = false;
		EventSender.SendClientToServerEvent(ServerEventId.ReadyToPlay, JsonUtility.ToJson(readyToPlayEvent));
		ButtonClickAnim();
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayReadySound(isReady);
		}
	}

	private void UpdateButtonState()
	{
		GameStateManager.GameState currentGameState = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby)
		{
			switch (currentGameState)
			{
			case GameStateManager.GameState.CountingDown30:
			case GameStateManager.GameState.CountingDown15:
				if (m_IsReadyToPlay)
				{
					ChangeToUnreadyUi();
				}
				else
				{
					ChangeToReadyUi();
				}
				break;
			case GameStateManager.GameState.CountingDown5:
				m_IsReadyToPlay = true;
				ChangeToWaitingGameStartUi();
				break;
			}
		}
		else if (m_IsReadyToPlay)
		{
			ChangeToWaitingGameStartUi();
		}
		else
		{
			ChangeToJoinUi();
		}
	}

	void CharacterListManager.IIsSelfControlledCharacterInMainLobbyChangedCallbacks.OnIsSelfControlledCharacterInMainLobbyChanged(bool isSelfControlledCharacterInMainLobby)
	{
		UpdateButtonState();
	}

	private void ChangeButtonUi(CanvasGroup to, string showText = "")
	{
		HelperUtil.KillTween(m_ButtonTransition);
		m_ButtonTransition = DOTween.Sequence();
		if (m_CurrentUiGroup != to)
		{
			CanvasGroup currentUiGroup = m_CurrentUiGroup;
			m_CurrentUiGroup = to;
			m_ButtonTransition.Append(currentUiGroup.DOFade(0f, animationTime));
			m_ButtonTransition.Join(to.DOFade(1f, animationTime));
		}
		FadeReadyBGCanvasGroup(to, showText, m_ButtonTransition);
	}

	private void FadeReadyBGCanvasGroup(CanvasGroup to, string showText, Sequence sequence)
	{
		if (to == readyBGCanvasGroup)
		{
			if (showText.Equals(joinGameString))
			{
				sequence.Join(readyUiCanvasGroup.DOFade(0f, animationTime));
				sequence.Join(joinUiCanvasGroup.DOFade(1f, animationTime));
			}
			else
			{
				sequence.Join(readyUiCanvasGroup.DOFade(1f, animationTime));
				sequence.Join(joinUiCanvasGroup.DOFade(0f, animationTime));
			}
		}
	}

	private void ChangeToReadyUi()
	{
		m_IconState = IconState.ReadyIconState;
		ChangeButtonUi(readyBGCanvasGroup, readyToPlayString);
	}

	private void ChangeToUnreadyUi()
	{
		m_IconState = IconState.UnreadyIconState;
		ChangeButtonUi(unreadyBGCanvasGroup);
	}

	private void ChangeToJoinUi()
	{
		m_IconState = IconState.ReadyIconState;
		ChangeButtonUi(readyBGCanvasGroup, joinGameString);
	}

	private void ChangeToWaitingGameStartUi()
	{
		m_IconState = IconState.ReadyIconState;
		startingCanvasGroup.DOFade(1f, animationTime / 2f).SetDelay(startCanvasDelay / 2f);
		base.transform.DOLocalMoveY(targetY, animationTime / 2f).OnComplete(delegate
		{
			base.transform.gameObject.SetActive(value: false);
		});
		changeHeroRoot.DOFade(0.1f, animationTime / 2f);
		changeWeaponRoot.DOFade(0.1f, animationTime / 2f);
	}
}
