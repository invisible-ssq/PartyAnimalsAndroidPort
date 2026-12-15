using System.Collections.Generic;
using Character;
using ConfigData;
using NeoAi;
using Network;
using UnityEngine;

public class CharacterListManager : SingletonMonoBehaviour<CharacterListManager>, MainController.ICharacterHealthCallbacks, MainController.ILocalIdChangeCallbacks, MainController.IReadyToPlayChangedCallbacks, IEventHandler<ServerEventId>, MainController.IIsInMainLobbyChangedCallbacks, MainController.IIsInGameChangedCallback, MainController.ISkinChangedCallbacks
{
	public interface ICharacterCallbacks
	{
		void OnCharacterAdded(MainController mainController);

		void OnCharacterRemoved(MainController mainController);
	}

	public interface IObserverCallback
	{
		void OnObserverAdded(CharacterObserver characterObserver);

		void OnObserverRemoved(CharacterObserver characterObserver);
	}

	public interface IControlGainedCallbacks
	{
		void OnControlGained(MainController mainController);
	}

	public interface IControlGainedCharactersSortedCallbacks
	{
		void OnControlGainedCharactersSorted();
	}

	public interface ICharacterAliveCallbacks
	{
		void OnCharacterDead(MainController mainController);

		void OnCharacterRevive(MainController mainController);
	}

	public interface IAllControlledCharacterDeadCallbacks
	{
		void OnAllControlledCharacterDead(bool isDead);
	}

	private class CharacterStatChangeCallbacks
	{
		private CharacterListManager m_CharacterListManager;

		private MainController m_MainController = null;

		public MainController mainController
		{
			get
			{
				return m_MainController;
			}
			set
			{
				if (m_MainController != value)
				{
					m_MainController = value;
				}
			}
		}

		public CharacterStatChangeCallbacks(MainController mainController, CharacterListManager characterListManager)
		{
			m_CharacterListManager = characterListManager;
			this.mainController = mainController;
		}

		~CharacterStatChangeCallbacks()
		{
			Reset();
		}

		public void Reset()
		{
			m_CharacterListManager = null;
			mainController = null;
		}
	}

	public interface IIsSelfControlledCharacterInMainLobbyChangedCallbacks
	{
		void OnIsSelfControlledCharacterInMainLobbyChanged(bool isSelfControlledCharacterInMainLobby);
	}

	public interface IIsAllControlledCharactersReadyToPlayChangedCallbacks
	{
		void OnIsAllControlledCharactersReadyToPlayChanged(bool isAllControlledCharactersReadyToPlay);
	}

	public interface IIsAllControlledCharactersInGameChangedCallbacks
	{
		void OnIsAllControlledCharactersInGameChanged(bool isAllControlledCharactersInGame);
	}

	public interface ISelfSkinSourceChangedCallbacks
	{
		void OnSelfSkinSourceChanged(AccountInfoInGame.SkinSourceType selfSkinSource);
	}

	private HashSet<ICharacterCallbacks> m_CharacterCallbackses = new HashSet<ICharacterCallbacks>();

	private HashSet<IObserverCallback> m_ObserverCallbackses = new HashSet<IObserverCallback>();

	private HashSet<IControlGainedCallbacks> m_ControlGainedCallbackses = new HashSet<IControlGainedCallbacks>();

	private HashSet<IControlGainedCharactersSortedCallbacks> m_ControlGainedCharactersSortedCallbacks = new HashSet<IControlGainedCharactersSortedCallbacks>();

	private HashSet<ICharacterAliveCallbacks> m_CharacterAliveCallbackses = new HashSet<ICharacterAliveCallbacks>();

	private HashSet<IAllControlledCharacterDeadCallbacks> m_AllControlledCharacterDeadCallbackses = new HashSet<IAllControlledCharacterDeadCallbacks>();

	private Dictionary<MainController, CharacterStatChangeCallbacks> m_AllCharacterStatChangeCallbacks = new Dictionary<MainController, CharacterStatChangeCallbacks>();

	private HashSet<IIsSelfControlledCharacterInMainLobbyChangedCallbacks> m_IsSelfControlledCharacterInMainLobbyChangedCallbackses = new HashSet<IIsSelfControlledCharacterInMainLobbyChangedCallbacks>();

