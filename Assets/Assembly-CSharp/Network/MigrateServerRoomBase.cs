using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

namespace Network;

public class MigrateServerRoomBase : MigrateServerBase
{
	public override void BackupHeoGamePropertyInfo()
	{
		Debug.LogFormat("[MigrateServerRoomBase] BackupHeoGamePropertyInfo");
		base.BackupHeoGamePropertyInfo();
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType = SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.closedSeatsMask = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState.GetClosedSeatsMask();
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.mapIndexListStr = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.currentIndex = SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ownerId = SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId;
	}

	public void CopyGamerInfosValueToHeoGamer()
	{
		Debug.LogFormat("[MigrateServerRoomBase] CopyGamerInfosValueToHeoGamer");
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			HeoGamer gamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(gamerInfo.accountId, gamerInfo.sessionId);
			if (gamer != null)
			{
				gamer.teamIndex = gamerInfo.teamIndex;
				gamer.roomIndex = gamerInfo.indexInRoom;
				gamer.aiDifficulty = gamerInfo.aiDifficulty;
				gamer.isReserved = true;
			}
		}
	}
}
