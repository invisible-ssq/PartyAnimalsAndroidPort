using I2.Loc;
using Network;
using UnityEngine;

namespace Ui;

public class ExitGameInRoom : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		Debug.Log("[ExitGameInRoom] OnButtonClicked");
		base.OnButtonClicked(isSelected);
		if (m_SpriteButton.isDisabled)
		{
			return;
		}
		string exit_current_lobby_ = ScriptLocalization.MessageBox.Exit_current_lobby_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowQuitMessgeBox(exit_current_lobby_, delegate(bool isOk)
		{
			if (isOk)
			{
				OnOkClicked();
			}
		});
	}

	private static void OnOkClicked()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.LocalGameToMainMenu(delegate
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default, async: true);
			});
		}
		else
		{
			EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.ExitGame_Room_Custom_Server.ToString());
		}
	}
}
