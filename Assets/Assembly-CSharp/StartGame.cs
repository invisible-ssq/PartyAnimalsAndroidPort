using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Network;
using UnityEngine;

public class StartGame : MonoBehaviour, IEventHandler<ServerEventId>
{
	private Dictionary<string, bool> m_AllClientReadyToStartDic = new Dictionary<string, bool>();

	public bool loadGameSceneStarted { get; private set; }

	private void Start()
	{
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.LoadGameScene, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ReadyToStartGame, this);
	}

	private void OnDestroy()
	{
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.LoadGameScene, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ReadyToStartGame, this);
	}

	private IEnumerator WaitAndLoadGameScene()
	{
		float migrateStartTime = Time.realtimeSinceStartup;
		m_AllClientReadyToStartDic.Clear();
		foreach (KeyValuePair<string, BoltConnection> keyValuePair in ServerManager.singleton.clientIdToConnectionDic)
		{
			m_AllClientReadyToStartDic.Add(keyValuePair.Key, value: false);
		}
		yield return new WaitUntil(() => Time.realtimeSinceStartup - migrateStartTime > 2f || m_AllClientReadyToStartDic.All((KeyValuePair<string, bool> pair) => pair.Value));
		SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex = 1;
		SingletonMonoBehaviour<MapsLoopController>.singleton.StartGame();
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string stringParam = eventTemplate.GetStringParam(0);
		switch (eventId)
		{
		case ServerEventId.LoadGameScene:
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.IsRoomModeCouldStart())
			{
				if (!loadGameSceneStarted && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo != null)
				{
					loadGameSceneStarted = true;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isGaming = true;
					if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList == null || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList.Length == 0)
					{
						SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = GlobalVariables.GameModeType.RandomTeam;
						int[] mapIndexList = HelperUtil.GenerateRandomMapList(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
						SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(HelperUtil.MapIndexListToStr(mapIndexList));
					}
					int num = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList[0];
					EventSender.SendServerToAllClientEvent(ClientEventId.ReadyToStartGame, num.ToString());
					StartCoroutine(WaitAndLoadGameScene());
				}
			}
			else if (!string.IsNullOrEmpty(stringParam))
			{
				EventSender.SendServerToSpecialClientEvent(ClientEventId.LoadGameSceneFailed, stringParam);
			}
			break;
		case ServerEventId.ReadyToStartGame:
			if (!string.IsNullOrEmpty(stringParam) && m_AllClientReadyToStartDic.ContainsKey(stringParam))
			{
				m_AllClientReadyToStartDic[stringParam] = true;
			}
			break;
		}
	}
}
