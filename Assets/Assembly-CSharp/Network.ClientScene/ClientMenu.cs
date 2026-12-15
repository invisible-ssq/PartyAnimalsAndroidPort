using System;
using System.Collections.Generic;
using System.Text;
using Network.Account;
using UdpKit;
using Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Network.ClientScene;

public class ClientMenu : MonoBehaviour, ClientManager.IConnectionStatesCallback
{
	public InputField SvrIpField;

	public InputField portField;

	public Button ConnServerBtn;

	public Button ConnLocalHostBtn;

	public Button SearchSvrBtn;

	public SpriteButton ObserverSpriteButton;

	public InputField passwordInputField;

	private string m_Ip;

	private int m_Port;

	private string m_PlayerName;

	private bool m_IsSearching;

	private bool m_IsConnecting;

	private bool m_SearchClicked;

	private bool m_IsObserver;

	public GameObject configRoot;

	private void Awake()
	{
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.priority = BackEventPriority.Low;
		backEventListener.onBackButtonDown = (Action)Delegate.Combine(backEventListener.onBackButtonDown, (Action)delegate
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("LanMenu");
		});
	}

	private void Start()
	{
		m_PlayerName = PlayerPrefs.GetString("name", null);
		m_Ip = "192.168.1.233";
		m_Port = 27000;
		SvrIpField.text = m_Ip;
		portField.text = m_Port.ToString();
		if (AccountManager.singleton.accountInfo != null)
		{
			m_PlayerName = AccountManager.singleton.accountInfo.displayName;
		}
		if (string.IsNullOrEmpty(m_PlayerName))
		{
			if (string.IsNullOrEmpty(Environment.UserName))
			{
				m_PlayerName = SystemInfo.deviceName;
			}
			else
			{
				m_PlayerName = Environment.UserName;
			}
		}
		m_PlayerName = m_PlayerName.Replace(" ", string.Empty);
		byte[] bytes = Encoding.UTF8.GetBytes(m_PlayerName);
		while (bytes.Length > 18)
		{
			m_PlayerName = m_PlayerName.Remove(m_PlayerName.Length - 1);
			bytes = Encoding.UTF8.GetBytes(m_PlayerName);
		}
		ConnServerBtn.onClick.AddListener(OnConnSvrClicked);
		ConnLocalHostBtn.onClick.AddListener(OnConnLocalHostClicked);
		SearchSvrBtn.onClick.AddListener(OnSearchSvrClicked);
		SpriteButton observerSpriteButton = ObserverSpriteButton;
		observerSpriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(observerSpriteButton.onButtonClicked, new Action<bool>(OnOberverToggleSwitched));
	}

	public void OnOberverToggleSwitched(bool isChecked)
	{
		m_IsObserver = isChecked;
	}

	private void OnConnSvrClicked()
	{
		m_Ip = SvrIpField.text;
		if (!int.TryParse(portField.text, out m_Port))
		{
			m_Port = 27000;
		}
		SavePlayerName();
		DisableUiOnCanvas();
		StartConnect();
	}

	private void SavePlayerName()
	{
		PlayerPrefs.SetString("name", m_PlayerName);
	}

	public void OnConnLocalHostClicked()
	{
		SavePlayerName();
		m_Ip = "127.0.0.1";
		m_Port = 27000;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ResetUiByGameModeType();
		StartConnect();
	}

	private void OnSearchSvrClicked()
	{
		SavePlayerName();
		m_SearchClicked = true;
		StartConnect();
	}

	private void DisableUiOnCanvas()
	{
	}

	private void EnableUiOnCanvas()
	{
	}

	private void OnDropdownItemClicked(int value)
	{
	}

	private void Update()
	{
		if (BoltNetwork.isRunning)
		{
			DisableUiOnCanvas();
		}
		else
		{
			EnableUiOnCanvas();
		}
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 250, 500f, 500f));
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.box);
		gUIStyle.fontSize = 20;
		if (m_IsConnecting)
		{
			GUILayout.FlexibleSpace();
			GUILayout.TextArea("Connecting...", gUIStyle, GUILayout.ExpandWidth(expand: true));
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Cancel", gUIStyle, GUILayout.ExpandWidth(expand: true)))
			{
				ClientManager.Disconnect();
				m_IsConnecting = false;
			}
			GUILayout.FlexibleSpace();
		}
		else if (m_IsSearching)
		{
			GUILayout.FlexibleSpace();
			GUILayout.TextField("Found Server count = " + BoltNetwork.SessionList.Count, gUIStyle, GUILayout.ExpandWidth(expand: true));
			GUILayout.FlexibleSpace();
			if (BoltNetwork.SessionList.Count > 0)
			{
				foreach (KeyValuePair<Guid, UdpSession> session in BoltNetwork.SessionList)
				{
					if (GUILayout.Button(session.Value.HostName, gUIStyle, GUILayout.ExpandHeight(expand: true)))
					{
						Connect(session.Value.LanEndPoint);
					}
				}
			}
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Cancel", gUIStyle))
			{
				m_IsSearching = false;
			}
			GUILayout.FlexibleSpace();
		}
		GUILayout.EndArea();
	}

	public void StartConnect()
	{
		if (m_SearchClicked)
		{
			ClientManager.singleton.StartSearchLanGames();
			m_SearchClicked = false;
			m_IsSearching = true;
		}
		else
		{
			Connect(GetServerFromCommandLine());
		}
	}

	private void Connect(UdpEndPoint udpEndPoint)
	{
		LoginToken loginToken = new LoginToken
		{
			playerId = AccountManager.singleton.accountInfo.id,
			name = m_PlayerName,
			indexInRoom = (m_IsObserver ? 9 : 0),
			sceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexListStr,
			gameModeType = (int)SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType,
			maxPlayerNum = 8,
			password = passwordInputField.text
		};
		loginToken.sessionId[0] = HelperUtil.GeneratePlayerSessionForLan(AccountManager.singleton.accountInfo.id);
		ClientManager.singleton.Connect(udpEndPoint, loginToken);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanConnection = true;
		m_IsConnecting = true;
	}

	private UdpEndPoint GetServerFromCommandLine()
	{
		UdpEndPoint result = UdpEndPoint.Parse($"{m_Ip}:{m_Port}");
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i] == "-serverUrl" && i + 1 < commandLineArgs.Length)
			{
				try
				{
					result = UdpEndPoint.Parse(commandLineArgs[i + 1]);
				}
				catch (NullReferenceException)
				{
				}
				catch (FormatException)
				{
				}
			}
		}
		return result;
	}

	public void OnConnectSucceeded()
	{
	}

	public void OnConnectFailed()
	{
		m_IsConnecting = false;
	}
}
