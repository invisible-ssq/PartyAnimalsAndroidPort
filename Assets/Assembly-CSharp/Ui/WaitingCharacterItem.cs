using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using I2.Loc;
using Network;
using Network.Account;
using Recreate.Scripts.Network.Account;
using Ui.GamepadIcon;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class WaitingCharacterItem : Button3DAnimation, WaitingCharacter.IWaitingCharacterNameChangedCallbacks, GamepadManager.IPlayerButtonClickedCallbacks, StaticGameInfo.IRoomSeatsStateChangedCallbacks, NetworkInfoManager.IOwnerAccountIdChangedCallback, IGamerMenuHandler, IEventSystemHandler, WaitingCharactersUiRoot.ISelectedGamerForMoveChanged, GamerInfo.IAiDifficultyChangedCallback, GamerInfo.IAccountIdChangedCallback, GamerInfo.IControlGainedChangedCallbacks, GamerInfo.ILocalIndexChangedCallback, GamerInfoManager.ISelfGamerInfoChangedCallback, StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks, OtherGamerInfoManager.ISelfAccountPortraitChangedCallbacks, GamepadIconHintSetting.IValidateChecker, GamepadIconHintSetting.IDescriptionGetter
{
	private struct PlayerIndicatorState
	{
		private enum PlayerIndicatorType
		{
			None = 0,
			You = 1,
			Player1 = 2,
			Player2 = 4,
			Player3 = 8,
			Player4 = 22
		}

		private PlayerIndicatorType m_PlayerIndicatorMask;

		private void ResetPlayerIndicator()
		{
			m_PlayerIndicatorMask = PlayerIndicatorType.None;
		}

		public int GetPlayerIndicatorState(int playerIndicator)
		{
			if (playerIndicator < 0 || playerIndicator > 22)
			{
				return 0;
			}
			return (((uint)m_PlayerIndicatorMask & (uint)playerIndicator) == (uint)playerIndicator) ? 1 : 0;
		}

		public void SetPlayerIndicatorState(int playerIndicator)
		{
			ResetPlayerIndicator();
			m_PlayerIndicatorMask |= (PlayerIndicatorType)playerIndicator;
		}

		public override string ToString()
		{
			return Convert.ToString((int)m_PlayerIndicatorMask, 2).PadLeft(6, '0');
		}
	}

	[Header("PlaceHolder")]
	public CanvasGroup placeHolderCanvasGroup;

	public Text placeHolder;

	public Localize placeHolderLocalize;

	public Text closedText;

	public Color placeHolderColor;

	public Color closedColor;

	public float closedShadowAlpha = 0.25f;

	public float closedZScale = 0.5f;

	[Header("Character Info")]
	public float maxNameLength;

	public float playerNameOffset;

	public Text characterNameText;

	public CanvasGroup playerIcon;

	public CanvasGroup isOwnerCanvasGroup;

	[Header("Player Indicator")]
	public CanvasGroup youCanvasGroup;

	public RectTransform youBoxRectTrans;

	public Text youText;

	public Text p1Text;

	public Text p2Text;

	public Text p3Text;

	public Text p4Text;

	[Header("Ai Difficulty")]
	public CanvasGroup aiDifficultyCanvasGroup;

	public Text aiDifficultyEasy;

	public Text aiDifficultyNormal;

	public Text aiDifficultyHard;

	public RectTransform aiDifficultyBox;

	public float aiBoxOffset = 12.5f;

	[Header("Miscellaneous")]
	public float roomMenuOffset;

	public Image popUpShadow;

	public MeshRenderer m_MeshRenderer;

	public float animationTime = 0.15f;

	public float buttonPopUpMaxOffset = -50f;

	public float buttonPopUpMinOffset = -30f;

	public float popMaxToMinTime;

	public float popMinToMaxTime;

	public float popUpTime;

	public float popDownTime;

	public float popUpShadowFarAlpha = 0.8f;

	public float popUpShadowNearAlpha = 1f;

	public Vector3 popUpShadowFarPos = Vector3.zero;

	public Vector3 popUpShadowNearPos = Vector3.zero;

	public Ease popUpEase = Ease.InOutQuad;

	public Ease popDownEase = Ease.InOutQuad;

	public Ease popLoopEase = Ease.InOutQuad;

	public Image accountPortraitImage;

	public Vector2 floatPosition;

	public Transform moveTipTrans;

	public string moveTipLocalizeKey;

	public string switchPositionLocalizeKey;

	public Image circleImage;

	public Text levelText;

	public float showMoveTipDelay = 0.5f;

	private Coroutine m_ShowMoveTipCoroutine;

	private Sequence m_PlayerInfoFade;

	private Sequence m_PlaceHolderTransition;

	private Sequence m_PlaceHolderTextTransition;

	private Sequence m_PlayerIndicatorTransition;

	private Sequence m_AiDifficultyTransition;

	private Sequence m_PopAnim;

	private Tweener m_OwnerChangeTweener;

	private Tweener m_PlayerIndicatorFade;

	private Tweener m_AiDifficultyIconFade;

	private UiShake m_UiShake;

	private PlayerIndicatorState m_PlayerIndicatorState;

	private bool m_IsButtonPressedDown;

	private bool m_IsButtonPopUp;

	private bool m_IsAccountPortraitSet = false;

	private Image m_RaycastTarget;

	private ContentSizeFitter m_AiDifficultyBoxContentSizeFitter;

	private RectTransform m_OwnerBoxRectTrans;

	private RectTransform m_NameBoxRectTrans;

	private CustomEventEmitter m_CustomEventEmitter;

	private static Sprite sGoldCircleSprite;

	private static Sprite sSilverCircleSprite;

	private static Sprite sCopperCircleSprite;

	private static Sprite sGreyCircleSprite;

	private static Sprite sAiCircleSprite;

	private static Color sGoldLevelColor = new Color(46f / 85f, 0.4117647f, 18f / 85f, 1f);

	private static Color sSilverLevelColor = new Color(0.4392157f, 0.4392157f, 0.4392157f, 1f);

	private static Color sCopperLevelColor = new Color(39f / 85f, 26f / 85f, 0.18039216f, 1f);

	private static Color sGreyLevelColor = new Color(0.6039216f, 0.6313726f, 57f / 85f, 1f);

	private int m_IndexInRoom;

	private WaitingCharactersUiRoot m_WaitingCharactersUiRoot;

	private GamerInfo m_GamerInfo;

	private WaitingCharacter m_WaitingCharacter;

	private AutoStrText m_CharacterNameAutoStrText;

	private bool m_IsSelfCharacter = false;

	public int indexInRoom
	{
		get
		{
			return m_IndexInRoom;
		}
		set
		{
			m_IndexInRoom = value;
			UpdatePlaceHolderText();
		}
	}

	public WaitingCharactersUiRoot waitingCharactersUiRoot
	{
		get
		{
			return m_WaitingCharactersUiRoot;
		}
		set
		{
			m_WaitingCharactersUiRoot = value;
			m_WaitingCharactersUiRoot.AddSelectedGamerChangedCallback(this);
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
			m_IsAccountPortraitSet = false;
			if (m_GamerInfo != null)
			{
				m_GamerInfo.RemoveAccountIdChangedCallback(this);
				m_GamerInfo.RemoveAiDifficultyChangedCallback(this);
				m_GamerInfo.RemoveControlGainedChangedCallback(this);
				m_GamerInfo.RemoveLocalIndexChangedCallback(this);
			}
			m_GamerInfo = value;
			if (m_GamerInfo != null)
			{
				Debug.LogFormat("[WaitingCharacterItem] new gamerInfo:{0}, this:{1}", m_GamerInfo, this);
				if (string.IsNullOrEmpty(m_GamerInfo.accountId))
				{
					m_GamerInfo.AddAccountIdChangedCallback(this);
				}
				m_GamerInfo.AddAiDifficultyChangedCallback(this);
				m_GamerInfo.AddControlGainedChangedCallback(this);
				m_GamerInfo.AddLocalIndexChangedCallback(this);
				if (m_GamerInfo.controlGained)
				{
					UiHelperUtility.NavigateToTarget(base.gameObject);
				}
			}
			else
			{
				Debug.LogFormat("[WaitingCharacterItem] new gamerInfo:null, this:{0}", this);
			}
		}
	}

	public WaitingCharacter waitingCharacter
	{
		get
		{
			return m_WaitingCharacter;
		}
		set
		{
			if (!(m_WaitingCharacter != value))
			{
				return;
			}
			if (m_WaitingCharacter != null)
			{
				m_WaitingCharacter.RemoveWaitingCharacterNameChangedCallback(this);
			}
			m_WaitingCharacter = value;
			if (m_WaitingCharacter != null)
			{
				Debug.LogFormat("[WaitingCharacterItem] new waitingCharacter:{0}, this:{1}", m_WaitingCharacter, this);
				UpdatePlayerInfoLayout(m_WaitingCharacter);
				FadeInPlayerInfo(animationTime);
				if (m_WaitingCharacter.accountId == "AiClientId")
				{
					UpdateAiDifficultyIcon(isShow: true, 1f, animationTime);
					UpdatePlayerIndicator(isFadeIn: false);
				}
				else
				{
					if (m_GamerInfo != null)
					{
						if (m_GamerInfo.controlGained)
						{
							UpdatePlayerIndicator(isFadeIn: true);
						}
						else
						{
							UpdatePlayerIndicator(isFadeIn: false);
						}
					}
					else
					{
						UpdatePlayerIndicator(isFadeIn: false);
					}
					UpdateAiDifficultyIcon(isShow: false, 0f, animationTime);
				}
				if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
				{
					bool flag = m_WaitingCharacter.gamerInfo.accountId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId && m_WaitingCharacter.gamerInfo.localIndex == 1;
					FadeOwnerIcon(flag ? 1 : 0, animationTime);
				}
				m_WaitingCharacter.AddWaitingCharacterNameChangedCallback(this);
			}
			else
			{
				Debug.LogFormat("[WaitingCharacterItem] new waitingCharacter:null, this:{0}", this);
				FadeOutPlayerInfo(animationTime, delegate
				{
					m_CharacterNameAutoStrText.text = string.Empty;
				});
				PlaceHolderTransition(isClosed: false, animationTime);
				ChangePlaceHolderText(isClosed: false, animationTime);
				FadeOwnerIcon(0f, animationTime);
				UpdatePlayerIndicator(isFadeIn: false);
				UpdateAiDifficultyIcon(isShow: false, 0f, animationTime);
			}
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null && SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner && indexInRoom > 8 && !m_RaycastTarget.raycastTarget)
			{
				BlockSpectatorSlots(block: true);
			}
		}
	}

	public bool isSelfCharacter
	{
		get
		{
			return m_IsSelfCharacter;
		}
		set
		{
			if (m_IsSelfCharacter != value)
			{
				if (m_IsSelfCharacter)
				{
					SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.RemoveSelfAccountPortraitChangedCallback(this);
				}
				m_IsSelfCharacter = value;
				if (m_IsSelfCharacter)
				{
					SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.AddSelfAccountPortraitChangedCallback(this);
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_RaycastTarget = GetComponent<Image>();
		m_OwnerBoxRectTrans = isOwnerCanvasGroup.GetComponent<RectTransform>();
		m_NameBoxRectTrans = characterNameText.GetComponent<RectTransform>();
		m_CharacterNameAutoStrText = characterNameText.GetComponent<AutoStrText>();
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
		if (aiDifficultyBox != null)
		{
			m_AiDifficultyBoxContentSizeFitter = aiDifficultyBox.GetComponent<ContentSizeFitter>();
		}
		AddButtonSubmittedAction(OnButtonSubmit);
	}

	private void Update()
	{
		if (gamerInfo == null)
		{
			accountPortraitImage.sprite = null;
			m_IsAccountPortraitSet = false;
		}
		else
		{
			if (!m_IsAccountPortraitSet && SingletonMonoBehaviour<OtherGamerInfoManager>.singleton != null)
			{
				PortraitData accountPortrait = SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.GetAccountPortrait(gamerInfo);
				if (accountPortrait != null)
				{
					accountPortraitImage.sprite = accountPortrait.sprite;
					m_IsAccountPortraitSet = true;
					Debug.LogFormat("[WaitingCharacterItem] accountPortraitImage successfully set, this:{0}", this);
				}
			}
			if (levelText != null && circleImage != null)
			{
				if (gamerInfo.accountId == "AiClientId")
				{
					levelText.gameObject.SetActive(value: false);
					if (sAiCircleSprite == null)
					{
						sAiCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_OnlineGame_Room_Avatar_AI");
					}
					circleImage.sprite = sAiCircleSprite;
				}
				else
				{
					levelText.gameObject.SetActive(value: true);
					if (AutoCreateSingleton<PlayerBasicDataManager>.singleton != null && AutoCreateSingleton<PlayerBasicDataManager>.singleton.data != null)
					{
						int level = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.level;
						levelText.text = level.ToString();
						if (level >= 30)
						{
							if (sGoldCircleSprite == null)
							{
								sGoldCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_OnlineGame_Room_Avatar_No1");
							}
							circleImage.sprite = sGoldCircleSprite;
							levelText.color = sGoldLevelColor;
						}
						else if (level >= 20)
						{
							if (sSilverCircleSprite == null)
							{
								sSilverCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_OnlineGame_Room_Avatar_No2");
							}
							circleImage.sprite = sSilverCircleSprite;
							levelText.color = sSilverLevelColor;
						}
						else if (level >= 10)
						{
							if (sCopperCircleSprite == null)
							{
								sCopperCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_OnlineGame_Room_Avatar_No3");
							}
							circleImage.sprite = sCopperCircleSprite;
							levelText.color = sCopperLevelColor;
						}
						else
						{
							if (sGreyCircleSprite == null)
							{
								sGreyCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_OnlineGame_Room_Avatar_No4");
							}
							circleImage.sprite = sGreyCircleSprite;
							levelText.color = sGreyLevelColor;
						}
					}
				}
			}
		}
		if (gamerInfo != null && gamerInfo.accountId == SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId)
		{
			isSelfCharacter = true;
		}
		else
		{
			isSelfCharacter = false;
		}
	}

	private void OnDisable()
	{
		PopDownAnim();
		m_IsButtonPopUp = false;
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null && SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo != null)
		{
			UnityEngine.Object.Destroy(SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_PlayerInfoFade);
		HelperUtil.KillTween(m_PlaceHolderTransition);
		HelperUtil.KillTween(m_PlaceHolderTextTransition);
		HelperUtil.KillTween(m_PlayerIndicatorTransition);
		HelperUtil.KillTween(m_AiDifficultyTransition);
		HelperUtil.KillTween(m_PopAnim);
		HelperUtil.KillTween(m_OwnerChangeTweener);
		HelperUtil.KillTween(m_PlayerIndicatorFade);
		HelperUtil.KillTween(m_AiDifficultyIconFade);
		if (shadowTrans != null)
		{
			UnityEngine.Object.Destroy(shadowTrans.gameObject);
		}
		gamerInfo = null;
		waitingCharacter = null;
		RemoveCallbacks();
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null && SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo != null)
		{
			UnityEngine.Object.Destroy(SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo);
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[indexInRoom:{0}", indexInRoom);
		if (base.transform != null && base.transform.parent != null && base.transform.parent.gameObject != null)
		{
			stringBuilder.AppendFormat(", parentTransform:{0}", base.transform.parent.gameObject.name);
		}
		else
		{
			stringBuilder.AppendFormat(", parentTransform:null");
		}
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	public void Init()
	{
		InitUiElements();
		m_UiShake = GetComponent<UiShake>();
		m_PlayerIndicatorState = default(PlayerIndicatorState);
		if (!(m_IsButtonPressedDown = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1]))
		{
			if (m_WaitingCharacter == null)
			{
				PlaceHolderTransition(isClosed: false, animationTime);
				ChangePlaceHolderText(isClosed: false, animationTime);
			}
		}
		else
		{
			PlaceHolderTransition(isClosed: true, animationTime);
			ChangePlaceHolderText(isClosed: true, animationTime);
		}
	}

	public void ResetUi()
	{
		InitUiElements();
		ChangePlaceHolderText(isClosed: false, 0f);
		UpdatePlaceHolderText();
	}

	public void AddCallbacks()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddRoomSeatsStateChangeCallback(this);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddAccountSetGameModeTypeChangeCallback(this);
		SingletonMonoBehaviour<GamepadManager>.singleton.AddPlayerButtonClickedCallbacks(this);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddSelfGamerInfoChangedCallback(this);
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.AddOwnerAccountIdChangedCallback(this);
		}
	}

	public void RemoveCallbacks()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemovePlayerButtonClickedCallbacks(this);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveRoomSeatsStateChangeCallback(this);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveAccountSetGameModeTypeChangeCallback(this);
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.RemoveOwnerAccountIdChangedCallback(this);
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveSelfGamerInfoChangedCallback(this);
		}
		if (waitingCharactersUiRoot != null)
		{
			waitingCharactersUiRoot.RemoveSelectedGamerChangedCallback(this);
		}
	}

	private void InitUiElements()
	{
		placeHolderCanvasGroup.alpha = 1f;
		playerIcon.alpha = 0f;
		characterNameText.color = new Color(characterNameText.color.r, characterNameText.color.g, characterNameText.color.b, 0f);
		isOwnerCanvasGroup.alpha = 0f;
		youCanvasGroup.alpha = 0f;
		youText.color = new Color(youText.color.r, youText.color.g, youText.color.b, 0f);
		p1Text.color = new Color(p1Text.color.r, p1Text.color.g, p1Text.color.b, 0f);
		p2Text.color = new Color(p2Text.color.r, p2Text.color.g, p2Text.color.b, 0f);
		p3Text.color = new Color(p3Text.color.r, p3Text.color.g, p3Text.color.b, 0f);
		p4Text.color = new Color(p4Text.color.r, p4Text.color.g, p4Text.color.b, 0f);
		if (aiDifficultyCanvasGroup != null)
		{
			aiDifficultyCanvasGroup.alpha = 0f;
			if (aiDifficultyEasy != null)
			{
				aiDifficultyEasy.color = new Color(aiDifficultyEasy.color.r, aiDifficultyEasy.color.g, aiDifficultyEasy.color.b, 0f);
			}
			if (aiDifficultyNormal != null)
			{
				aiDifficultyNormal.color = new Color(aiDifficultyNormal.color.r, aiDifficultyNormal.color.g, aiDifficultyNormal.color.b, 0f);
			}
			if (aiDifficultyHard != null)
			{
				aiDifficultyHard.color = new Color(aiDifficultyHard.color.r, aiDifficultyHard.color.g, aiDifficultyHard.color.b, 0f);
			}
		}
	}

	protected override void OnButtonDown(bool isSelected)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemPress(m_WaitingCharacter == null);
		}
		OnButtonDownImpl(isSelected);
	}

	protected override void OnRightButtonDown(bool isSelected)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemRightPress(m_WaitingCharacter == null);
		}
		OnButtonDownImpl(isSelected);
	}

	private void OnButtonDownImpl(bool isSelected)
	{
		PauseAllHoverAnim();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner && gamerInfo == null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && m_SpriteButton.pointerId == -2)
		{
			if (!m_IsButtonPressedDown)
			{
				PlaceHolderTransition(isClosed: true, animationTime);
			}
		}
		else if (!(gamerInfo == null) || !m_IsButtonPressedDown)
		{
			PressDownAnim();
		}
	}

	protected override void OnButtonUp(bool isSelected)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemRelease(m_WaitingCharacter == null);
		}
		OnButtonUpImpl(isSelected);
	}

	protected override void OnRightButtonUp(bool isSelected)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemRightRelease(m_WaitingCharacter == null);
		}
		OnButtonUpImpl(isSelected);
	}

	private void OnButtonUpImpl(bool isSelected)
	{
		if (!m_SpriteButton.isHovering)
		{
			KillAllHoverAnim();
			NarrowHoverMesh(0f);
			FadeInHoverMesh(0f);
			if (m_SpriteButton.pointerId == -1 && !m_IsButtonPressedDown)
			{
				PressUpAnim();
			}
			else if (m_SpriteButton.pointerId == -2 && !m_IsButtonPressedDown)
			{
				PressUpAnim();
			}
			return;
		}
		PlayAllHoverAnim();
		if (waitingCharacter != null)
		{
			if (m_SpriteButton.pointerId == -1)
			{
				if (!m_IsButtonPressedDown)
				{
					PickupWaitingCharacter();
					PressUpAnim();
				}
			}
			else if (m_SpriteButton.pointerId == -2)
			{
				PressUpAnim();
				if (waitingCharactersUiRoot.selectedGamerForMove == null)
				{
					ShowRoomMenu();
				}
			}
		}
		else if (m_SpriteButton.pointerId == -1)
		{
			if (!MoveSelectedToSlot() && !m_IsButtonPressedDown)
			{
				PressUpAnim();
			}
		}
		else
		{
			if (m_SpriteButton.pointerId != -2)
			{
				return;
			}
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
			{
				if (m_IsButtonPressedDown)
				{
					ChangePlaceHolderText(isClosed: false, animationTime);
					PlaceHolderTransition(isClosed: false, animationTime);
				}
				else
				{
					ChangePlaceHolderText(isClosed: true, animationTime);
				}
				ShowRoomMenu();
			}
			else if (!m_IsButtonPressedDown)
			{
				PressUpAnim();
			}
		}
	}

	private void OnButtonSubmit(bool isSelected)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemRelease(m_WaitingCharacter == null);
		}
		if (waitingCharacter != null)
		{
			PickupWaitingCharacter();
		}
		else
		{
			MoveSelectedToSlot();
		}
	}

	private void PickupWaitingCharacter()
	{
		Debug.LogFormat("[WaitingCharacterItem] PickupWaitingCharacter m_IsButtonPopUp: {0}", m_IsButtonPopUp);
		if (m_IsButtonPopUp)
		{
			waitingCharactersUiRoot.selectedGamerForMove = null;
			PopDownAnim();
		}
		else if (waitingCharactersUiRoot.selectedGamerForMove != null)
		{
			Debug.LogFormat("[WaitingCharacterItem] PickupWaitingCharacter selectedGamerForMove.indexInRoom: {0}, selectedGamerForMove.accountId: {1}, gamerInfo.indexInRoom: {2}, gamerInfo.accountId: {3}", waitingCharactersUiRoot.selectedGamerForMove.indexInRoom, waitingCharactersUiRoot.selectedGamerForMove.accountId, waitingCharacter.gamerInfo.indexInRoom, waitingCharacter.gamerInfo.accountId);
			PopDownAnim();
			if ((waitingCharactersUiRoot.selectedGamerForMove.indexInRoom >= 9 && waitingCharacter.gamerInfo.accountId == "AiClientId") || (waitingCharactersUiRoot.selectedGamerForMove.accountId == "AiClientId" && waitingCharacter.gamerInfo.indexInRoom >= 9))
			{
				Debug.Log("[WaitingCharacterItem] PickupWaitingCharacter unable to exchange position.");
			}
			else
			{
				MoveGamerRequestData moveGamerRequestData = default(MoveGamerRequestData);
				moveGamerRequestData.gamerIndex = waitingCharactersUiRoot.selectedGamerForMove.index;
				moveGamerRequestData.newRoomIndex = indexInRoom;
				Debug.LogFormat("[WaitingCharacterItem] PickupWaitingCharacter gamerIndex: {0}, newRoomIndex: {1}", moveGamerRequestData.gamerIndex, moveGamerRequestData.newRoomIndex);
				EventSender.SendClientToServerEvent(ServerEventId.ChangeRoomIndex, JsonUtility.ToJson(moveGamerRequestData));
			}
			waitingCharactersUiRoot.selectedGamerForMove = null;
		}
		else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner || SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Contains(waitingCharacter.gamerInfo))
		{
			waitingCharactersUiRoot.selectedGamerForMove = waitingCharacter.gamerInfo;
			PopUpAnim();
		}
	}

	private bool MoveSelectedToSlot()
	{
		Debug.Log("[WaitingCharacterItem] MoveSelectedToSlot");
		ShowMoveTip(show: false);
		GamerInfo gamerInfo = waitingCharactersUiRoot.selectedGamerForMove;
		if (gamerInfo != null)
		{
			if (gamerInfo.accountId == "AiClientId" && indexInRoom >= 9)
			{
				waitingCharactersUiRoot.selectedGamerForMove = null;
				return true;
			}
			MoveGamerRequestData moveGamerRequestData = default(MoveGamerRequestData);
			moveGamerRequestData.gamerIndex = gamerInfo.index;
			moveGamerRequestData.newRoomIndex = indexInRoom;
			Debug.LogFormat("[WaitingCharacterItem] MoveSelectedToSlot gamerIndex: {0}, newRoomIndex: {1}", moveGamerRequestData.gamerIndex, moveGamerRequestData.newRoomIndex);
			EventSender.SendClientToServerEvent(ServerEventId.ChangeRoomIndex, JsonUtility.ToJson(moveGamerRequestData));
			waitingCharactersUiRoot.selectedGamerForMove = null;
		}
		else
		{
			List<GamerInfo> allSelfGamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo;
			foreach (GamerInfo item in allSelfGamerInfo)
			{
				if (item.isFirstPlayer)
				{
					gamerInfo = item;
					break;
				}
			}
			if (gamerInfo != null)
			{
				MoveGamerRequestData moveGamerRequestData2 = default(MoveGamerRequestData);
				moveGamerRequestData2.gamerIndex = gamerInfo.index;
				moveGamerRequestData2.newRoomIndex = indexInRoom;
				Debug.LogFormat("[WaitingCharacterItem] MoveSelectedToSlot gamerIndex: {0}, newRoomIndex: {1}", moveGamerRequestData2.gamerIndex, moveGamerRequestData2.newRoomIndex);
				EventSender.SendClientToServerEvent(ServerEventId.ChangeRoomIndex, JsonUtility.ToJson(moveGamerRequestData2));
			}
		}
		return false;
	}

	private IEnumerator ShowMoveTipDelay()
	{
		yield return new WaitForSeconds(showMoveTipDelay);
		ShowMoveTip(show: true);
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		m_ShowMoveTipCoroutine = StartCoroutine(ShowMoveTipDelay());
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayCharacterItemHover(m_WaitingCharacter == null);
		}
		if (m_SpriteButton.isPressing)
		{
			FadeInHoverMesh(0.15f);
			if (m_SpriteButton.pointerId == -1)
			{
				PressDownAnim();
			}
			else if (m_SpriteButton.pointerId == -2 && !m_IsButtonPressedDown)
			{
				PlaceHolderTransition(isClosed: true, animationTime);
			}
		}
		else
		{
			FadeInHoverMesh(0f);
			ExpandHoverMesh();
		}
	}

	protected override void OnButtonExited(bool isSelected)
	{
		if (m_ShowMoveTipCoroutine != null)
		{
			StopCoroutine(m_ShowMoveTipCoroutine);
		}
		ShowMoveTip(show: false);
		if (!m_RaycastTarget.raycastTarget)
		{
			return;
		}
		if (m_SpriteButton.isPressing && m_SpriteButton.pointerId == -2)
		{
			if (!m_IsButtonPressedDown)
			{
				PlaceHolderTransition(isClosed: false, animationTime);
			}
		}
		else if (!m_IsButtonPressedDown)
		{
			PressUpAnim();
		}
		if (m_SpriteButton.isPressing)
		{
			FadeOutHoverMesh(0.15f);
		}
		else
		{
			NarrowHoverMesh(m_FadeInOutTime);
		}
	}

	public void PopUpAnim()
	{
		m_IsButtonPopUp = true;
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			if (waitingCharacter.waitingCharacterType == WaitingCharacterType.Spectator)
			{
				waitingCharactersUiRoot.spectatorUiRoot.SetAsFirstSibling();
			}
			else
			{
				waitingCharactersUiRoot.spectatorUiRoot.SetAsLastSibling();
			}
		}
		CreateWaitingCharacterItemMask();
		HelperUtil.KillTween(m_PopAnim);
		shadowTrans.SetParent(base.transform.parent.parent);
		m_PopAnim = DOTween.Sequence();
		m_PopAnim.Append(base.transform.DOLocalMoveZ(buttonPopUpMaxOffset, popUpTime));
		m_PopAnim.Join(m_ShadowMesh.material.DOFade(0f, popUpTime));
		m_PopAnim.Join(popUpShadow.DOFade(popUpShadowFarAlpha, popUpTime));
		m_PopAnim.Join(popUpShadow.rectTransform.DOLocalMove(popUpShadowFarPos, popUpTime));
		m_PopAnim.SetEase(popUpEase);
		m_PopAnim.OnComplete(delegate
		{
			m_PopAnim = DOTween.Sequence();
			m_PopAnim.Append(base.transform.DOLocalMoveZ(buttonPopUpMinOffset, popMaxToMinTime));
			m_PopAnim.Join(popUpShadow.DOFade(popUpShadowNearAlpha, popMaxToMinTime));
			m_PopAnim.Join(popUpShadow.rectTransform.DOLocalMove(popUpShadowNearPos, popMaxToMinTime));
			m_PopAnim.Append(base.transform.DOLocalMoveZ(buttonPopUpMaxOffset, popMinToMaxTime));
			m_PopAnim.Join(popUpShadow.DOFade(popUpShadowFarAlpha, popMinToMaxTime));
			m_PopAnim.Join(popUpShadow.rectTransform.DOLocalMove(popUpShadowFarPos, popMinToMaxTime));
			m_PopAnim.SetEase(popLoopEase);
			m_PopAnim.SetLoops(-1);
		});
	}

	public void PopDownAnim()
	{
		m_IsButtonPopUp = false;
		DestroyWaitingCharacterItemMask();
		HelperUtil.KillTween(m_PopAnim);
		m_PopAnim = DOTween.Sequence();
		m_PopAnim.Append(base.transform.DOLocalMoveZ(0f, popDownTime));
		m_PopAnim.Join(m_ShadowMesh.material.DOFade(1f, popDownTime));
		m_PopAnim.Join(popUpShadow.DOFade(0f, popDownTime));
		m_PopAnim.SetEase(popDownEase);
		m_PopAnim.OnComplete(delegate
		{
			if (shadowTrans != null && base.transform != null)
			{
				shadowTrans.SetParent(base.transform);
			}
		});
	}

	protected override void PressAnim(float scaleValue, Color color, bool isPressDown, Action onComplete = null, float animTime = 0.15f)
	{
		HelperUtil.KillTween(m_PressedSequence);
		m_PressedSequence = DOTween.Sequence();
		m_PressedSequence.Append(base.transform.DOScaleZ(scaleValue, animTime));
		m_PressedSequence.Join(mesh.material.DOColor(color, animTime));
		if (isPressDown)
		{
			if (hoverLeftMeshOffset > 0f)
			{
				m_PressedSequence.Join(hoverMeshLeft.DOLocalMoveX(m_HoverMeshLeftPosX + hoverLeftMeshOffset, animTime));
			}
			if (m_ShadowMesh != null && !m_IsButtonPopUp)
			{
				m_PressedSequence.Join(m_ShadowMesh.material.DOFade(shadowPressedAlpha, animTime));
			}
			if (m_ShadowImage != null && !m_IsButtonPopUp)
			{
				m_PressedSequence.Join(m_ShadowImage.DOFade(shadowPressedAlpha, animTime));
			}
		}
		else
		{
			if (hoverLeftMeshOffset > 0f)
			{
				m_PressedSequence.Join(hoverMeshLeft.DOLocalMoveX(m_HoverMeshLeftPosX, animTime));
			}
			if (m_ShadowMesh != null && !m_IsButtonPopUp)
			{
				m_PressedSequence.Join(m_ShadowMesh.material.DOFade(shadowNormalAlpha, animTime));
			}
			if (m_ShadowImage != null && !m_IsButtonPopUp)
			{
				m_PressedSequence.Join(m_ShadowImage.DOFade(shadowNormalAlpha, animTime));
			}
		}
		m_PressedSequence.OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	bool IGamerMenuHandler.OnGamerMenu()
	{
		if (waitingCharactersUiRoot != null && waitingCharactersUiRoot.selectedGamerForMove != null)
		{
			return false;
		}
		ShowRoomMenu(isFromJoystick: true);
		return true;
	}

	private void ShowRoomMenu(bool isFromJoystick = false)
	{
		if (gamerInfo == null && SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1])
			{
				EventSender.SendClientToServerEvent(ServerEventId.OpenSeat, indexInRoom.ToString());
				m_IsButtonPressedDown = false;
			}
			else
			{
				EventSender.SendClientToServerEvent(ServerEventId.CloseSeat, indexInRoom.ToString());
				m_IsButtonPressedDown = true;
			}
		}
		waitingCharactersUiRoot.ShowRoomMenu(this, GetAllNeedShowItemTypes(), IsCharacterItemInTopHalf(), isFromJoystick, base.transform.position, roomMenuOffset);
	}

	private List<RoomMenuItem.RoomMenuItemData> GetAllNeedShowItemTypes()
	{
		List<RoomMenuItem.RoomMenuItemData> list = new List<RoomMenuItem.RoomMenuItemData>();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
		{
			if (gamerInfo != null)
			{
				if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Contains(gamerInfo))
				{
					if (!HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
					{
						if (gamerInfo.indexInRoom < 9)
						{
							if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
							{
								bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator;
								list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
							}
						}
						else
						{
							bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxCharacterNum;
							list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToPlayer, enableItem));
						}
					}
					else
					{
						bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1 && !GlobalVariables.kTeam1RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam1, enableItem));
						enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2 && !GlobalVariables.kTeam2RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam2, enableItem));
						if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
						{
							enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator && !GlobalVariables.kSpectatorRoomIndexArray.Contains(gamerInfo.indexInRoom);
							list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
						}
					}
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.RemoveGamer, !gamerInfo.isFirstPlayer));
				}
				else if (gamerInfo.accountId == "AiClientId")
				{
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.EasyAi, gamerInfo.aiDifficulty != GlobalVariables.AiDifficulty.Easy));
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.NormalAi, gamerInfo.aiDifficulty != GlobalVariables.AiDifficulty.Normal));
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.HardAi, gamerInfo.aiDifficulty != GlobalVariables.AiDifficulty.Hard));
					if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
					{
						bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1 && !GlobalVariables.kTeam1RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam1, enableItem));
						enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2 && !GlobalVariables.kTeam2RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam2, enableItem));
					}
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.RemoveGamer, enableItem: true));
				}
				else
				{
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.AddFriend, NeedShowAddFriendMenuItem()));
					if (!HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
					{
						if (gamerInfo.indexInRoom < 9)
						{
							if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
							{
								bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator;
								list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
							}
						}
						else
						{
							bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxCharacterNum;
							list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToPlayer, enableItem));
						}
					}
					else
					{
						bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1 && !GlobalVariables.kTeam1RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam1, enableItem));
						enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2 && !GlobalVariables.kTeam2RoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam2, enableItem));
						if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
						{
							enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator && !GlobalVariables.kSpectatorRoomIndexArray.Contains(gamerInfo.indexInRoom);
							list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
						}
					}
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.ChangeOwner, enableItem: true));
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.RemoveAccount, enableItem: true));
				}
			}
		}
		else if (gamerInfo != null)
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Contains(gamerInfo))
			{
				if (!HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
				{
					if (gamerInfo.indexInRoom < 9)
					{
						if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
						{
							bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator;
							list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
						}
					}
					else
					{
						bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxCharacterNum;
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToPlayer, enableItem));
					}
				}
				else
				{
					bool enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1 && !GlobalVariables.kTeam1RoomIndexArray.Contains(gamerInfo.indexInRoom);
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam1, enableItem));
					enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2 && !GlobalVariables.kTeam2RoomIndexArray.Contains(gamerInfo.indexInRoom);
					list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToTeam2, enableItem));
					if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
					{
						enableItem = SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator && !GlobalVariables.kSpectatorRoomIndexArray.Contains(gamerInfo.indexInRoom);
						list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.MoveToSpectator, enableItem));
					}
				}
				list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.RemoveGamer, !gamerInfo.isFirstPlayer));
			}
			else if (gamerInfo.accountId != "AiClientId")
			{
				list.Add(new RoomMenuItem.RoomMenuItemData(RoomMenuItem.RoomMenuItemType.AddFriend, NeedShowAddFriendMenuItem()));
			}
		}
		return list;
	}

	private int GetGamerLocalId()
	{
		if (m_WaitingCharacter == null || m_WaitingCharacter.gamerInfo == null)
		{
			return -1;
		}
		if (!SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Contains(waitingCharacter))
		{
			return -1;
		}
		return m_WaitingCharacter.gamerInfo.localId;
	}

	private bool IsSelectLocalCharacter()
	{
		if (waitingCharacter == null)
		{
			return false;
		}
		return waitingCharacter.accountId == SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId;
	}

	private void UpdatePlayerIndicator(bool isFadeIn)
	{
		if (isFadeIn)
		{
			if (!(m_GamerInfo == null) && m_GamerInfo.localIndex != 0)
			{
				HelperUtil.KillTween(m_PlayerIndicatorFade);
				m_PlayerIndicatorFade = youCanvasGroup.DOFade(1f, animationTime);
				if (m_GamerInfo.localIndex == 1 && SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count == 1)
				{
					m_PlayerIndicatorState.SetPlayerIndicatorState(1);
				}
				else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count > 1)
				{
					m_PlayerIndicatorState.SetPlayerIndicatorState((int)Mathf.Pow(2f, m_GamerInfo.localIndex));
				}
				HelperUtil.KillTween(m_PlayerIndicatorTransition);
				m_PlayerIndicatorTransition = DOTween.Sequence();
				m_PlayerIndicatorTransition.Append(youText.DOFade(m_PlayerIndicatorState.GetPlayerIndicatorState(1), animationTime));
				m_PlayerIndicatorTransition.Join(p1Text.DOFade(m_PlayerIndicatorState.GetPlayerIndicatorState(2), animationTime));
				m_PlayerIndicatorTransition.Join(p2Text.DOFade(m_PlayerIndicatorState.GetPlayerIndicatorState(4), animationTime));
				m_PlayerIndicatorTransition.Join(p3Text.DOFade(m_PlayerIndicatorState.GetPlayerIndicatorState(8), animationTime));
				m_PlayerIndicatorTransition.Join(p4Text.DOFade(m_PlayerIndicatorState.GetPlayerIndicatorState(16), animationTime));
			}
		}
		else
		{
			HelperUtil.KillTween(m_PlayerIndicatorFade);
			m_PlayerIndicatorFade = youCanvasGroup.DOFade(0f, animationTime);
		}
	}

	private void PlaceHolderTransition(bool isClosed, float time)
	{
		HelperUtil.KillTween(m_PlaceHolderTransition);
		m_PlaceHolderTransition = DOTween.Sequence();
		m_PlaceHolderTransition.Append(m_MeshRenderer.material.DOColor(isClosed ? closedColor : placeHolderColor, time));
		m_PlaceHolderTransition.Join(base.transform.DOScaleZ(isClosed ? closedZScale : 1f, time));
		if (m_ShadowImage != null)
		{
			m_PlaceHolderTransition.Join(m_ShadowImage.DOFade(isClosed ? closedShadowAlpha : shadowNormalAlpha, time));
		}
		if (m_ShadowMesh != null)
		{
			m_PlaceHolderTransition.Join(m_ShadowMesh.material.DOFade(isClosed ? closedShadowAlpha : shadowNormalAlpha, time));
		}
	}

	private void ChangePlaceHolderText(bool isClosed, float time)
	{
		HelperUtil.KillTween(m_PlaceHolderTextTransition);
		m_PlaceHolderTextTransition = DOTween.Sequence();
		m_PlaceHolderTextTransition.Append(placeHolder.DOFade((!isClosed) ? 1 : 0, time));
		m_PlaceHolderTextTransition.Join(closedText.DOFade(isClosed ? 1 : 0, time));
	}

	private void FadePlayerInfo(float alpha, float time, Action onCompleteCallback = null)
	{
		HelperUtil.KillTween(m_PlayerInfoFade);
		m_PlayerInfoFade = DOTween.Sequence();
		m_PlayerInfoFade.Append(characterNameText.DOFade(alpha, time));
		m_PlayerInfoFade.Join(playerIcon.DOFade(alpha, time));
		m_PlayerInfoFade.Join(placeHolderCanvasGroup.DOFade(1f - alpha, time));
		m_PlayerInfoFade.OnComplete(delegate
		{
			if (onCompleteCallback != null)
			{
				onCompleteCallback();
			}
		});
	}

	private void FadeInPlayerInfo(float time)
	{
		FadePlayerInfo(1f, time);
	}

	private void FadeOutPlayerInfo(float time, Action onCompleteCallback = null)
	{
		FadePlayerInfo(0f, time, onCompleteCallback);
	}

	private void FadeOwnerIcon(float alpha, float time)
	{
		HelperUtil.KillTween(m_OwnerChangeTweener);
		m_OwnerChangeTweener = isOwnerCanvasGroup.DOFade(alpha, time);
	}

	private void UpdateAiDifficultyIcon(bool isShow, float alpha, float time)
	{
		if (!(aiDifficultyCanvasGroup == null) && !(aiDifficultyEasy == null) && !(aiDifficultyNormal == null) && !(aiDifficultyHard == null))
		{
			HelperUtil.KillTween(m_AiDifficultyIconFade);
			m_AiDifficultyIconFade = aiDifficultyCanvasGroup.DOFade(alpha, time);
			if (isShow)
			{
				AiDifficultyIconTransition(animationTime);
			}
		}
	}

	private void AiDifficultyIconTransition(float time)
	{
		if (!(gamerInfo == null))
		{
			HelperUtil.KillTween(m_AiDifficultyTransition);
			m_AiDifficultyTransition = DOTween.Sequence();
			switch (gamerInfo.aiDifficulty)
			{
			case GlobalVariables.AiDifficulty.Easy:
				aiDifficultyEasy.gameObject.SetActive(value: true);
				aiDifficultyNormal.gameObject.SetActive(value: false);
				aiDifficultyHard.gameObject.SetActive(value: false);
				m_AiDifficultyTransition.Append(aiDifficultyEasy.DOFade(1f, time));
				m_AiDifficultyTransition.Join(aiDifficultyNormal.DOFade(0f, time));
				m_AiDifficultyTransition.Join(aiDifficultyHard.DOFade(0f, time));
				break;
			case GlobalVariables.AiDifficulty.Normal:
				aiDifficultyEasy.gameObject.SetActive(value: false);
				aiDifficultyNormal.gameObject.SetActive(value: true);
				aiDifficultyHard.gameObject.SetActive(value: false);
				m_AiDifficultyTransition.Append(aiDifficultyEasy.DOFade(0f, time));
				m_AiDifficultyTransition.Join(aiDifficultyNormal.DOFade(1f, time));
				m_AiDifficultyTransition.Join(aiDifficultyHard.DOFade(0f, time));
				break;
			case GlobalVariables.AiDifficulty.Hard:
				aiDifficultyEasy.gameObject.SetActive(value: false);
				aiDifficultyNormal.gameObject.SetActive(value: false);
				aiDifficultyHard.gameObject.SetActive(value: true);
				m_AiDifficultyTransition.Append(aiDifficultyEasy.DOFade(0f, time));
				m_AiDifficultyTransition.Join(aiDifficultyNormal.DOFade(0f, time));
				m_AiDifficultyTransition.Join(aiDifficultyHard.DOFade(1f, time));
				break;
			}
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartCoroutine(ChangeSize());
		}
	}

	private IEnumerator ChangeSize()
	{
		if (m_AiDifficultyBoxContentSizeFitter != null)
		{
			m_AiDifficultyBoxContentSizeFitter.enabled = false;
		}
		yield return null;
		if (m_AiDifficultyBoxContentSizeFitter != null)
		{
			m_AiDifficultyBoxContentSizeFitter.enabled = true;
		}
		yield return null;
	}

	private void UpdatePlaceHolderText()
	{
		if (m_IndexInRoom > 8)
		{
			placeHolderLocalize.SetTerm("Lobby/SPECTATOR");
		}
		else
		{
			placeHolderLocalize.SetTerm("Lobby/PLAYER");
		}
	}

	private bool IsCharacterItemInTopHalf()
	{
		if ((m_IndexInRoom > 0 && m_IndexInRoom <= 4) || (m_IndexInRoom > 8 && m_IndexInRoom <= 10))
		{
			return true;
		}
		if ((m_IndexInRoom > 4 && m_IndexInRoom <= 8) || (m_IndexInRoom > 10 && m_IndexInRoom <= 12))
		{
			return false;
		}
		return true;
	}

	private void CreateWaitingCharacterItemMask()
	{
		DestroyWaitingCharacterItemMask();
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "roomsceneui3d";
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			createUiItemTask.assetName = "WaitingCharacterItemMask_LocalGame";
		}
		else
		{
			createUiItemTask.assetName = "WaitingCharacterItemMask_OnlineGame";
		}
		createUiItemTask.uiType = UiType._3D;
		Transform parent = base.transform.parent;
		createUiItemTask.parentTransform = parent.parent;
		waitingCharactersUiRoot.waitingCharacterItemMask = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		WaitingCharacterItemMask component = waitingCharactersUiRoot.waitingCharacterItemMask.GetComponent<WaitingCharacterItemMask>();
		component.waitingCharacterItem = this;
		waitingCharactersUiRoot.waitingCharacterItemMask.transform.SetSiblingIndex(parent.GetSiblingIndex());
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && waitingCharactersUiRoot.spectatorInvite != null)
		{
			waitingCharactersUiRoot.spectatorInvite.DisableRaycastTarget();
		}
		SingletonMonoBehaviour<MenuUiRoot>.singleton.teamInfoUiRoot.GetComponent<CanvasGroup>().blocksRaycasts = false;
	}

	private void DestroyWaitingCharacterItemMask()
	{
		if (waitingCharactersUiRoot != null && waitingCharactersUiRoot.waitingCharacterItemMask != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(waitingCharactersUiRoot.waitingCharacterItemMask);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && waitingCharactersUiRoot.spectatorInvite != null)
		{
			waitingCharactersUiRoot.spectatorInvite.EnableRaycastTarget();
		}
		SingletonMonoBehaviour<MenuUiRoot>.singleton.teamInfoUiRoot.GetComponent<CanvasGroup>().blocksRaycasts = true;
	}

	public void ResetItem()
	{
		waitingCharactersUiRoot.selectedGamerForMove = null;
		PopDownAnim();
	}

	public bool IsSubmitable()
	{
		if (waitingCharacter == null)
		{
			return true;
		}
		return SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner || SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Contains(waitingCharacter.gamerInfo);
	}

	public void BlockSpectatorSlots(bool block)
	{
		if (indexInRoom > 8)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1])
			{
				PlaceHolderTransition(block, animationTime);
			}
			FadeOutHoverMesh(animationTime);
			NarrowHoverMesh(animationTime);
			m_RaycastTarget.raycastTarget = !block;
		}
	}

	private bool NeedShowAddFriendMenuItem()
	{
		bool result = true;
		string text = string.Empty;
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.indexInRoom == indexInRoom)
			{
				text = gamerInfo.accountId;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			for (int j = 0; j < PlayerFriendsManager.singleton.friendsList.Count; j++)
			{
				FriendInfo friendInfo = PlayerFriendsManager.singleton.friendsList[j];
				if (friendInfo.id == text)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void UpdatePlayerInfoLayout(WaitingCharacter character)
	{
		if (m_WaitingCharacter == null || m_WaitingCharacter.gamerInfo == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			m_CharacterNameAutoStrText.text = HelperUtil.GetDisplayName(waitingCharacter);
		}
		else
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton == null)
			{
				return;
			}
			float num = maxNameLength;
			bool flag = m_WaitingCharacter.gamerInfo.accountId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId && m_WaitingCharacter.gamerInfo.localIndex == 1;
			if (m_GamerInfo.controlGained)
			{
				if (flag)
				{
					float width = m_CharacterNameAutoStrText.GetWidth(character.characterName);
					float num2 = Mathf.Min(width, num);
					m_NameBoxRectTrans.sizeDelta = new Vector2(num2, m_NameBoxRectTrans.sizeDelta.y);
					m_OwnerBoxRectTrans.anchoredPosition = new Vector2(num2 * m_NameBoxRectTrans.localScale.x, m_OwnerBoxRectTrans.anchoredPosition.y);
				}
				else
				{
					num += (m_OwnerBoxRectTrans.sizeDelta.x - playerNameOffset) * m_OwnerBoxRectTrans.localScale.x / m_NameBoxRectTrans.localScale.x;
					m_NameBoxRectTrans.sizeDelta = new Vector2(num, m_NameBoxRectTrans.sizeDelta.y);
				}
			}
			else if (flag)
			{
				num += m_OwnerBoxRectTrans.sizeDelta.x / m_NameBoxRectTrans.localScale.x;
				float width2 = m_CharacterNameAutoStrText.GetWidth(character.characterName);
				float num3 = Mathf.Min(width2, num);
				m_NameBoxRectTrans.sizeDelta = new Vector2(num3, m_NameBoxRectTrans.sizeDelta.y);
				m_OwnerBoxRectTrans.anchoredPosition = new Vector2(num3 * m_NameBoxRectTrans.localScale.x, m_OwnerBoxRectTrans.anchoredPosition.y);
			}
			else
			{
				num += (m_OwnerBoxRectTrans.sizeDelta.x + youBoxRectTrans.sizeDelta.x) / m_NameBoxRectTrans.localScale.x;
				m_NameBoxRectTrans.sizeDelta = new Vector2(num, m_NameBoxRectTrans.sizeDelta.y);
			}
			m_CharacterNameAutoStrText.ForceDirty();
			m_CharacterNameAutoStrText.text = HelperUtil.GetDisplayName(waitingCharacter);
		}
	}

	private void ShowMoveTip(bool show)
	{
		if (show)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1])
			{
				return;
			}
			if (waitingCharacter != null)
			{
				if (waitingCharactersUiRoot.selectedGamerForMove != null && waitingCharacter.gamerInfo.indexInRoom != waitingCharactersUiRoot.selectedGamerForMove.indexInRoom)
				{
					if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
					{
						CreateMoveTip(switchPositionLocalizeKey);
					}
					else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
					{
						CreateMoveTip(switchPositionLocalizeKey);
					}
					else if (waitingCharacter.gamerInfo.controlGained)
					{
						CreateMoveTip(switchPositionLocalizeKey);
					}
				}
			}
			else
			{
				CreateMoveTip(moveTipLocalizeKey);
			}
		}
		else
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.DestroyMoveTip();
		}
	}

	private void CreateMoveTip(string localizeKey)
	{
		if (!(SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo != null))
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "MoveTip";
			createUiItemTask.parentTransform = base.transform.parent.parent;
			createUiItemTask.uiType = UiType._3D;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo.transform.position = moveTipTrans.position;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo.transform.rotation = moveTipTrans.rotation;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.moveTipGo.GetComponent<TipText>().localizeCom.SetTerm(localizeKey);
		}
	}

	void WaitingCharacter.IWaitingCharacterNameChangedCallbacks.OnWaitingCharacterNameChanged(WaitingCharacter waitingCharacter)
	{
		UpdatePlayerInfoLayout(waitingCharacter);
	}

	void GamepadManager.IPlayerButtonClickedCallbacks.OnPlayerButtonClicked(int rewiredPlayerId, bool isPopupButtonSupported)
	{
		if (isPopupButtonSupported && rewiredPlayerId != 0)
		{
			int gamerLocalId = GetGamerLocalId();
			if (gamerLocalId >= 0 && gamerLocalId == rewiredPlayerId && m_UiShake != null)
			{
				m_UiShake.Shake();
			}
		}
	}

	void StaticGameInfo.IRoomSeatsStateChangedCallbacks.OnRoomSeatsStateChanged(RoomSeatsState roomSeatsState)
	{
		bool flag = (m_IsButtonPressedDown = roomSeatsState[indexInRoom - 1]);
		Debug.LogFormat("[WaitingCharacterItem] OnRoomSeatsStateChanged isCloseSeat: {0}", flag);
		if (!flag)
		{
			if (m_WaitingCharacter == null)
			{
				PlaceHolderTransition(isClosed: false, animationTime);
				ChangePlaceHolderText(isClosed: false, animationTime);
			}
		}
		else
		{
			PlaceHolderTransition(isClosed: true, animationTime);
			ChangePlaceHolderText(isClosed: true, animationTime);
		}
	}

	void NetworkInfoManager.IOwnerAccountIdChangedCallback.OnOwnerAccountIdChanged(string ownerAccountId)
	{
		UpdatePlayerInfoLayout(waitingCharacter);
		if (m_WaitingCharacter != null && m_WaitingCharacter.gamerInfo.accountId == ownerAccountId && m_WaitingCharacter.gamerInfo.localIndex == 1)
		{
			FadeOwnerIcon(1f, animationTime);
		}
		else
		{
			FadeOwnerIcon(0f, animationTime);
		}
	}

	void WaitingCharactersUiRoot.ISelectedGamerForMoveChanged.OnSelectedGamerChanged(GamerInfo newSelectedGamerInfo)
	{
		bool flag = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1];
		if (newSelectedGamerInfo == null || waitingCharacter == null)
		{
			if (flag)
			{
				PlaceHolderTransition(isClosed: true, animationTime);
				ChangePlaceHolderText(isClosed: true, animationTime);
			}
			else if (m_RaycastTarget.raycastTarget)
			{
				PopDownAnim();
			}
		}
		else if (waitingCharacter.gamerInfo == newSelectedGamerInfo)
		{
			PopUpAnim();
		}
		else if (flag)
		{
			PlaceHolderTransition(isClosed: true, animationTime);
			ChangePlaceHolderText(isClosed: true, animationTime);
		}
		else if (m_RaycastTarget.raycastTarget)
		{
			PopDownAnim();
		}
	}

	void GamerInfo.IAiDifficultyChangedCallback.OnAiDifficultyChanged(GamerInfo info)
	{
		if (gamerInfo == info && info.accountId == "AiClientId")
		{
			AiDifficultyIconTransition(animationTime);
		}
	}

	void GamerInfo.IAccountIdChangedCallback.OnAccountIdAssigned(GamerInfo info)
	{
		if (m_GamerInfo.accountId == "AiClientId")
		{
			UpdatePlayerIndicator(isFadeIn: false);
			UpdateAiDifficultyIcon(isShow: true, 1f, animationTime);
			return;
		}
		if (m_GamerInfo != null)
		{
			if (m_GamerInfo.controlGained)
			{
				UpdatePlayerIndicator(isFadeIn: true);
			}
			else
			{
				UpdatePlayerIndicator(isFadeIn: false);
			}
		}
		else
		{
			UpdatePlayerIndicator(isFadeIn: false);
		}
		UpdateAiDifficultyIcon(isShow: false, 0f, animationTime);
	}

	void GamerInfo.IControlGainedChangedCallbacks.OnControlGainedChanged(GamerInfo info)
	{
		if (info == m_GamerInfo)
		{
			UiHelperUtility.NavigateToTarget(base.gameObject);
		}
	}

	void GamerInfoManager.ISelfGamerInfoChangedCallback.OnSelfGamerInfoCountChanged(int count)
	{
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo[i];
			if (gamerInfo == m_GamerInfo)
			{
				UpdatePlayerIndicator(isFadeIn: true);
			}
		}
	}

	void GamerInfo.ILocalIndexChangedCallback.OnLocalIndexChanged(GamerInfo gamerInfo)
	{
		if (gamerInfo == m_GamerInfo)
		{
			UpdatePlayerIndicator(isFadeIn: true);
		}
		FadeOwnerIcon((gamerInfo.localIndex == 1) ? 1 : 0, animationTime);
	}

	void StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks.OnAccountSetGameModeTypeChanged(GlobalVariables.GameModeType oriGameModeType, GlobalVariables.GameModeType gameModeType)
	{
		waitingCharactersUiRoot.selectedGamerForMove = null;
		PopDownAnim();
		UpdatePlaceHolderText();
	}

	void OtherGamerInfoManager.ISelfAccountPortraitChangedCallbacks.OnSelfAccountPortraitChanged()
	{
		Debug.LogFormat("[WaitingCharacterItem] self accountPortraitImage successfully set, this:{0}", this);
		try
		{
			accountPortraitImage.sprite = SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.selfPortraitData.sprite;
		}
		catch (Exception arg)
		{
			Debug.LogError($"[WaitingCharacterItem] OnSelfAccountPortraitChanged exception:{arg}");
		}
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		if (EventSystem.current.currentSelectedGameObject != base.gameObject)
		{
			return false;
		}
		if (waitingCharactersUiRoot.selectedGamerForMove != null)
		{
			return false;
		}
		if (waitingCharacter == null)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
			{
				return false;
			}
			return SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner;
		}
		List<RoomMenuItem.RoomMenuItemData> allNeedShowItemTypes = GetAllNeedShowItemTypes();
		return allNeedShowItemTypes.Count > 0;
	}

	string GamepadIconHintSetting.IDescriptionGetter.GetDescription()
	{
		if (waitingCharacter == null)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
			{
				return "Hint/Menu";
			}
			if (!SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
			{
				return "Hint/Menu";
			}
			return SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[indexInRoom - 1] ? "Hint/Open Slot" : "Hint/Ban Slot";
		}
		return "Hint/Menu";
	}
}
