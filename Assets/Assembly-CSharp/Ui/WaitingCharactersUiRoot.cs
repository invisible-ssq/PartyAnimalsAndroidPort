using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Network;
using UnityEngine;

namespace Ui;

public class WaitingCharactersUiRoot : MonoBehaviour, StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks, GamerInfoManager.IGamerInfoCallbacks, GamerInfo.IIndexInRoomChangedCallback, IEventHandler<ClientEventId>
{
	public interface ISelectedGamerForMoveChanged
	{
		void OnSelectedGamerChanged(GamerInfo newSelectedGamerInfo);
	}

	public Transform spectatorUiRoot;

	public CanvasGroup teamCharacterUiRootCG;

	public CanvasGroup soloCharacterUiRootCG;

	public RoomSceneBaseCharacterUiRoot teamCharacterUiRoot;

	public RoomSceneBaseCharacterUiRoot soloCharacterUiRoot;

	public AddGamerInRoom team1AddBot;

	public AddGamerInRoom team1Invite;

	public AddGamerInRoom team2AddBot;

	public AddGamerInRoom team2Invite;

	public AddGamerInRoom soloAddBot;

	public AddGamerInRoom soloInvite;

	public AddGamerInRoom spectatorInvite;

	public const float animationTime = 0.15f;

	public float normalMaskAlpha = 0.5f;

	private Sequence m_FadeUiRoot;

	private AddGamerInRoomNetworkEntity m_Team1AddBotNetworkEntity;

	private AddGamerInRoomNetworkEntity m_Team1InviteNetworkEntity;

	private AddGamerInRoomNetworkEntity m_Team2AddBotNetworkEntity;

	private AddGamerInRoomNetworkEntity m_Team2InviteNetworkEntity;

	private AddGamerInRoomNetworkEntity m_SoloAddBotNetworkEntity;

	private AddGamerInRoomNetworkEntity m_SoloInviteNetworkEntity;

	private AddGamerInRoomNetworkEntity m_SpectatorInviteNetworkEntity;

	private List<AddGamerInRoomNetworkEntity> m_AddGamerInRoomNetworkEntities;

	private GamerInfo m_SelectedGamerForMove;

	public List<WaitingCharacterItem> spectatorItemList = new List<WaitingCharacterItem>();

	private HashSet<ISelectedGamerForMoveChanged> m_SelectedGamerChangedCallbacks = new HashSet<ISelectedGamerForMoveChanged>();

	private RoomMenu m_RoomMenu;

	public CanvasGroup roomMenuMask { get; set; }

	public WaitingSceneUiRoot waitingSceneUiRoot { get; set; }

	public GameObject waitingCharacterItemMask { get; set; }

