using I2.Loc;
using Network;
using UnityEngine;

namespace Ui;

public class BackToRoom : SbBehaviour
{
	public PauseMenu3D pauseMenu3D;

	private bool m_ShowPauseMenu3DAfterCancel = false;

	protected override void OnButtonClicked(bool isSelected)
	{
		Debug.LogFormat("BackToRoom");
		base.OnButtonClicked(isSelected);
		string back_to_lobby_ = ScriptLocalization.MessageBox.Back_to_lobby_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowQuitMessgeBox(back_to_lobby_, delegate(bool isOk)
		{
			if (isOk)
			{
				OnOkClicked();
			}
			else if (m_ShowPauseMenu3DAfterCancel)
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowPauseMenu3D(PauseMenu3D.BackType.ToLobby);
			}
		});
		if (pauseMenu3D != null)
		{
			pauseMenu3D.SlideOutAndDestroy();
			m_ShowPauseMenu3DAfterCancel = true;
		}
	}

	private void OnOkClicked()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				EventSender.SendClientToServerEvent(ServerEventId.BackToRoomScene, SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode.ToString());
			}
		}
		else
		{
			EventSender.SendClientToServerEvent(ServerEventId.BackToRoomScene, SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode.ToString());
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.showLoadingSceneAfterEnding = false;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator != null)
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StopCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator = null;
		}
	}
}
