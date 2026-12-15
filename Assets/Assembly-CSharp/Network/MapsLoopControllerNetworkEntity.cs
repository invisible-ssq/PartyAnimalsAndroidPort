using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Bolt;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

namespace Network;

public class MapsLoopControllerNetworkEntity : BaseNetworkEntity<IMapsLoopControllerState>, IEventHandler<ServerEventId>, GamerInfoManager.IGamerInfoCallbacks, GamerInfo.IIndexInRoomChangedCallback, MapsLoopController.IRandomMapListGeneratedCallbacks
{
	private MapsLoopController m_MapsLoopController;

	private Dictionary<string, bool> m_AllClientReadyToBackToRoomMap = new Dictionary<string, bool>();

	protected override void Awake()
	{
		base.Awake();
		m_MapsLoopController = GetComponent<MapsLoopController>();
		if (!BoltNetwork.isServer)
		{
			return;
		}
		m_MapsLoopController.loadNextMapAction = LoadNextMapActionImpl;
		m_MapsLoopController.showLoadingScene = false;
		m_MapsLoopController.preChangeScene = PreChangeScene;
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode)
		{
			return;
		}
		m_MapsLoopController.sceneIndex = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.currentIndex;
		if (m_MapsLoopController.sceneIndex != 0)
		{
			if (m_MapsLoopController.sceneIndex == 1)
			{
				m_MapsLoopController.SetRoomInfo(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
				m_MapsLoopController.RegisterSceneLoadedCallback();
				m_MapsLoopController.StartGame();
			}
			else if (m_MapsLoopController.sceneIndex == SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.shuffledIndexes.Length + 1)
			{
				m_MapsLoopController.SetRoomInfo(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			}
			else
			{
				Debug.LogErrorFormat("[MapsLoopControllerNetworkEntity] mapIndex:{0} error.", m_MapsLoopController.sceneIndex);
			}
		}
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			gamerInfo.AddIndexInRoomChangedCallback(this);
		}
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
		UpdateObserverNumProperty();
	}

	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.UpdateRoomSettings, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.BackToRoomScene, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.WillBackToRoomSceneReady, this);
			SingletonMonoBehaviour<MapsLoopController>.singleton.AddRandomMapListGeneratedCallback(this);
		}
	}

	private void Update()
	{
		if (m_IsAttached)
		{
			if (BoltNetwork.isServer)
			{
				base.state.sceneIndex = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex;
				base.state.sceneNameList = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr;
				base.state.reselectCharacterEveryGame = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame;
				base.state.teamSizeBalancing = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing;
				base.state.isImmuneToDizzy = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.isImmuneToDizzy;
				base.state.disableWeapon = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon;
				base.state.gameTimeRatio = HelperUtil.PercentToInt(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio);
				base.state.maxHealthRatio = HelperUtil.PercentToInt(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio);
				base.state.maxPowerRatio = HelperUtil.PercentToInt(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio);
				base.state.powerRegenRatio = HelperUtil.PercentToInt(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio);
			}
			else if (BoltNetwork.isClient)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame = base.state.reselectCharacterEveryGame;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.teamSizeBalancing = base.state.teamSizeBalancing;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.isImmuneToDizzy = base.state.isImmuneToDizzy;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.disableWeapon = base.state.disableWeapon;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio = HelperUtil.IntToPercent(base.state.gameTimeRatio);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxHealthRatio = HelperUtil.IntToPercent(base.state.maxHealthRatio);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.maxPowerRatio = HelperUtil.IntToPercent(base.state.maxPowerRatio);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.powerRegenRatio = HelperUtil.IntToPercent(base.state.powerRegenRatio);
			}
		}
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.UpdateRoomSettings, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.BackToRoomScene, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.WillBackToRoomSceneReady, this);
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
		}
		if (SingletonMonoBehaviour<MapsLoopController>.singleton != null)
		{
			SingletonMonoBehaviour<MapsLoopController>.singleton.RemoveRandomMapListGeneratedCallback(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("sceneIndex", OnSceneIndexChanged);
			base.state.AddCallback("sceneNameList", OnMapIndexListStrChanged);
		}
	}

	private void OnMapIndexListStrChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IMapsLoopControllerState mapsLoopControllerState = (IMapsLoopControllerState)state;
		SingletonMonoBehaviour<MapsLoopController>.singleton.SetMapIndexListStr(mapsLoopControllerState.sceneNameList);
	}

	private void OnSceneIndexChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IMapsLoopControllerState mapsLoopControllerState = (IMapsLoopControllerState)state;
		SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex = mapsLoopControllerState.sceneIndex;
	}

	private void UpdateGameProperty(HeoGameProperty heoGameProperty)
	{
		Debug.LogFormat("[MapsLoopControllerNetworkEntity] UpdateGameProperty heoGameProperty:{0}", heoGameProperty);
		ServerAgent.singleton.UpdateGameProperty(heoGameProperty, delegate(bool success)
		{
			Debug.LogFormat("[MapsLoopControllerNetworkEntity] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
		});
	}

	private IEnumerator CheckContinueCondition()
	{
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated)
		{
			while (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateProcessDone)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (!SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed || SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode)
			{
				SingletonMonoBehaviour<MapsLoopController>.singleton.ChangeScene();
				if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode)
				{
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated = false;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateServerDone = false;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed = false;
				}
			}
		}
		else
		{
			SingletonMonoBehaviour<MapsLoopController>.singleton.ChangeScene();
		}
	}

	private void PreChangeScene(bool isGaming)
	{
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isGaming = isGaming;
		if (isGaming)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.currentIndex = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex;
		}
		else
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.currentIndex = 0;
		}
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.UpdateCurMapId(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.currentIndex);
		Debug.LogFormat("[MapsLoopControllerNetworkEntity] UpdateGameProperty heoGameProperty:{0}", SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
		ServerAgent.singleton.UpdateGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty, delegate(bool success)
		{
			Debug.LogFormat("[MapsLoopControllerNetworkEntity] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
		});
	}

	private void LoadNextMapActionImpl()
	{
		StartCoroutine(CheckContinueCondition());
	}

	public void BackToRoom()
	{
		EventSender.SendServerToAllClientEvent(ClientEventId.WillBackToRoomScene);
		StartCoroutine(BackToRoomDelay());
	}

	private IEnumerator BackToRoomDelay()
	{
		float backToRoomStartTime = Time.realtimeSinceStartup;
		m_AllClientReadyToBackToRoomMap.Clear();
		foreach (KeyValuePair<string, BoltConnection> keyValuePair2 in ServerManager.singleton.clientIdToConnectionDic)
		{
			m_AllClientReadyToBackToRoomMap.Add(keyValuePair2.Key, value: false);
		}
		yield return new WaitUntil(() => Time.realtimeSinceStartup - backToRoomStartTime > 2f || m_AllClientReadyToBackToRoomMap.All((KeyValuePair<string, bool> keyValuePair) => keyValuePair.Value));
		if (SingletonMonoBehaviour<MapsLoopController>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList != null && SingletonMonoBehaviour<GameStateManager>.singleton != null && (SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex < SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length + 1 || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.Ending))
		{
			SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length + 1;
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "RoomScene";
			SingletonMonoBehaviour<MapsLoopController>.singleton.ChangeScene();
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string stringParam = eventTemplate.GetStringParam(0);
		switch (eventId)
		{
		case ServerEventId.UpdateRoomSettings:
		{
			HeoGameProperty heoGameProperty = new HeoGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			string stringParam2 = eventTemplate.GetStringParam(1);
			string[] array = stringParam2.Split('|');
			bool flag = false;
			bool flag2 = false;
			string text = string.Empty;
			bool flag3 = false;
			foreach (string text2 in array)
			{
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				string[] array2 = text2.Split('=');
				if (array2.Length != 2)
				{
					Debug.LogErrorFormat("[MapsLoopControllerNetworkEntity] UpdateGamePropertyParam param error, keyItemStr:{0}", text2);
					continue;
				}
				string text3 = array2[0];
				string text4 = array2[1];
				switch (text3)
				{
				case "GMT":
				{
					GlobalVariables.GameModeType gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), text4);
					if (heoGameProperty.gameModeType != gameModeType)
					{
						flag = true;
						heoGameProperty.gameModeType = gameModeType;
						if (heoGameProperty.gameModeType == GlobalVariables.GameModeType.RandomSolo || heoGameProperty.gameModeType == GlobalVariables.GameModeType.RandomTeam)
						{
							flag3 = true;
						}
					}
					break;
				}
				case "MIL":
					if (heoGameProperty.mapIndexListStr != text4 && !string.IsNullOrEmpty(text4))
					{
						flag = true;
						heoGameProperty.mapIndexListStr = HelperUtil.ShuffleMapIndexListStr(text4);
					}
					break;
				case "P":
					text = text4;
					if (string.IsNullOrEmpty(heoGameProperty.pwdHash) && !string.IsNullOrEmpty(text))
					{
						flag = true;
						flag2 = true;
					}
					else if (!string.IsNullOrEmpty(heoGameProperty.pwdHash) && string.IsNullOrEmpty(text))
					{
						flag = true;
						flag2 = true;
					}
					break;
				case "RM":
					if (heoGameProperty.roomName != text4)
					{
						flag = true;
						heoGameProperty.roomName = text4;
					}
					break;
				case "RC":
				{
					bool flag4 = bool.Parse(text4);
					if (heoGameProperty.reselectCharacterEveryGame != flag4)
					{
						flag = true;
						heoGameProperty.reselectCharacterEveryGame = flag4;
					}
					break;
				}
				case "TB":
				{
					bool flag4 = bool.Parse(text4);
					if (heoGameProperty.teamSizeBalancing != flag4)
					{
						flag = true;
						heoGameProperty.teamSizeBalancing = flag4;
					}
					break;
				}
				case "DKO":
				{
					bool flag4 = bool.Parse(text4);
					if (heoGameProperty.isImmuneToDizzy != flag4)
					{
						flag = true;
						heoGameProperty.isImmuneToDizzy = flag4;
					}
					break;
				}
				case "DW":
				{
					bool flag4 = bool.Parse(text4);
					if (heoGameProperty.disableWeapon != flag4)
					{
						flag = true;
						heoGameProperty.disableWeapon = flag4;
					}
					break;
				}
				case "GL":
				{
					int num = int.Parse(text4);
					if (heoGameProperty.gameTimeRatio != num)
					{
						flag = true;
						heoGameProperty.gameTimeRatio = num;
					}
					break;
				}
				case "MH":
				{
					int num = int.Parse(text4);
					if (heoGameProperty.maxHealthRatio != num)
					{
						flag = true;
						heoGameProperty.maxHealthRatio = num;
					}
					break;
				}
				case "MS":
				{
					int num = int.Parse(text4);
					if (heoGameProperty.maxPowerRatio != num)
					{
						flag = true;
						heoGameProperty.maxPowerRatio = num;
					}
					break;
				}
				case "SRS":
				{
					int num = int.Parse(text4);
					if (heoGameProperty.powerRegenRatio != num)
					{
						flag = true;
						heoGameProperty.powerRegenRatio = num;
					}
					break;
				}
				default:
					Debug.LogErrorFormat("[MapsLoopControllerNetworkEntity] UpdateGamePropertyParam param error, key:{0}, value:{1}", text3, text4);
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			if (flag3)
			{
				int[] mapIndexList = HelperUtil.GenerateRandomMapList(heoGameProperty.gameModeType);
				heoGameProperty.mapIndexListStr = HelperUtil.MapIndexListToStr(mapIndexList);
			}
			SingletonMonoBehaviour<MapsLoopController>.singleton.SetRoomInfo(heoGameProperty);
			if (flag2 && !string.IsNullOrEmpty(text))
			{
				HeoGameProperty.CalcPwdHash(text, delegate(string passwordHash)
				{
					heoGameProperty.pwdHash = passwordHash;
					heoGameProperty.UpdateCurMapId(0);
					UpdateGameProperty(heoGameProperty);
				});
			}
			else
			{
				heoGameProperty.UpdateCurMapId(0);
				UpdateGameProperty(heoGameProperty);
			}
			break;
		}
		case ServerEventId.BackToRoomScene:
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.ReloadScene)
			{
				BackToRoom();
			}
			break;
		case ServerEventId.WillBackToRoomSceneReady:
			if (!string.IsNullOrEmpty(stringParam) && m_AllClientReadyToBackToRoomMap.ContainsKey(stringParam))
			{
				m_AllClientReadyToBackToRoomMap[stringParam] = true;
			}
			break;
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
		gamerInfo.AddIndexInRoomChangedCallback(this);
		UpdateObserverNumProperty();
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		gamerInfo.RemoveIndexInRoomChangedCallback(this);
		UpdateObserverNumProperty();
		if (m_MapsLoopController != null)
		{
			m_MapsLoopController.alreadyHasSkinAccountIdSet.Remove(gamerInfo.accountId);
			m_MapsLoopController.alrealdyHasSkinGamerInfoSet.Remove(gamerInfo);
		}
	}

	void GamerInfo.IIndexInRoomChangedCallback.OnIndexInRoomChanged(GamerInfo gamerInfo)
	{
		UpdateObserverNumProperty();
	}

	private void UpdateObserverNumProperty()
	{
		int num = 0;
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.waitingCharacterType == WaitingCharacterType.Spectator)
			{
				num++;
			}
		}
		if (num != SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.observerNum)
		{
			Debug.LogFormat("UpdateObserverNumProperty, observerNum:{0}", num);
			HeoGameProperty heoGameProperty = new HeoGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			heoGameProperty.observerNum = num;
			ServerAgent.singleton.UpdateGameProperty(heoGameProperty, delegate(bool success)
			{
				Debug.LogFormat("[MapsLoopController] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			});
		}
	}

	void MapsLoopController.IRandomMapListGeneratedCallbacks.OnRandomMapListGenerated(int[] mapIndexArray)
	{
		string mapIndexListStr = HelperUtil.MapIndexListToStr(mapIndexArray);
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.mapIndexListStr = mapIndexListStr;
	}
}