	public GamerInfo selectedGamerForMove
	{
		get
		{
			return m_SelectedGamerForMove;
		}
		set
		{
			if (!(m_SelectedGamerForMove != value))
			{
				return;
			}
			if (m_SelectedGamerForMove != null)
			{
				m_SelectedGamerForMove.RemoveIndexInRoomChangedCallback(this);
			}
			if (value != null)
			{
				value.AddIndexInRoomChangedCallback(this);
			}
			else
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.DestroyMoveTip();
			}
			m_SelectedGamerForMove = value;
			bool block = m_SelectedGamerForMove != null && m_SelectedGamerForMove.accountId == "AiClientId";
			for (int i = 0; i < spectatorItemList.Count; i++)
			{
				WaitingCharacterItem waitingCharacterItem = spectatorItemList[i];
				waitingCharacterItem.BlockSpectatorSlots(block);
			}
			foreach (ISelectedGamerForMoveChanged selectedGamerChangedCallback in m_SelectedGamerChangedCallbacks)
			{
				selectedGamerChangedCallback.OnSelectedGamerChanged(m_SelectedGamerForMove);
			}
		}
	}

	public void AddSelectedGamerChangedCallback(ISelectedGamerForMoveChanged callback)
	{
		m_SelectedGamerChangedCallbacks.Add(callback);
	}

	public void RemoveSelectedGamerChangedCallback(ISelectedGamerForMoveChanged callback)
	{
		m_SelectedGamerChangedCallbacks.Remove(callback);
	}

	private void Start()
	{
		m_AddGamerInRoomNetworkEntities = new List<AddGamerInRoomNetworkEntity>();
		if (team1AddBot != null)
		{
			m_Team1AddBotNetworkEntity = team1AddBot.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_Team1AddBotNetworkEntity);
		}
		if (team1Invite != null)
		{
			m_Team1InviteNetworkEntity = team1Invite.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_Team1InviteNetworkEntity);
		}
		if (team2AddBot != null)
		{
			m_Team2AddBotNetworkEntity = team2AddBot.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_Team2AddBotNetworkEntity);
		}
		if (team2Invite != null)
		{
			m_Team2InviteNetworkEntity = team2Invite.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_Team2InviteNetworkEntity);
		}
		if (soloAddBot != null)
		{
			m_SoloAddBotNetworkEntity = soloAddBot.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_SoloAddBotNetworkEntity);
		}
		if (soloInvite != null)
		{
			m_SoloInviteNetworkEntity = soloInvite.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_SoloInviteNetworkEntity);
		}
		if (spectatorInvite != null)
		{
			m_SpectatorInviteNetworkEntity = spectatorInvite.GetComponent<AddGamerInRoomNetworkEntity>();
			m_AddGamerInRoomNetworkEntities.Add(m_SpectatorInviteNetworkEntity);
		}
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	private void OnDisable()
	{
		selectedGamerForMove = null;
		if (m_RoomMenu != null)
		{
			m_RoomMenu.DestroyRoomMenu();
		}
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_FadeUiRoot);
		RemoveCallbacks();
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	public void RemoveCallbacks()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveAccountSetGameModeTypeChangeCallback(this);
		}
		if (selectedGamerForMove != null)
		{
			selectedGamerForMove.RemoveIndexInRoomChangedCallback(this);
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
		}
		if (teamCharacterUiRoot != null)
		{
			teamCharacterUiRoot.RemoveCallbacks();
		}
		if (soloCharacterUiRoot != null)
		{
			soloCharacterUiRoot.RemoveCallbacks();
		}
		if (m_AddGamerInRoomNetworkEntities == null)
		{
			return;
		}
		for (int i = 0; i < m_AddGamerInRoomNetworkEntities.Count; i++)
		{
			AddGamerInRoomNetworkEntity addGamerInRoomNetworkEntity = m_AddGamerInRoomNetworkEntities[i];
			if (addGamerInRoomNetworkEntity != null)
			{
				addGamerInRoomNetworkEntity.RemoveCallbacks();
			}
		}
	}

	public void AddCallbacks()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddAccountSetGameModeTypeChangeCallback(this);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
		teamCharacterUiRoot.AddCallbacks();
		soloCharacterUiRoot.AddCallbacks();
		for (int i = 0; i < m_AddGamerInRoomNetworkEntities.Count; i++)
		{
			AddGamerInRoomNetworkEntity addGamerInRoomNetworkEntity = m_AddGamerInRoomNetworkEntities[i];
			if (addGamerInRoomNetworkEntity != null)
			{
				addGamerInRoomNetworkEntity.AddCallbacks();
			}
		}
	}

	public void Init()
	{
		teamCharacterUiRootCG.blocksRaycasts = false;
		soloCharacterUiRootCG.blocksRaycasts = false;
		ShowUiByGameModeType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		teamCharacterUiRoot.Init();
		soloCharacterUiRoot.Init();
		for (int i = 0; i < m_AddGamerInRoomNetworkEntities.Count; i++)
		{
			AddGamerInRoomNetworkEntity addGamerInRoomNetworkEntity = m_AddGamerInRoomNetworkEntities[i];
			if (addGamerInRoomNetworkEntity != null)
			{
				addGamerInRoomNetworkEntity.Init();
			}
		}
	}

	public void ResetUi()
	{
		teamCharacterUiRoot.ResetUi();
		soloCharacterUiRoot.ResetUi();
	}

	private void FadeInMask()
	{
		if (roomMenuMask != null)
		{
			roomMenuMask.DOFade(normalMaskAlpha, 0.15f);
		}
	}

	public void FadeOutMask()
	{
		if (roomMenuMask != null)
		{
			roomMenuMask.DOFade(0f, 0.15f).OnComplete(delegate
			{
				Object.Destroy(roomMenuMask.gameObject);
			});
		}
	}

	public void ShowRoomMenu(WaitingCharacterItem waitingCharacterItem, List<RoomMenuItem.RoomMenuItemData> allNeedShowItemData, bool isTop, bool isFromJoystick, Vector3 itemPosition, float roomMenuOffset)
	{
		if (allNeedShowItemData == null)
		{
			return;
		}
		Debug.LogFormat("[WaitingCharactersUiRoot] ShowRoomMenu count:{0}", allNeedShowItemData.Count);
		if (allNeedShowItemData.Count > 0)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "RoomMenu";
			createUiItemTask.assetName = "RoomMenu";
			createUiItemTask.parentTransform = base.transform;
			createUiItemTask.uiType = UiType._3D;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_RoomMenu = gameObject.GetComponent<RoomMenu>();
			m_RoomMenu.isTop = isTop;
			Vector3 vector;
			if (isFromJoystick)
			{
				vector = itemPosition;
			}
			else
			{
				Ray ray = SingletonMonoBehaviour<MenuUiRoot>.singleton.uiCamera.ScreenPointToRay(KMInput.mousePosition);
				vector = ((!Physics.Raycast(ray, out var hitInfo)) ? itemPosition : hitInfo.point);
			}
			m_RoomMenu.transform.position = vector + base.transform.forward * roomMenuOffset;
			m_RoomMenu.indexInRoom = waitingCharacterItem.indexInRoom;
			m_RoomMenu.waitingCharacter = waitingCharacterItem.waitingCharacter;
			m_RoomMenu.waitingCharactersUiRoot = waitingCharacterItem.waitingCharactersUiRoot;
			m_RoomMenu.waitingCharactersUiRoot.ShowRoomMenuMask(m_RoomMenu);
			gameObject.transform.SetAsLastSibling();
			for (int i = 0; i < allNeedShowItemData.Count; i++)
			{
				RoomMenuItem.RoomMenuItemData roomMenuItemData = allNeedShowItemData[i];
				m_RoomMenu.CreateMenuItem(roomMenuItemData);
			}
		}
	}

	public void ShowRoomMenuMask(RoomMenu roomMenu)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "RoomMenu";
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			createUiItemTask.assetName = "RoomMenuMask_LocalGame";
		}
		else
		{
			createUiItemTask.assetName = "RoomMenuMask_OnlineGame";
		}
		createUiItemTask.parentTransform = base.transform;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		roomMenuMask = gameObject.GetComponent<CanvasGroup>();
		gameObject.GetComponent<RoomMenuMask>().roomMenu = roomMenu;
		FadeInMask();
	}

	public bool ShowUiByGameModeType(GlobalVariables.GameModeType gameModeType, float time = 0.15f)
	{
		bool isTeamMode = HelperUtil.IsRandomOrTeamMode(gameModeType);
		FadeUiRoot(isTeamMode, time);
		return true;
	}

	private void FadeUiRoot(bool isTeamMode, float time)
	{
		HelperUtil.KillTween(m_FadeUiRoot);
		soloCharacterUiRootCG.blocksRaycasts = false;
		teamCharacterUiRootCG.blocksRaycasts = false;
		m_FadeUiRoot = DOTween.Sequence();
		if (isTeamMode)
		{
			m_FadeUiRoot.Append(teamCharacterUiRootCG.DOFade(1f, time));
			m_FadeUiRoot.Join(soloCharacterUiRootCG.DOFade(0f, time));
			team1AddBot.Fade(1f, time);
			team2AddBot.Fade(1f, time);
			soloAddBot.Fade(0f, time);
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
			{
				team1Invite.Fade(1f, time);
				team2Invite.Fade(1f, time);
				soloInvite.Fade(0f, time);
			}
		}
		else
		{
			m_FadeUiRoot.Append(teamCharacterUiRootCG.DOFade(0f, time));
			m_FadeUiRoot.Join(soloCharacterUiRootCG.DOFade(1f, time));
			team1AddBot.Fade(0f, time);
			team2AddBot.Fade(0f, time);
			soloAddBot.Fade(1f, time);
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
			{
				team1Invite.Fade(0f, time);
				team2Invite.Fade(0f, time);
				soloInvite.Fade(1f, time);
			}
		}
		m_FadeUiRoot.OnComplete(delegate
		{
			if (isTeamMode)
			{
				teamCharacterUiRootCG.blocksRaycasts = true;
			}
			else
			{
				soloCharacterUiRootCG.blocksRaycasts = true;
			}
			teamCharacterUiRootCG.gameObject.SetActive(isTeamMode);
			soloCharacterUiRootCG.gameObject.SetActive(!isTeamMode);
		});
	}

	void StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks.OnAccountSetGameModeTypeChanged(GlobalVariables.GameModeType oriGameModeType, GlobalVariables.GameModeType gameModeType)
	{
		ShowUiByGameModeType(gameModeType);
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		if (gamerInfo == selectedGamerForMove)
		{
			selectedGamerForMove = null;
		}
	}

	void GamerInfo.IIndexInRoomChangedCallback.OnIndexInRoomChanged(GamerInfo gamerInfo)
	{
		StartCoroutine(ResetSelectedGamerForMove());
	}

	private IEnumerator ResetSelectedGamerForMove()
	{
		yield return null;
		selectedGamerForMove = null;
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame && m_RoomMenu != null)
		{
			m_RoomMenu.DestroyRoomMenu();
		}
	}
}
