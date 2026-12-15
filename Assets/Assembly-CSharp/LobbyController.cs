using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class LobbyController : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, CharacterListManager.ICharacterCallbacks, MainController.IIsInMainLobbyChangedCallbacks, CharacterListManager.IIsAllControlledCharactersInGameChangedCallbacks, CharacterListManager.IControlGainedCallbacks, MainController.ILocalIdChangeCallbacks, MainController.IGamerInfoAssignedCallbacks
{
	public enum CharacterPosType
	{
		AllCharacterInvisible,
		AllCharacterInLobby,
		OnlySelfCharacterInLobby,
		AllCharacterSync
	}

	public interface ICharacterCallbacks
	{
		void OnCharacterPositionOn(int index);

		void OnCharacterPositionOff(int index);
	}

	private CharacterPosType m_CharacterPosType = CharacterPosType.AllCharacterInvisible;

	private Vector3[] m_Self1Positions = new Vector3[8];

	private Vector3[] m_Self2Positions = new Vector3[8];

	private Vector3[] m_Self3Positions = new Vector3[8];

	private Vector3[] m_Self4Positions = new Vector3[8];

	public Transform self1Transform;

	public Transform self2Transform;

	public Transform self3Transform;

	public Transform self4Transform;

	private bool m_IsSortDirty = false;

	private LobbyCharacterComparer m_LobbyCharacterComparer = new LobbyCharacterComparer();

	private List<LobbyCharacterInfo> m_AllPlayerAttached = new List<LobbyCharacterInfo>();

	private HashSet<ICharacterCallbacks> m_CharacterCallbackses = new HashSet<ICharacterCallbacks>();

	private bool m_IsWaitingForDestroy = false;

	public CharacterPosType characterPosType
	{
		get
		{
			return m_CharacterPosType;
		}
		set
		{
			if (m_CharacterPosType != value)
			{
				m_CharacterPosType = value;
				Debug.LogFormat("[LobbyController] new characterPosType:{0}", m_CharacterPosType);
				UpdateAllCharacterPos();
			}
		}
	}

	public void AddCharacterCallbacks(ICharacterCallbacks callbacks)
	{
		m_CharacterCallbackses.Add(callbacks);
	}

	public void RemoveCharacterCallback(ICharacterCallbacks callbacks)
	{
		m_CharacterCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddIsAllControlledCharactersInGameChangedCallback(this);
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlGainedCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			OnCharacterAddedImpl(mainController);
		}
		for (int j = 0; j < self1Transform.childCount; j++)
		{
			m_Self1Positions[j] = self1Transform.GetChild(j).position + new Vector3(0f, 1f, 0f);
		}
		for (int k = 0; k < self2Transform.childCount; k++)
		{
			m_Self2Positions[k] = self2Transform.GetChild(k).position + new Vector3(0f, 1f, 0f);
		}
		for (int l = 0; l < self3Transform.childCount; l++)
		{
			m_Self3Positions[l] = self3Transform.GetChild(l).position + new Vector3(0f, 1f, 0f);
		}
		for (int m = 0; m < self4Transform.childCount; m++)
		{
			m_Self4Positions[m] = self4Transform.GetChild(m).position + new Vector3(0f, 1f, 0f);
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame() && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.TeleportCharacters)
		{
			characterPosType = CharacterPosType.AllCharacterSync;
			return;
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
		{
			characterPosType = CharacterPosType.AllCharacterSync;
			return;
		}
		if (m_IsSortDirty)
		{
			ResortAttachedPlayers();
			UpdateAllCharacterPos();
			m_IsSortDirty = false;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0)
		{
			if (!(SingletonMonoBehaviour<BaseGameController>.singleton != null))
			{
				return;
			}
			if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap)
			{
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Unknown)
				{
					characterPosType = CharacterPosType.AllCharacterInvisible;
				}
				else if (SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby)
				{
					characterPosType = CharacterPosType.AllCharacterInLobby;
				}
				else
				{
					characterPosType = CharacterPosType.OnlySelfCharacterInLobby;
				}
			}
			else if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.SecondOrAfterMap)
			{
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.isSelfControlledCharacterInMainLobby)
				{
					characterPosType = CharacterPosType.AllCharacterInvisible;
				}
				else
				{
					characterPosType = CharacterPosType.OnlySelfCharacterInLobby;
				}
			}
		}
		else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.IsSelfObserverMode())
		{
			characterPosType = CharacterPosType.AllCharacterInLobby;
		}
		else
		{
			characterPosType = CharacterPosType.AllCharacterInvisible;
		}
	}

	private void ResortAttachedPlayers()
	{
		m_AllPlayerAttached.Sort(m_LobbyCharacterComparer);
		for (int i = 0; i < m_AllPlayerAttached.Count; i++)
		{
			LobbyCharacterInfo lobbyCharacterInfo = m_AllPlayerAttached[i];
			lobbyCharacterInfo.currentIndex = i;
		}
	}

	private void OnDestroy()
	{
		m_CharacterCallbackses.Clear();
		m_AllPlayerAttached.Clear();
		characterPosType = CharacterPosType.AllCharacterSync;
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterCallback(this);
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveIsAllControlledCharactersInGameChangedCallback(this);
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveControlGainedCallback(this);
		}
	}

	private void MoveOnlySelfInLobby()
	{
		foreach (LobbyCharacterInfo item in m_AllPlayerAttached)
		{
			if (item != null && item.mainController != null)
			{
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(item.mainController))
				{
					MovePlayerToSelectPlayerPosition(item);
				}
				else
				{
					MovePlayerToInvisiblePosition(item);
				}
			}
		}
	}

	private void MoveAllCharacterInLobby()
	{
		foreach (LobbyCharacterInfo item in m_AllPlayerAttached)
		{
			if (item != null && item.mainController != null)
			{
				if (item.mainController.isInMainLobby)
				{
					MovePlayerToSelectPlayerPosition(item);
				}
				else
				{
					MovePlayerToInvisiblePosition(item);
				}
			}
		}
	}

	private void MoveAllPlayerToInvisiblePosition()
	{
		foreach (LobbyCharacterInfo item in m_AllPlayerAttached)
		{
			if (item != null && item.mainController != null)
			{
				MovePlayerToInvisiblePosition(item);
			}
		}
	}

	private void MovePlayerToInvisiblePosition(LobbyCharacterInfo lobbyCharacterInfo)
	{
		if (lobbyCharacterInfo != null && lobbyCharacterInfo.mainController != null)
		{
			lobbyCharacterInfo.mainController.ForceSkinPositionAndRotation(new Vector3(0f, 1000f, 0f), lobbyCharacterInfo.mainController.transform.rotation);
		}
	}

	private void MovePlayerToSelectPlayerPosition(LobbyCharacterInfo lobbyCharacterInfo)
	{
		int num = m_AllPlayerAttached.IndexOf(lobbyCharacterInfo);
		if (num < 0)
		{
			Debug.LogError("allPlayerAttached does not contain player!");
			return;
		}
		if (num > HelperUtil.maxValidPosition)
		{
			num = HelperUtil.maxValidPosition - 1;
		}
		InvokeCharacterOnCallbacks(num);
		Vector3 position = Vector3.zero;
		int selfCharacterNum = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum();
		switch (selfCharacterNum)
		{
		case 1:
			position = m_Self1Positions[num];
			break;
		case 2:
			position = m_Self2Positions[num];
			break;
		case 3:
			position = m_Self3Positions[num];
			break;
		case 4:
			position = m_Self4Positions[num];
			break;
		}
		lobbyCharacterInfo.mainController.ForceSkinPositionAndRotation(position, HelperUtil.GetCharacterRotation());
		Debug.LogFormat("[LobbyController] MovePlayerToSelectPlayerPosition, mainController:{0}, index:{1}, selfCharacterNum:{2}", lobbyCharacterInfo, num, selfCharacterNum);
	}

	public void EnableAllPlayerPositionSync()
	{
		if (!(SingletonMonoBehaviour<CharacterListManager>.singleton != null))
		{
			return;
		}
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (allPlayers != null)
			{
				allPlayers.ResetSkinPositionAndRotation();
			}
		}
	}

	private IEnumerator DelayDestory()
	{
		if (!m_IsWaitingForDestroy)
		{
			m_IsWaitingForDestroy = true;
			yield return new WaitForSeconds(5f);
			m_IsWaitingForDestroy = false;
			Object.Destroy(base.gameObject);
		}
	}

	private void OnCharacterAddedImpl(MainController mainController)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && (SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay() || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode))
		{
			return;
		}
		if (m_AllPlayerAttached.Count == 0)
		{
			foreach (CameraItem allCamera in SingletonMonoBehaviour<CameraManager>.singleton.allCameras)
			{
				CamTargetManager camTargetManager = allCamera.camTargetManager;
				camTargetManager.viewingList.Add(mainController);
				camTargetManager.LookAtSelf();
			}
		}
		int i;
		for (i = 0; i < m_AllPlayerAttached.Count && !(m_AllPlayerAttached[i].mainController == null); i++)
		{
		}
		if (i < m_AllPlayerAttached.Count)
		{
			LobbyCharacterInfo lobbyCharacterInfo = m_AllPlayerAttached[i];
			lobbyCharacterInfo.mainController = mainController;
		}
		else
		{
			LobbyCharacterInfo lobbyCharacterInfo2 = new LobbyCharacterInfo();
			lobbyCharacterInfo2.mainController = mainController;
			lobbyCharacterInfo2.currentIndex = m_AllPlayerAttached.Count;
			m_AllPlayerAttached.Add(lobbyCharacterInfo2);
		}
		m_IsSortDirty = true;
		mainController.AddGamerInfoAssignedCallback(this);
		mainController.AddLocalIdChangeCallback(this);
		mainController.AddIsInMainLobbyChangedCallback(this);
	}

	public void InvokeCharacterOnCallbacks(int index)
	{
		foreach (ICharacterCallbacks characterCallbackse in m_CharacterCallbackses)
		{
			characterCallbackse.OnCharacterPositionOn(index);
		}
	}

	public void InvokeCharacterOffCallbacks(int index)
	{
		foreach (ICharacterCallbacks characterCallbackse in m_CharacterCallbackses)
		{
			characterCallbackse.OnCharacterPositionOff(index);
		}
	}

	private void UpdateAllCharacterPos()
	{
		switch (characterPosType)
		{
		case CharacterPosType.AllCharacterInvisible:
			MoveAllPlayerToInvisiblePosition();
			break;
		case CharacterPosType.AllCharacterInLobby:
			MoveAllCharacterInLobby();
			break;
		case CharacterPosType.OnlySelfCharacterInLobby:
			MoveOnlySelfInLobby();
			break;
		case CharacterPosType.AllCharacterSync:
			EnableAllPlayerPositionSync();
			break;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay())
		{
			StartCoroutine(DelayDestory());
		}
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterAdded(MainController mainController)
	{
		OnCharacterAddedImpl(mainController);
	}

	void CharacterListManager.ICharacterCallbacks.OnCharacterRemoved(MainController mainController)
	{
		LobbyCharacterInfo lobbyCharacterInfo = null;
		int i;
		for (i = 0; i < m_AllPlayerAttached.Count; i++)
		{
			lobbyCharacterInfo = m_AllPlayerAttached[i];
			if (lobbyCharacterInfo.mainController == mainController)
			{
				break;
			}
		}
		if (i >= 0 && i < m_AllPlayerAttached.Count)
		{
			m_AllPlayerAttached[i].mainController = null;
			InvokeCharacterOffCallbacks(i);
		}
		mainController.RemoveIsInMainLobbyChangedCallback(this);
		mainController.RemoveLocalIdChangeCallback(this);
		mainController.RemoveGamerInfoAssignedCallback(this);
	}

	void MainController.IIsInMainLobbyChangedCallbacks.OnIsInMainLobbyChanged(MainController mainController, bool isInMainLobby)
	{
		UpdateAllCharacterPos();
	}

	void CharacterListManager.IIsAllControlledCharactersInGameChangedCallbacks.OnIsAllControlledCharactersInGameChanged(bool isAllControlledCharactersInGame)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState > GameStateManager.GameState.CountingDown5 && isAllControlledCharactersInGame)
		{
			StartCoroutine(DelayDestory());
		}
	}

	void CharacterListManager.IControlGainedCallbacks.OnControlGained(MainController mainController)
	{
		m_IsSortDirty = true;
	}

	void MainController.ILocalIdChangeCallbacks.OnLocalIdChanged(MainController mainController, int localId)
	{
		m_IsSortDirty = true;
	}

	void MainController.IGamerInfoAssignedCallbacks.OnGamerInfoAssigned(MainController mainController)
	{
		m_IsSortDirty = true;
	}
}
