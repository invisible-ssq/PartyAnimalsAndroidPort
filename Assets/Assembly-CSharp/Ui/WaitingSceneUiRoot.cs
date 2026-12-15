using ConfigData;
using I2.Loc;
using Network;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class WaitingSceneUiRoot : MonoBehaviour, RoomInfoManager.IRoomNameChangedCallbacks
{
	public Text gameModeText;

	public Text roomNameText;

	public RoomNameEdit roomNameEdit;

	public Transform colorMaskAlpha;

	public LoadGameSceneNetworkEntity loadGameSceneNetworkEntity;

	public Image mapImage;

	public Image mapBorder;

	public ModeMapSettingEntry modeMapSettingEntry;

	private Localize m_GameModeLocalize;

	private int m_CurrentMapImageIndex = 0;

	private bool m_IsShowAfkWarningLastFrame = false;

	public WaitingCharactersUiRoot waitingCharactersUiRoot { get; set; }

	public bool isLocalGame { get; set; }

	public PrivateRoomSetter privateRoomSetter { get; set; }

	private void Awake()
	{
		m_GameModeLocalize = gameModeText.GetComponent<Localize>();
	}

	private void Start()
	{
		GameObject gameObject = ((!isLocalGame) ? SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("roomsceneui3d", "WaitingCharactersUiRoot3D_OnlineGame", "WaitingCharactersUiRoot3D_OnlineGame", base.transform) : SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("roomsceneui3d", "WaitingCharactersUiRoot3D_LocalGame", "WaitingCharactersUiRoot3D_LocalGame", base.transform));
		waitingCharactersUiRoot = gameObject.GetComponent<WaitingCharactersUiRoot>();
		waitingCharactersUiRoot.waitingSceneUiRoot = this;
		colorMaskAlpha.SetAsLastSibling();
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<MenuUiRoot>.singleton.isInitMenuUiInRoomSceneDone)
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			string term = GlobalVariables.GameModeTypeToString(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
			m_GameModeLocalize.SetTerm(term);
			switch (SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType)
			{
			case GlobalVariables.GameModeType.DeathMatchSolo:
			case GlobalVariables.GameModeType.DeathMatchTeamMode:
				gameModeText.color = new Color(1f, 0.57254905f, 26f / 85f, gameModeText.color.a);
				break;
			case GlobalVariables.GameModeType.RoundBaseSolo:
				gameModeText.color = new Color(1f, 64f / 85f, 0f, gameModeText.color.a);
				break;
			case GlobalVariables.GameModeType.CaptureTheFlagTeamMode:
				gameModeText.color = new Color(38f / 85f, 0.6784314f, 1f, gameModeText.color.a);
				break;
			case GlobalVariables.GameModeType.RandomTeam:
				gameModeText.color = new Color(46f / 51f, 0.75686276f, 0.52156866f, gameModeText.color.a);
				break;
			}
		}
		if (SingletonMonoBehaviour<WaitingSceneManager>.singleton == null)
		{
			m_IsShowAfkWarningLastFrame = false;
		}
		else
		{
			if (m_IsShowAfkWarningLastFrame)
			{
				if (!SingletonMonoBehaviour<WaitingSceneManager>.singleton.showAfkWarning)
				{
					SingletonMonoBehaviour<RootCanvas>.singleton.DestroyAfkWarning();
				}
			}
			else if (SingletonMonoBehaviour<WaitingSceneManager>.singleton.showAfkWarning)
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.CreateAfkWarning();
			}
			m_IsShowAfkWarningLastFrame = SingletonMonoBehaviour<WaitingSceneManager>.singleton.showAfkWarning;
		}
		if (SingletonMonoBehaviour<MapsLoopController>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo != null)
		{
			int[] mapIndexList = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.mapIndexList;
			if (mapIndexList != null && mapIndexList.Length != 0)
			{
				int num = mapIndexList[0];
				if (num != m_CurrentMapImageIndex)
				{
					SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(num);
					if (selectableSceneBy != null)
					{
						Sprite sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", selectableSceneBy.sceneName);
						if (sprite != null)
						{
							mapImage.sprite = sprite;
							mapBorder.enabled = true;
						}
						m_CurrentMapImageIndex = num;
					}
				}
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			if (!modeMapSettingEntry.gameObject.activeSelf)
			{
				modeMapSettingEntry.gameObject.SetActive(value: true);
			}
		}
		else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton == null || string.IsNullOrEmpty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId))
		{
			modeMapSettingEntry.gameObject.SetActive(value: false);
		}
		else if (!modeMapSettingEntry.gameObject.activeSelf)
		{
			modeMapSettingEntry.gameObject.SetActive(value: true);
		}
	}

	private void OnDisable()
	{
		gameModeText.text = string.Empty;
	}

	private void OnDestroy()
	{
		RemoveCallbacks();
	}

	public void Init()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			roomNameText.text = AccountManager.singleton.accountInfo.displayName + ScriptLocalization.Lobby._s_Game;
		}
		waitingCharactersUiRoot.Init();
		if (privateRoomSetter != null)
		{
			privateRoomSetter.Init();
		}
		if (loadGameSceneNetworkEntity != null)
		{
			loadGameSceneNetworkEntity.Init();
		}
	}

	public void ResetUi()
	{
		waitingCharactersUiRoot.ShowUiByGameModeType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType, 0f);
		waitingCharactersUiRoot.ResetUi();
		m_GameModeLocalize.SetTerm("GameModes/Empty");
		roomNameText.text = string.Empty;
		mapImage.sprite = null;
		mapBorder.enabled = false;
		m_CurrentMapImageIndex = 0;
	}

	public void AddCallbacks()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SingletonMonoBehaviour<RoomInfoManager>.singleton.AddRoomNameChangeCallback(this);
		}
		waitingCharactersUiRoot.AddCallbacks();
		if (privateRoomSetter != null)
		{
			privateRoomSetter.AddCallbacks();
		}
		if (loadGameSceneNetworkEntity != null)
		{
			loadGameSceneNetworkEntity.AddCallbacks();
		}
	}

	public void RemoveCallbacks()
	{
		if (SingletonMonoBehaviour<RoomInfoManager>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SingletonMonoBehaviour<RoomInfoManager>.singleton.RemoveRoomNameChangeCallback(this);
		}
		if (waitingCharactersUiRoot != null)
		{
			waitingCharactersUiRoot.RemoveCallbacks();
		}
		if (privateRoomSetter != null)
		{
			privateRoomSetter.RemoveCallbacks();
		}
		if (loadGameSceneNetworkEntity != null)
		{
			loadGameSceneNetworkEntity.RemoveCallbacks();
		}
	}

	void RoomInfoManager.IRoomNameChangedCallbacks.OnRoomNameChanged(string oldName, string newName)
	{
		if (roomNameEdit != null)
		{
			Debug.LogFormat("[WaitingSceneUiRoot] OnRoomNameChanged oldName: {0}, newName: {1}", oldName, newName);
			roomNameEdit.UpdateRoomName(SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner, newName);
		}
	}
}