	private HashSet<IIsAllControlledCharactersReadyToPlayChangedCallbacks> m_IsAllControlledCharactersReadyToPlayChangedCallbackses = new HashSet<IIsAllControlledCharactersReadyToPlayChangedCallbacks>();

	private HashSet<IIsAllControlledCharactersInGameChangedCallbacks> m_IsAllControlledCharactersInGameChangedCallbackses = new HashSet<IIsAllControlledCharactersInGameChangedCallbacks>();

	private HashSet<ISelfSkinSourceChangedCallbacks> m_SelfSkinSourceChangedCallbackses = new HashSet<ISelfSkinSourceChangedCallbacks>();

	public List<CharacterObserver> allObserverList = new List<CharacterObserver>();

	public List<MainController> allPlayersList = new List<MainController>();

	private List<MainController> m_AllControlledCharacters = new List<MainController>();

	private bool m_IsAllControlledCharactersReadyToPlay = false;

	private bool m_IsAllControlledCharactersInGame = false;

	private bool m_IsSelfControlledCharacterInMainLobby = false;

	private Dictionary<string, List<MainController>> m_UsedSkinCharacterDic = new Dictionary<string, List<MainController>>();

	private Dictionary<string, HashSet<int>> m_UsedSkinColorDic = new Dictionary<string, HashSet<int>>();

	private Dictionary<string, List<MainController>> m_PersonUsedSkinCharacterDic = new Dictionary<string, List<MainController>>();

	private Dictionary<string, HashSet<int>> m_PersonUsedSkinColorDic = new Dictionary<string, HashSet<int>>();

	private AccountInfoInGame.SkinSourceType m_SelfSkinSource = AccountInfoInGame.SkinSourceType.Unknown;

	public List<MainController> allControlledCharacters => m_AllControlledCharacters;

	public bool isAllControlledCharactersReadyToPlay
	{
		get
		{
			return m_IsAllControlledCharactersReadyToPlay;
		}
		set
		{
			if (m_IsAllControlledCharactersReadyToPlay == value)
			{
				return;
			}
			m_IsAllControlledCharactersReadyToPlay = value;
			Debug.LogFormat("[CharacterListManager] new allControlledCharactersReadyToPlay:{0}", m_IsAllControlledCharactersReadyToPlay);
			foreach (IIsAllControlledCharactersReadyToPlayChangedCallbacks isAllControlledCharactersReadyToPlayChangedCallbackse in m_IsAllControlledCharactersReadyToPlayChangedCallbackses)
			{
				isAllControlledCharactersReadyToPlayChangedCallbackse.OnIsAllControlledCharactersReadyToPlayChanged(m_IsAllControlledCharactersReadyToPlay);
			}
		}
	}

	public bool isAllControlledCharactersInGame
	{
		get
		{
			return m_IsAllControlledCharactersInGame;
		}
		set
		{
			if (m_IsAllControlledCharactersInGame == value)
			{
				return;
			}
			m_IsAllControlledCharactersInGame = value;
			Debug.LogFormat("[CharacterListManager] new isAllControlledCharactersInGame:{0}", m_IsAllControlledCharactersInGame);
			foreach (IIsAllControlledCharactersInGameChangedCallbacks isAllControlledCharactersInGameChangedCallbackse in m_IsAllControlledCharactersInGameChangedCallbackses)
			{
				isAllControlledCharactersInGameChangedCallbackse.OnIsAllControlledCharactersInGameChanged(m_IsAllControlledCharactersInGame);
			}
		}
	}

	public CharacterObserver characterObserver { get; set; }

