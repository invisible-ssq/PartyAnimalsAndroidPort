using System;
using System.Collections;
using System.Collections.Generic;
using Network.ClientScene;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoLauncher : MonoBehaviour
{
	public enum ServerClientMode
	{
		Unknown,
		Server,
		Client,
		Local
	}

	public enum LaunchType
	{
		None,
		Client,
		Server,
		Local
	}

	private bool m_NewSceneLoaded;

	private string m_LastSceneName;

	private string m_NewSceneName;

	private List<string> m_CommandLineParams = new List<string>();

	private ServerClientMode m_ServerClientMode = ServerClientMode.Unknown;

	public LaunchType launchType = LaunchType.None;

	public bool isObserverMode = false;

	public int selectedGameModeTypeIndex = 0;

	public GlobalVariables.GameModeType gameModeType = GlobalVariables.GameModeType.Unknown;

	public string mapIndexListStr = string.Empty;

	private void Awake()
	{
		string commandLine = Environment.CommandLine;
		launchType = LaunchType.None;
		isObserverMode = false;
		selectedGameModeTypeIndex = 0;
		gameModeType = GlobalVariables.GameModeType.Unknown;
		mapIndexListStr = string.Empty;
		if (gameModeType == GlobalVariables.GameModeType.Unknown)
		{
			gameModeType = (GlobalVariables.GameModeType)selectedGameModeTypeIndex;
		}
		m_CommandLineParams = new List<string>(commandLine.Split(' '));
		if (m_CommandLineParams.Contains("-server"))
		{
			m_ServerClientMode = ServerClientMode.Server;
		}
		else if (m_CommandLineParams.Contains("-client"))
		{
			m_ServerClientMode = ServerClientMode.Client;
			if (m_CommandLineParams.Contains("-gameModeType"))
			{
				int num = m_CommandLineParams.IndexOf("-gameModeType");
				gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), m_CommandLineParams[num + 1]);
			}
			if (m_CommandLineParams.Contains("-mapIndexListStr"))
			{
				int num2 = m_CommandLineParams.IndexOf("-mapIndexListStr");
				mapIndexListStr = m_CommandLineParams[num2 + 1];
			}
		}
		else
		{
			if (!m_CommandLineParams.Contains("-local"))
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			m_ServerClientMode = ServerClientMode.Local;
			if (m_CommandLineParams.Contains("-gameModeType"))
			{
				int num3 = m_CommandLineParams.IndexOf("-gameModeType");
				gameModeType = (GlobalVariables.GameModeType)Enum.Parse(typeof(GlobalVariables.GameModeType), m_CommandLineParams[num3 + 1]);
			}
			if (m_CommandLineParams.Contains("-mapIndexListStr"))
			{
				int num4 = m_CommandLineParams.IndexOf("-mapIndexListStr");
				mapIndexListStr = m_CommandLineParams[num4 + 1];
			}
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		StartCoroutine(AutoLaunch());
	}

	private IEnumerator AutoLaunch()
	{
		LanMode lanMode = UnityEngine.Object.FindObjectOfType<LanMode>();
		while (lanMode == null)
		{
			yield return new WaitForSeconds(1f);
			lanMode = UnityEngine.Object.FindObjectOfType<LanMode>();
		}
		lanMode.EnterLanMode();
		MainMenu mainMenu = UnityEngine.Object.FindObjectOfType<MainMenu>();
		while (mainMenu == null)
		{
			yield return new WaitForSeconds(1f);
			mainMenu = UnityEngine.Object.FindObjectOfType<MainMenu>();
		}
		if (m_ServerClientMode == ServerClientMode.Local)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = gameModeType;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(mapIndexListStr);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.reselectCharacterEveryGame = true;
			GameObject go = new GameObject("OfflineManager");
			go.AddComponent<OfflineManager>();
			UnityEngine.Object.DontDestroyOnLoad(go);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.isInitMenuUiInRoomSceneDone = false;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.ResetUiByGameModeType();
			SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuToLocalGame(delegate
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd = true;
				SceneManager.LoadSceneAsync("RoomScene");
			});
			yield break;
		}
		mainMenu.OnLanBtnClicked();
		LanMenu lanMenu = UnityEngine.Object.FindObjectOfType<LanMenu>();
		while (lanMenu == null)
		{
			yield return new WaitForSeconds(1f);
			lanMenu = UnityEngine.Object.FindObjectOfType<LanMenu>();
		}
		if (m_ServerClientMode == ServerClientMode.Server)
		{
			lanMenu.startApplicationAsServer.ShowMenu();
			ServerMenu serverMenu = UnityEngine.Object.FindObjectOfType<ServerMenu>();
			while (serverMenu == null)
			{
				yield return new WaitForSeconds(1f);
				serverMenu = UnityEngine.Object.FindObjectOfType<ServerMenu>();
			}
			yield return null;
			serverMenu.OnStartServerClicked();
			yield break;
		}
		lanMenu.startApplicationAsClient.ShowMenu();
		ClientMenu clientMenu = UnityEngine.Object.FindObjectOfType<ClientMenu>();
		while (clientMenu == null)
		{
			yield return new WaitForSeconds(1f);
			clientMenu = UnityEngine.Object.FindObjectOfType<ClientMenu>();
		}
		yield return null;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = gameModeType;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.SetMapIndexListStr(mapIndexListStr);
		clientMenu.OnConnLocalHostClicked();
		if (m_CommandLineParams.Contains("-observer"))
		{
			clientMenu.OnOberverToggleSwitched(isChecked: true);
		}
	}
}
