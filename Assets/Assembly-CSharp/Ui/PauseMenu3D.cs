using System;
using System.Collections;
using DG.Tweening;
using I2.Loc;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ui;

public class PauseMenu3D : WindowUiBase
{
	public enum BackType
	{
		Continue,
		Options,
		ToLobby,
		LeaveRoom,
		LeaveGame
	}

	public CanvasGroup canvasGroup;

	public Image backgroundImage;

	public RectTransform uiRoot;

	public SpriteButton showOptions;

	public SpriteButton retryTutorial;

	public BackToRoom backToRoom;

	public SpriteButton exitToDesktopButton;

	[Header("Slide in")]
	public float slideInTime = 0.3f;

	public float slideInBlurTime = 0.3f;

	public float slideInBackgroundDesFade = 0.15f;

	public Ease slideInEase = Ease.InOutQuad;

	public Ease slideInBlurEase = Ease.InOutQuad;

	[Header("Slide out")]
	public float slideOutTime = 0.3f;

	public float slideOutBlurTime = 0.3f;

	public float slideOutBlurDelayTime = 0.25f;

	public Ease slideOutEase = Ease.InOutQuad;

	public Ease slideOutBlurEase = Ease.InOutQuad;

	[Header("Ui root position")]
	public Vector3 screenOutPos = new Vector3(-3000f, 0f, -1700f);

	public Vector3 screenInPos = new Vector3(-1200f, 0f, -1700f);

	[Header("Back target selectable")]
	public Selectable selectableContinue;

	public Selectable selectableOptions;

	public Selectable selectableBackToRoom;

	public Selectable selectableExitToLobby;

	public Selectable selectableExitToDesktop;

	private Sequence m_Sequence;

	private bool m_IsPauseMenuSlideOut;

	private int m_DelayFrame = 15;

	private IntroOutroSound m_IntroOutroSound;

