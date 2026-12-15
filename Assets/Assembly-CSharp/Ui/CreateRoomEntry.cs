using System;
using I2.Loc;
using Network.Account;
using Network.OrchestratorAgent;

namespace Ui;

public class CreateRoomEntry : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SetModeAndMapsRoot setModeAndMapsRoot = SingletonMonoBehaviour<RootCanvas>.singleton.ShowSetModeAndMapsRoot(SetModeAndMapsRoot.UiPurposeType.Create);
		setModeAndMapsRoot.ShowMode();
		setModeAndMapsRoot.SetConfigResultCallback(ConfigDone);
	}

	private void ConfigDone(GameMapConfigData gameMapConfigData)
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = gameMapConfigData.gameModeType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(gameMapConfigData.mapIndexListStr);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode)
		{
			return;
		}
		HeoGameProperty heoGameProperty = new HeoGameProperty();
		heoGameProperty.isLanMode = false;
		heoGameProperty.isRoomMode = true;
		heoGameProperty.roomName = AccountManager.singleton.accountInfo.displayName + ScriptLocalization.Lobby._s_Game;
		heoGameProperty.ownerId = AccountManager.singleton.accountInfo.id;
		heoGameProperty.gameModeType = SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType;
		heoGameProperty.closedSeatsMask = 0;
		heoGameProperty.createTime = DateTime.UtcNow.Ticks / 10000000;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.CREATING;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.CreateNewRoomAsync(heoGameProperty, delegate(CreateRoomStatus status)
		{
			if (status.status != CreateRoomStatus.Status.Success)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = GlobalVariables.GameModeType.Unknown;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(string.Empty);
			}
		});
	}
}
