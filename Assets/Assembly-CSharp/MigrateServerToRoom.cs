using Network;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

public class MigrateServerToRoom : MigrateServerRoomBase, GameStateManager.IGamePhaseChangeCallBacks
{
	protected override void Start()
	{
		base.Start();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (SingletonMonoBehaviour<MapsLoopController>.singleton == null || SingletonMonoBehaviour<NetworkInfoManager>.singleton == null || SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty == null || SingletonMonoBehaviour<MapsLoopController>.singleton.IsMapIndexValid(SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex) || SingletonMonoBehaviour<NetworkInfoManager>.singleton.loadedGameSceneCount < 40)
		{
			return;
		}
		switch (gameState)
		{
		case GameStateManager.GameState.Ending:
			if (BoltNetwork.isServer)
			{
				SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isGaming = false;
				SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.UpdateCurMapId(0);
				BackupHeoGamePropertyInfo();
				CopyGamerInfosValueToHeoGamer();
				if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode)
				{
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id = "HeoGamePropertyIdForLan";
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ip = SingletonMonoBehaviour<StaticGameInfo>.singleton.lastServerIp;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.port = SingletonMonoBehaviour<StaticGameInfo>.singleton.lastServerPort;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated = true;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateServerDone = false;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed = false;
					MigrateServerCreateDone(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
					BackupAllHeoGamersForLan();
				}
				else
				{
					Debug.LogFormat("[MigrateServerToRoom] MigrateServerRoomMode heoGameProperty:{0}", SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated = true;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isMigrateServerDone = false;
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.isCreateNewRoomSucceed = false;
					ServerAgent.singleton.MigrateServerRoomMode(MigrateServerCreateDone, isToBattle: false);
				}
			}
			break;
		case GameStateManager.GameState.ReloadScene:
			if (BoltNetwork.isServer && SingletonMonoBehaviour<NetworkInfoManager>.singleton.isTryMigrated)
			{
				StartCoroutine(CheckMigrateResult());
			}
			break;
		}
	}
}