	public bool isObserverMode
	{
		get
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton == null)
			{
				return false;
			}
			return SingletonMonoBehaviour<GamerInfoManager>.singleton.IsSelfObserverMode();
		}
	}

	public bool isSelfControlledCharacterInMainLobby
	{
		get
		{
			return m_IsSelfControlledCharacterInMainLobby;
		}
		set
		{
			if (m_IsSelfControlledCharacterInMainLobby == value)
			{
				return;
			}
			m_IsSelfControlledCharacterInMainLobby = value;
			Debug.LogFormat("[CharacterListManager] isSelfControlledCharacterInMainLobby:{0}", m_IsSelfControlledCharacterInMainLobby);
			foreach (IIsSelfControlledCharacterInMainLobbyChangedCallbacks isSelfControlledCharacterInMainLobbyChangedCallbackse in m_IsSelfControlledCharacterInMainLobbyChangedCallbackses)
			{
				isSelfControlledCharacterInMainLobbyChangedCallbackse.OnIsSelfControlledCharacterInMainLobbyChanged(m_IsSelfControlledCharacterInMainLobby);
			}
		}
	}

	public AccountInfoInGame.SkinSourceType selfSkinSource
	{
		get
		{
			return m_SelfSkinSource;
		}
		private set
		{
			if (m_SelfSkinSource == value)
			{
				return;
			}
			m_SelfSkinSource = value;
			Debug.Log($"[CharacterListManager] selfSkinSource:{m_SelfSkinSource}");
			foreach (ISelfSkinSourceChangedCallbacks selfSkinSourceChangedCallbackse in m_SelfSkinSourceChangedCallbackses)
			{
				selfSkinSourceChangedCallbackse.OnSelfSkinSourceChanged(m_SelfSkinSource);
			}
		}
	}

	public void AddCharacterCallback(ICharacterCallbacks callbacks)
	{
		m_CharacterCallbackses.Add(callbacks);
	}

	public void RemoveCharacterCallback(ICharacterCallbacks callbacks)
	{
		m_CharacterCallbackses.Remove(callbacks);
	}

	public void AddObserverCallback(IObserverCallback callbacks)
	{
		m_ObserverCallbackses.Add(callbacks);
	}

	public void RemoveObserverCallback(IObserverCallback callbacks)
	{
		m_ObserverCallbackses.Remove(callbacks);
	}

	public void AddControlGainedCallback(IControlGainedCallbacks callbacks)
	{
		m_ControlGainedCallbackses.Add(callbacks);
	}

	public void RemoveControlGainedCallback(IControlGainedCallbacks callbacks)
	{
		m_ControlGainedCallbackses.Remove(callbacks);
	}

	public void AddControlGainedCharactersSortedCallback(IControlGainedCharactersSortedCallbacks callbacks)
	{
		m_ControlGainedCharactersSortedCallbacks.Add(callbacks);
	}

	public void RemoveControlGainedCharactersSortedCallback(IControlGainedCharactersSortedCallbacks callbacks)
	{
		m_ControlGainedCharactersSortedCallbacks.Remove(callbacks);
	}

	public void AddCharacterAliveCallback(ICharacterAliveCallbacks callbacks)
	{
		m_CharacterAliveCallbackses.Add(callbacks);
	}

	public void RemoveCharacterAliveCallback(ICharacterAliveCallbacks callbacks)
	{
		m_CharacterAliveCallbackses.Remove(callbacks);
	}

	public void AddAllControlledCharacterDeadCallback(IAllControlledCharacterDeadCallbacks callbacks)
	{
		m_AllControlledCharacterDeadCallbackses.Add(callbacks);
	}

	public void RemoveAllControlledCharacterDeadCallback(IAllControlledCharacterDeadCallbacks callbacks)
	{
		m_AllControlledCharacterDeadCallbackses.Remove(callbacks);
	}

	public void AddIsSelfControlledCharacterInMainLobbyChangeCallback(IIsSelfControlledCharacterInMainLobbyChangedCallbacks callbacks)
	{
		m_IsSelfControlledCharacterInMainLobbyChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsSelfControlledCharacterInMainLobbyChangeCallback(IIsSelfControlledCharacterInMainLobbyChangedCallbacks callbacks)
	{
		m_IsSelfControlledCharacterInMainLobbyChangedCallbackses.Remove(callbacks);
	}

	public void AddIsAllControlledCharactersReadyToPlayChangedCallback(IIsAllControlledCharactersReadyToPlayChangedCallbacks callbacks)
	{
		m_IsAllControlledCharactersReadyToPlayChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsAllControlledCharactersReadyToPlayChangedCallback(IIsAllControlledCharactersReadyToPlayChangedCallbacks callbacks)
	{
		m_IsAllControlledCharactersReadyToPlayChangedCallbackses.Remove(callbacks);
	}

	public void AddIsAllControlledCharactersInGameChangedCallback(IIsAllControlledCharactersInGameChangedCallbacks callbacks)
	{
		m_IsAllControlledCharactersInGameChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsAllControlledCharactersInGameChangedCallback(IIsAllControlledCharactersInGameChangedCallbacks callbacks)
	{
		m_IsAllControlledCharactersInGameChangedCallbackses.Remove(callbacks);
	}

	public void AddSelfSkinSourceChangedCallback(ISelfSkinSourceChangedCallbacks callbacks)
	{
		m_SelfSkinSourceChangedCallbackses.Add(callbacks);
	}

	public void RemoveSelfSkinSourceChangedCallback(ISelfSkinSourceChangedCallbacks callbacks)
	{
		m_SelfSkinSourceChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeSkin, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeColor, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.PlayerNameSetter, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.FreezeAi, this);
	}

	private void Update()
	{
		if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || isObserverMode || selfSkinSource != 0)
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (SingletonMonoBehaviour<AccountInfoInGameManager>.singleton != null && !string.IsNullOrEmpty(SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId))
			{
				AccountInfoInGame accountInfoInGame = SingletonMonoBehaviour<AccountInfoInGameManager>.singleton.GetAccountInfoInGame(SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId);
				if (accountInfoInGame != null)
				{
					selfSkinSource = accountInfoInGame.skinSource;
				}
			}
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap)
			{
				selfSkinSource = AccountInfoInGame.SkinSourceType.NewSkin;
			}
			else if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.SecondOrAfterMap)
			{
				selfSkinSource = AccountInfoInGame.SkinSourceType.OldSkin;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Debug.LogFormat("[CharacterListManager] OnDestroy");
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeSkin, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeColor, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.PlayerNameSetter, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.FreezeAi, this);
		foreach (MainController allPlayers in allPlayersList)
		{
			allPlayers.RemovePlayerCallback(this);
			allPlayers.RemoveReadyToPlayChangedCallback(this);
		}
		allPlayersList.Clear();
		ResetAllCharacterStatCallbacks();
		foreach (MainController allControlledCharacter in allControlledCharacters)
		{
			allControlledCharacter.RemoveLocalIdChangeCallback(this);
			allControlledCharacter.RemoveReadyToPlayChangedCallback(this);
		}
		m_AllControlledCharacters.Clear();
		m_CharacterCallbackses.Clear();
		m_ControlGainedCallbackses.Clear();
		m_ControlGainedCharactersSortedCallbacks.Clear();
		m_CharacterAliveCallbackses.Clear();
		m_AllCharacterStatChangeCallbacks.Clear();
		m_IsSelfControlledCharacterInMainLobbyChangedCallbackses.Clear();
		m_IsAllControlledCharactersReadyToPlayChangedCallbackses.Clear();
		m_IsAllControlledCharactersInGameChangedCallbackses.Clear();
		m_SelfSkinSourceChangedCallbackses.Clear();
	}

	public List<string> GetAllControlledCharacterNames()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < allControlledCharacters.Count; i++)
		{
			MainController mainController = allControlledCharacters[i];
			if (mainController != null)
			{
				list.Add(mainController.playerName);
			}
		}
		return list;
	}

	public bool IsAllControlledCharactersReadyToPlay()
	{
		if (m_AllControlledCharacters != null && m_AllControlledCharacters.Count > 0)
		{
			return isAllControlledCharactersReadyToPlay;
		}
		return isObserverMode;
	}

	public virtual void AddNewPlayer(MainController mainController)
	{
		Debug.LogFormat("[CharacterListManager] AddNewPlayer mainController:{0}", mainController);
		if (!allPlayersList.Contains(mainController))
		{
			allPlayersList.Add(mainController);
			foreach (ICharacterCallbacks characterCallbackse in m_CharacterCallbackses)
			{
				characterCallbackse.OnCharacterAdded(mainController);
			}
		}
		mainController.AddPlayerCallbacks(this);
		mainController.AddSkinChangedCallback(this);
		CharacterStatChangeCallbacks value = new CharacterStatChangeCallbacks(mainController, this);
		m_AllCharacterStatChangeCallbacks.Add(mainController, value);
		mainController.AddReadyToPlayChangedCallback(this);
	}

	public virtual void RemovePlayer(MainController mainController)
	{
		Debug.LogFormat("[CharacterListManager] RemovePlayer mainController:{0}", mainController);
		allPlayersList.Remove(mainController);
		if (m_AllControlledCharacters.Contains(mainController))
		{
			m_AllControlledCharacters.Remove(mainController);
		}
		mainController.RemovePlayerCallback(this);
		mainController.RemoveSkinChangedCallback(this);
		foreach (ICharacterCallbacks characterCallbackse in m_CharacterCallbackses)
		{
			characterCallbackse.OnCharacterRemoved(mainController);
		}
		CharacterStatChangeCallbacks value = null;
		if (m_AllCharacterStatChangeCallbacks.TryGetValue(mainController, out value))
		{
			value.Reset();
			m_AllCharacterStatChangeCallbacks.Remove(mainController);
		}
		mainController.RemoveReadyToPlayChangedCallback(this);
		OnMainControllerSkinUnused(mainController, mainController.GetCurrentSkinColorData());
	}

	public void AddNewObserver(CharacterObserver characterObserver)
	{
		Debug.LogFormat("[CharacterListManager] AddNewObserver characterObserver:{0}", characterObserver);
		if (allObserverList.Contains(characterObserver))
		{
			return;
		}
		allObserverList.Add(characterObserver);
		foreach (IObserverCallback observerCallbackse in m_ObserverCallbackses)
		{
			observerCallbackse.OnObserverAdded(characterObserver);
		}
	}

	public void RemoveObserver(CharacterObserver characterObserver)
	{
		Debug.LogFormat("[CharacterListManager] RemoveObserver characterObserver:{0}", characterObserver);
		allObserverList.Remove(characterObserver);
		foreach (IObserverCallback observerCallbackse in m_ObserverCallbackses)
		{
			observerCallbackse.OnObserverRemoved(characterObserver);
		}
	}

	public MainController GetMainController(GamerInfo gamerInfo)
	{
		for (int i = 0; i < allPlayersList.Count; i++)
		{
			MainController mainController = allPlayersList[i];
			if (mainController.gamerInfo == gamerInfo)
			{
				return mainController;
			}
		}
		return null;
	}

	public bool GetIsSelfInGame()
	{
		if (isObserverMode)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.TeleportCharacters)
			{
				return true;
			}
			return false;
		}
		return isAllControlledCharactersInGame;
	}

	public void FreezeAllAi(bool freeze)
	{
		Debug.LogFormat("[CharacterListManager] FreezeAllAi freeze:{0}", freeze);
		for (int i = 0; i < allPlayersList.Count; i++)
		{
			MainController mainController = allPlayersList[i];
			if (mainController != null && mainController.aiFacade != null && mainController.aiFacade.CtrlType == AiMainFacade.AiCtrlType.HostedAi)
			{
				HostedAiPlayerAgent hostedAiPlayerAgent = mainController.aiFacade.Agent as HostedAiPlayerAgent;
				if (hostedAiPlayerAgent != null)
				{
					hostedAiPlayerAgent.Freeze = freeze;
				}
			}
		}
	}

	private void SkinColorUsed(IDictionary<string, List<MainController>> characterDic, IDictionary<string, HashSet<int>> skinColorDic, MainController mainController, SkinColorData skinColorData)
	{
		if (!characterDic.TryGetValue(skinColorData.skinName, out var value))
		{
			value = new List<MainController>();
			characterDic.Add(skinColorData.skinName, value);
		}
		value.Add(mainController);
		if (!skinColorDic.TryGetValue(skinColorData.skinName, out var value2))
		{
			value2 = new HashSet<int>();
			skinColorDic.Add(skinColorData.skinName, value2);
		}
		value2.Add(skinColorData.colorIndex);
	}

	private static void SkinColorUnused(IDictionary<string, List<MainController>> characterDic, IDictionary<string, HashSet<int>> skinColorDic, MainController mainController, SkinColorData skinColorData)
	{
		if (characterDic.TryGetValue(skinColorData.skinName, out var value))
		{
			value.Remove(mainController);
			if (value.Count == 0)
			{
				characterDic.Remove(skinColorData.skinName);
			}
		}
		if (skinColorDic.TryGetValue(skinColorData.skinName, out var value2))
		{
			value2.Remove(skinColorData.colorIndex);
			if (value2.Count == 0)
			{
				skinColorDic.Remove(skinColorData.skinName);
			}
		}
	}

	public MainController GetAiWithSkinNameColor(string skinName, int colorIndex)
	{
		for (int i = 0; i < allPlayersList.Count; i++)
		{
			MainController mainController = allPlayersList[i];
			if (mainController.clientId == "AiClientId")
			{
				SkinColorData currentSkinColorData = mainController.GetCurrentSkinColorData();
				if (currentSkinColorData.skinName == skinName && currentSkinColorData.colorIndex == colorIndex)
				{
					return mainController;
				}
			}
		}
		return null;
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		foreach (ICharacterAliveCallbacks characterAliveCallbackse in m_CharacterAliveCallbackses)
		{
			characterAliveCallbackse.OnCharacterDead(mainController);
		}
		if (!allControlledCharacters.Contains(mainController))
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < allControlledCharacters.Count; i++)
		{
			MainController mainController2 = allControlledCharacters[i];
			if (!(mainController2 == mainController) && !mainController2.GetIsCharacterDead())
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (IAllControlledCharacterDeadCallbacks allControlledCharacterDeadCallbackse in m_AllControlledCharacterDeadCallbackses)
		{
			allControlledCharacterDeadCallbackse.OnAllControlledCharacterDead(isDead: true);
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
		foreach (ICharacterAliveCallbacks characterAliveCallbackse in m_CharacterAliveCallbackses)
		{
			characterAliveCallbackse.OnCharacterRevive(mainController);
		}
		if (!allControlledCharacters.Contains(mainController))
		{
			return;
		}
		foreach (IAllControlledCharacterDeadCallbacks allControlledCharacterDeadCallbackse in m_AllControlledCharacterDeadCallbackses)
		{
			allControlledCharacterDeadCallbackse.OnAllControlledCharacterDead(isDead: false);
		}
	}

	void MainController.ILocalIdChangeCallbacks.OnLocalIdChanged(MainController mainController, int localId)
	{
		SortAllControllerdCharactersList();
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		RecalculateIsAllControlledCharactersReadyToPlay();
	}

	void MainController.IIsInMainLobbyChangedCallbacks.OnIsInMainLobbyChanged(MainController mainController, bool isInMainLobby)
	{
		if (m_AllControlledCharacters.Contains(mainController))
		{
			isSelfControlledCharacterInMainLobby = isInMainLobby;
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string empty = string.Empty;
		int num = 0;
		switch (eventId)
		{
		case ServerEventId.ChangeSkin:
		{
			empty = eventTemplate.GetStringParam(0);
			string stringParam2 = eventTemplate.GetStringParam(1);
			num = eventTemplate.GetIntParam(0);
			Skin skinBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSkinBy(stringParam2);
			if (skinBy.getWay != 0 && !ServerManager.singleton.OwnItem(empty, stringParam2))
			{
				break;
			}
			for (int j = 0; j < allPlayersList.Count; j++)
			{
				MainController mainController3 = allPlayersList[j];
				if (mainController3.clientId == empty && mainController3.localId == num)
				{
					if (!mainController3.readyToPlay)
					{
						mainController3.ChangeSkinPerson(skinBy.name);
					}
					break;
				}
			}
			break;
		}
		case ServerEventId.ChangeColor:
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isTeamMode && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown5)
			{
				break;
			}
			empty = eventTemplate.GetStringParam(0);
			bool boolParam = eventTemplate.GetBoolParam(0);
			num = eventTemplate.GetIntParam(0);
			for (int i = 0; i < allPlayersList.Count; i++)
			{
				MainController mainController2 = allPlayersList[i];
				if (!(mainController2.clientId == empty) || mainController2.localId != num)
				{
					continue;
				}
				if (!mainController2.readyToPlay)
				{
					if (boolParam)
					{
						mainController2.ChangeToNextColorNewVersion();
					}
					else
					{
						mainController2.ChangeToPrevColorNewVersion();
					}
				}
				break;
			}
			break;
		}
		case ServerEventId.PlayerNameSetter:
		{
			empty = eventTemplate.GetStringParam(0);
			string stringParam = eventTemplate.GetStringParam(1);
			MainController mainController = null;
			bool flag = false;
			foreach (MainController allPlayers in allPlayersList)
			{
				if (allPlayers.playerName == stringParam)
				{
					flag = true;
				}
				if (allPlayers.clientId == empty)
				{
					mainController = allPlayers;
				}
			}
			if (!flag)
			{
				mainController.gamerInfo.gamerName = stringParam;
			}
			break;
		}
		case ServerEventId.FreezeAi:
			FreezeAllAi(freeze: true);
			break;
		}
	}

	private void ResetAllCharacterStatCallbacks()
	{
		foreach (KeyValuePair<MainController, CharacterStatChangeCallbacks> allCharacterStatChangeCallback in m_AllCharacterStatChangeCallbacks)
		{
			allCharacterStatChangeCallback.Value.Reset();
		}
		m_AllCharacterStatChangeCallbacks.Clear();
	}

	public void AddControlledCharacter(MainController mainController)
	{
		Debug.LogFormat("[CharacterListManager] AddControlledCharacter:{0}", mainController);
		m_AllControlledCharacters.Add(mainController);
		SortAllControllerdCharactersList();
		mainController.AddLocalIdChangeCallback(this);
		mainController.AddIsInMainLobbyChangedCallback(this);
		mainController.AddIsInGameChangedCallback(this);
		RecalculateIsAllControlledCharactersReadyToPlay();
		RecalculateIsAllControlledCharactersInGame();
		isSelfControlledCharacterInMainLobby = mainController.isInMainLobby;
		foreach (IControlGainedCallbacks controlGainedCallbackse in m_ControlGainedCallbackses)
		{
			controlGainedCallbackse.OnControlGained(mainController);
		}
	}

	private void SortAllControllerdCharactersList()
	{
		m_AllControlledCharacters.Sort((MainController x, MainController y) => x.localId.CompareTo(y.localId));
		foreach (IControlGainedCharactersSortedCallbacks controlGainedCharactersSortedCallback in m_ControlGainedCharactersSortedCallbacks)
		{
			controlGainedCharactersSortedCallback.OnControlGainedCharactersSorted();
		}
	}

	public MainController GetControllerCharacter(int localId)
	{
		if (localId < 0 || localId >= allControlledCharacters.Count)
		{
			return null;
		}
		return allControlledCharacters[localId];
	}

	public MainController GetMainController(int index)
	{
		for (int i = 0; i < allPlayersList.Count; i++)
		{
			MainController mainController = allPlayersList[i];
			if (mainController.index == index)
			{
				return mainController;
			}
		}
		return null;
	}

	private void RecalculateIsAllControlledCharactersReadyToPlay()
	{
		if (allControlledCharacters.Count <= 0)
		{
			isAllControlledCharactersReadyToPlay = false;
			return;
		}
		bool flag = true;
		for (int i = 0; i < allControlledCharacters.Count; i++)
		{
			MainController mainController = allControlledCharacters[i];
			if (!mainController.readyToPlay)
			{
				flag = false;
				break;
			}
		}
		isAllControlledCharactersReadyToPlay = flag;
	}

	private void RecalculateIsAllControlledCharactersInGame()
	{
		if (allControlledCharacters.Count <= 0)
		{
			isAllControlledCharactersInGame = false;
			return;
		}
		bool flag = true;
		for (int i = 0; i < allControlledCharacters.Count; i++)
		{
			MainController mainController = allControlledCharacters[i];
			if (!mainController.isInGame)
			{
				flag = false;
				break;
			}
		}
		isAllControlledCharactersInGame = flag;
	}

	private void OnMainControllerSkinUnused(MainController mainController, SkinColorData skinColorData)
	{
		if (!string.IsNullOrEmpty(skinColorData.skinName))
		{
			SkinColorUnused(m_UsedSkinCharacterDic, m_UsedSkinColorDic, mainController, skinColorData);
			if (!string.IsNullOrEmpty(mainController.clientId) && mainController.clientId != "AiClientId")
			{
				SkinColorUnused(m_PersonUsedSkinCharacterDic, m_PersonUsedSkinColorDic, mainController, skinColorData);
			}
		}
	}

	private void OnMainControllerSkinUsed(MainController mainController, SkinColorData skinColorData)
	{
		if (!string.IsNullOrEmpty(skinColorData.skinName))
		{
			SkinColorUsed(m_UsedSkinCharacterDic, m_UsedSkinColorDic, mainController, skinColorData);
			if (!string.IsNullOrEmpty(mainController.clientId) && mainController.clientId != "AiClientId")
			{
				SkinColorUsed(m_PersonUsedSkinCharacterDic, m_PersonUsedSkinColorDic, mainController, skinColorData);
			}
		}
	}

	public string GetNextUnusedSkinNamePerson()
	{
		return GetNextRecommendSkinName(m_PersonUsedSkinCharacterDic);
	}

	public string GetNextUnusedSkinNameAll()
	{
		return GetNextRecommendSkinName(m_UsedSkinCharacterDic);
	}

	public string GetNextRecommendSkinName(IDictionary<string, List<MainController>> characterDic)
	{
		int num = Random.Range(0, AutoCreateSingleton<SkinLoadManager>.singleton.totalSkinCount);
		if (characterDic.Count >= AutoCreateSingleton<SkinLoadManager>.singleton.totalSkinCount)
		{
			SkinData skinDataByIndex = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByIndex(num);
			return skinDataByIndex.name;
		}
		SkinData skinDataByIndex2;
		while (true)
		{
			skinDataByIndex2 = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByIndex(num);
			if (!m_UsedSkinCharacterDic.ContainsKey(skinDataByIndex2.name))
			{
				break;
			}
			if (++num >= AutoCreateSingleton<SkinLoadManager>.singleton.totalSkinCount)
			{
				num = 0;
			}
		}
		return skinDataByIndex2.name;
	}

	public int GetPrevRecommendSkinColorPerson(string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		return GetPrevRecommendSkinColor(m_PersonUsedSkinColorDic, skinName, currentColorIndex, isSolo, teamIndex);
	}

	public int GetPrevRecommendSkinColorAll(string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		return GetPrevRecommendSkinColor(m_UsedSkinColorDic, skinName, currentColorIndex, isSolo, teamIndex);
	}

	private static int GetPrevRecommendSkinColor(Dictionary<string, HashSet<int>> skinColorDic, string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		SkinData skinDataByName = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByName(skinName);
		int num = 0;
		int num2 = currentColorIndex;
		if (isSolo)
		{
			num = skinDataByName?.soloNum ?? 8;
			HashSet<int> value = null;
			if (!skinColorDic.TryGetValue(skinName, out value))
			{
				return num2;
			}
			int num3 = 0;
			while (value.Contains(num2) && num3 <= num)
			{
				if (--num2 < 0)
				{
					num2 = num - 1;
				}
				num3++;
			}
		}
		else
		{
			num = ((skinDataByName == null) ? 1 : ((teamIndex != 1) ? skinDataByName.team2Num : skinDataByName.team1Num));
			if (--num2 < 0)
			{
				num2 = num - 1;
			}
		}
		return num2;
	}

	public int GetNextRecommendSkinColorPerson(string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		return GetNextRecommendSkinColor(m_PersonUsedSkinColorDic, skinName, currentColorIndex, isSolo, teamIndex);
	}

	public int GetNextRecommendSkinColorAll(string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		return GetNextRecommendSkinColor(m_UsedSkinColorDic, skinName, currentColorIndex, isSolo, teamIndex);
	}

	private static int GetNextRecommendSkinColor(IDictionary<string, HashSet<int>> skinColorDic, string skinName, int currentColorIndex, bool isSolo, int teamIndex)
	{
		SkinData skinDataByName = AutoCreateSingleton<SkinLoadManager>.singleton.GetSkinDataByName(skinName);
		int num = 0;
		int num2 = currentColorIndex;
		if (isSolo)
		{
			num = skinDataByName?.soloNum ?? 8;
			HashSet<int> value = null;
			if (!skinColorDic.TryGetValue(skinName, out value))
			{
				return num2;
			}
			int num3 = 0;
			while (value.Contains(num2) && num3 <= num)
			{
				if (++num2 >= num)
				{
					num2 = 0;
				}
				num3++;
			}
		}
		else
		{
			num = ((skinDataByName == null) ? 1 : ((teamIndex != 1) ? skinDataByName.team2Num : skinDataByName.team1Num));
			if (++num2 >= num)
			{
				num2 = 0;
			}
		}
		return num2;
	}

	public int GetRecommendSkinColorSoloPerson(string skinName)
	{
		return GetNextRecommendSkinColorPerson(skinName, 0, isSolo: true, 0);
	}

	public int GetRecommendSkinColorSoloAll(string skinName)
	{
		return GetNextRecommendSkinColorAll(skinName, 0, isSolo: true, 0);
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController mainController, bool newInGameState)
	{
		RecalculateIsAllControlledCharactersInGame();
	}

	void MainController.ISkinChangedCallbacks.OnSkinChanged(MainController mainController, SkinColorData oriSkinColorData, SkinColorData newSkinColorData)
	{
		if (oriSkinColorData != null)
		{
			OnMainControllerSkinUnused(mainController, oriSkinColorData);
		}
		if (newSkinColorData != null)
		{
			OnMainControllerSkinUsed(mainController, newSkinColorData);
		}
	}
}