	protected override void Awake()
	{
		base.Awake();
		uiRoot.anchoredPosition3D = screenOutPos;
		m_IntroOutroSound = GetComponent<IntroOutroSound>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddBlurInfoData(base.gameObject);
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(uiRoot.DOAnchorPos3D(screenInPos, slideInTime).SetEase(slideInEase));
		m_Sequence.Join(DOTween.To(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.GetBlurValue(base.gameObject), delegate(float x)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetBlurValue(base.gameObject, x);
		}, 1f, slideInBlurTime).SetEase(slideInBlurEase));
		SpriteButton spriteButton = showOptions;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnShowOptionsButtonClicked));
		SpriteButton spriteButton2 = exitToDesktopButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnExitToDesktopButtonClicked));
		SpriteButton spriteButton3 = retryTutorial;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnRetryTutorialButtonClicked));
		EnableUiInput(enable: false);
		backToRoom.gameObject.SetActive(HelperUtil.IsGameScene(SceneManager.GetActiveScene().name) && SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner);
		showOptions.gameObject.SetActive(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene != "000_Tutorial");
		retryTutorial.gameObject.SetActive(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "000_Tutorial");
	}

	private void Start()
	{
		m_Sequence.Join(backgroundImage.DOFade(slideInBackgroundDesFade, slideInBlurTime).SetEase(slideInBlurEase));
		m_IntroOutroSound.PlayPauseMenu3DOpenSound();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_Sequence);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveBlurInfoData(base.gameObject);
		}
		EnableUiInput(enable: true);
	}

	public void SlideOutAndDestroy()
	{
		if (!m_IsPauseMenuSlideOut)
		{
			bool flag = false;
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters)
			{
				flag = true;
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton != null && !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
			{
				flag = true;
			}
			if (flag)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsSelectionCharacter();
			}
			else
			{
				SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsInGame();
			}
			HelperUtil.KillTween(m_Sequence);
			canvasGroup.blocksRaycasts = false;
			m_Sequence = DOTween.Sequence();
			m_Sequence.Append(uiRoot.DOAnchorPos3D(screenOutPos, slideOutTime).SetEase(slideOutEase));
			m_Sequence.Join(DOTween.To(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.GetBlurValue(base.gameObject), delegate(float x)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.SetBlurValue(base.gameObject, x);
			}, 0f, slideOutBlurTime).SetEase(slideOutBlurEase));
			m_Sequence.Join(backgroundImage.DOFade(0f, slideOutBlurTime).SetEase(slideOutBlurEase));
			m_Sequence.OnComplete(delegate
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveBlurInfoData(base.gameObject);
				StartCoroutine(DestroyDelay());
			});
			m_IsPauseMenuSlideOut = true;
			m_IntroOutroSound.PlayPauseMenu3DCloseSound();
		}
	}

	private IEnumerator DestroyDelay()
	{
		for (int i = 0; i < m_DelayFrame; i++)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void EnableUiInput(bool enable)
	{
		if (SingletonMonoBehaviour<MainCanvas>.singleton != null)
		{
			GraphicRaycaster component = SingletonMonoBehaviour<MainCanvas>.singleton.GetComponent<GraphicRaycaster>();
			if (component != null)
			{
				component.enabled = enable;
			}
		}
		if (SingletonMonoBehaviour<RootCanvas>.singleton != null && SingletonMonoBehaviour<RootCanvas>.singleton.canvas3D != null)
		{
			GraphicRaycaster component2 = SingletonMonoBehaviour<RootCanvas>.singleton.canvas3D.GetComponent<GraphicRaycaster>();
			if (component2 != null)
			{
				component2.enabled = enable;
			}
		}
	}

	private void OnShowOptionsButtonClicked(bool isSelected)
	{
		Options options = SingletonMonoBehaviour<RootCanvas>.singleton.ShowOptions();
		options.SetClosedAction(AutoShowPauseMenu3D);
		SlideOutAndDestroy();
	}

	private void OnRetryTutorialButtonClicked(bool isSelected)
	{
		if (!(SingletonMonoBehaviour<TutorialLevelManager>.singleton == null))
		{
			SingletonMonoBehaviour<TutorialLevelManager>.singleton.ResetCharacterPosition();
			SlideOutAndDestroy();
		}
	}

	private void AutoShowPauseMenu3D(BackType backType)
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowPauseMenu3D(backType);
	}

	private void OnExitToDesktopButtonClicked(bool isSelected)
	{
		string exit_to_desktop_ = ScriptLocalization.MessageBox.Exit_to_desktop_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowQuitMessgeBox(exit_to_desktop_, delegate(bool isOk)
		{
			if (isOk)
			{
				ExitToDesktop();
			}
			else
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowPauseMenu3D(BackType.LeaveGame);
			}
		});
		SlideOutAndDestroy();
	}

	private void ExitToDesktop()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected && SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
			{
				EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.Esc_Match_Server.ToString());
			}
			else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.Esc_Room_Server.ToString());
			}
		}
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartCoroutine(ExitDelay());
	}

	private IEnumerator ExitDelay()
	{
		yield return new WaitForSeconds(0.1f);
		Application.Quit();
	}

	public void ResetNavigatePanelTarget(BackType backType)
	{
		AutoNavigatePanel componentInChildren = GetComponentInChildren<AutoNavigatePanel>();
		if (componentInChildren != null)
		{
			switch (backType)
			{
			case BackType.Continue:
				break;
			case BackType.Options:
				componentInChildren.targetSelectable = selectableOptions;
				break;
			case BackType.ToLobby:
				componentInChildren.targetSelectable = selectableBackToRoom;
				break;
			case BackType.LeaveRoom:
				componentInChildren.targetSelectable = selectableExitToLobby;
				break;
			case BackType.LeaveGame:
				componentInChildren.targetSelectable = selectableExitToDesktop;
				break;
			}
		}
	}
}
