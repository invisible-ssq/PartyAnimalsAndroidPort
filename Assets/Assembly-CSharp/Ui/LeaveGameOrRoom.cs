using I2.Loc;
using Network;
using UnityEngine.SceneManagement;

namespace Ui;

public class LeaveGameOrRoom : SbBehaviour
{
	public PauseMenu3D pauseMenu3D;

	public Localize textNormalLocalize;

	public Localize textHoverLocalize;

	protected override void Awake()
	{
		base.Awake();
		string empty = string.Empty;
		string currentActiveScene = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene;
		empty = ((currentActiveScene == "RoomScene") ? "EscMenu/EXIT LOBBY" : ((!(currentActiveScene == "000_Tutorial")) ? "EscMenu/LEAVE GAME" : "EscMenu/LEAVE TUTORIAL"));
		textNormalLocalize.SetTerm(empty);
		textHoverLocalize.SetTerm(empty);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		string empty = string.Empty;
		string currentActiveScene = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene;
		empty = ((currentActiveScene == "RoomScene") ? ScriptLocalization.MessageBox.Exit_current_lobby_ : ((!(currentActiveScene == "000_Tutorial")) ? ScriptLocalization.MessageBox.Leave_game_ : ScriptLocalization.MessageBox.Leave_tutorial_));
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowQuitMessgeBox(empty, delegate(bool isOk)
		{
			if (isOk)
			{
				OnOkClicked();
			}
			else
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowPauseMenu3D(PauseMenu3D.BackType.LeaveRoom);
			}
		});
		pauseMenu3D.SlideOutAndDestroy();
	}

	private void OnOkClicked()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
			{
				EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.Esc_Match_Server.ToString());
			}
			else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				if (HelperUtil.IsGameScene(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene))
				{
					EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.Esc_Room_Server.ToString());
				}
				else
				{
					EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.ExitGame_Room_Custom_Server.ToString());
				}
			}
		}
		else
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = "HallScene";
			if (HelperUtil.IsGameScene(SceneManager.GetActiveScene().name) || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "000_Tutorial")
			{
				if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName))
				{
					SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
					{
						SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default, async: true);
						if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null)
						{
							SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
						}
					});
				}
				else
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default, async: true);
					SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
				}
			}
			else
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.LocalGameToMainMenu(delegate
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default, async: true);
				});
			}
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
