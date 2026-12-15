using System;
using System.Collections;
using Network;
using Ui;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class RoomSceneLoader : MonoBehaviour
{
	public Camera blendCamera;

	public Camera uiCamera;

	public PostProcessLayer postProcessLayer;

	[NonSerialized]
	public bool updateAccountState = true;

	private void Awake()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<WaitingSceneManager>();
		gameObject.AddComponent<WaitingCharacterManager>();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			gamerInfo.skinName = string.Empty;
		}
	}

	private IEnumerator Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.controllerAssignType = GamepadManager.ControllerAssignType.Room;
		}
		if (updateAccountState)
		{
			yield break;
		}
		new GameObject("RoomInfoManager", typeof(RoomInfoManager));
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected || !(SingletonMonoBehaviour<MenuUiRoot>.singleton != null))
		{
			yield break;
		}
		yield return new WaitUntil(() => !SingletonMonoBehaviour<MenuUiRoot>.singleton.isCreatingGameUi);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
		{
			string lastMenuName = SingletonMonoBehaviour<MenuUiRoot>.singleton.lastMenuName;
			Debug.LogFormat("[RoomSceneLoader] currentMenuName: {0}, lastMenuName: {1}, lastUnloadedScene: {2}", SingletonMonoBehaviour<MenuUiRoot>.singleton.GetCurrentMenuName(), lastMenuName, SingletonMonoBehaviour<StaticGameInfo>.singleton.lastActiveScene);
			if (lastMenuName == "ClientMenu" || lastMenuName == "HomeMenu3D")
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.PreCreateOnlineMenu();
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuToOnlineGame();
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.lastActiveScene == "HallScene")
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineMenuToOnlineGame();
			}
			else
			{
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.ShowOnlineGameDirectly();
			}
			SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.waitingSceneUiRootLocal.RemoveCallbacks();
			SingletonMonoBehaviour<MenuUiRoot>.singleton.waitingSceneUiRootOnline.RemoveCallbacks();
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.controllerAssignType = GamepadManager.ControllerAssignType.Passive;
		}
	}
}
