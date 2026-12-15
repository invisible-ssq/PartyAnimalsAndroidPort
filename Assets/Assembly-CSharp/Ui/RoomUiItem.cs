using System;
using ConfigData;
using I2.Loc;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomUiItem : SbBehaviour
{
	public Sprite pingLow;

	public Sprite pingMiddle;

	public Sprite pingHigh;

	public Sprite pingSuperHigh;

	public Sprite pingInvalid;

	public Text roomName;

	public Image map;

	public Text roomCapacity;

	public Text mode;

	public Image ping;

	public Text status;

	public GameObject observerAndPrivate;

	public GameObject observerIcon;

	public GameObject privateIcon;

	public Image mapImage;

	public PingTip pingTip;

	private Localize m_ModeLocalize;

	private Localize m_StatusLocalize;

	private RoomSettingType m_RoomSettingType;

	private Action<HeoGameProperty> joinClickCallback;

	private Action<HeoGameProperty> observeClickCallback;

	private int m_MapIndex = 0;

	private HeoGameProperty m_HeoGameProperty;

	public int mapIndex
	{
		get
		{
			return m_MapIndex;
		}
		set
		{
			if (m_MapIndex == value)
			{
				return;
			}
			SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(value);
			if (selectableSceneBy != null)
			{
				Sprite sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", selectableSceneBy.sceneName);
				if (sprite != null)
				{
					mapImage.sprite = sprite;
					m_MapIndex = value;
				}
			}
		}
	}

	public HeoGameProperty heoGameProperty
	{
		get
		{
			return m_HeoGameProperty;
		}
		set
		{
			if (m_HeoGameProperty != value)
			{
				m_HeoGameProperty = value;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_ModeLocalize = mode.GetComponent<Localize>();
		m_StatusLocalize = status.GetComponent<Localize>();
	}

	private void Update()
	{
		if (heoGameProperty == null)
		{
			roomName.text = string.Empty;
			mode.text = string.Empty;
			roomCapacity.text = string.Empty;
			status.text = string.Empty;
			ping.sprite = null;
			m_RoomSettingType = RoomSettingType.None;
		}
		else
		{
			mapIndex = heoGameProperty.curMapId;
			if (!heoGameProperty.hadMigrated)
			{
				roomName.text = heoGameProperty.roomName;
			}
			string term = GlobalVariables.GameModeTypeToString(heoGameProperty.gameModeType);
			m_ModeLocalize.SetTerm(term);
			roomCapacity.text = $"{heoGameProperty.curCharacterNum}/{heoGameProperty.maxCharacterNum}";
			if (heoGameProperty.isGaming)
			{
				m_StatusLocalize.SetTerm("LobbyList/In Game");
			}
			else
			{
				m_StatusLocalize.SetTerm("LobbyList/Waiting");
			}
			if (heoGameProperty.ping == -1)
			{
				ping.sprite = pingInvalid;
			}
			else
			{
				ping.sprite = GetPingType(heoGameProperty.ping);
			}
			pingTip.ping = heoGameProperty.ping;
			if (heoGameProperty.observerNum >= heoGameProperty.maxObserverNum)
			{
				m_RoomSettingType |= RoomSettingType.NoMoreObserver;
			}
			else
			{
				m_RoomSettingType &= (RoomSettingType)(-2);
			}
			if (!string.IsNullOrEmpty(heoGameProperty.pwdHash))
			{
				m_RoomSettingType |= RoomSettingType.Private;
			}
			else
			{
				m_RoomSettingType &= (RoomSettingType)(-3);
			}
		}
		UpdateRoomSettingStatus();
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		OnJoinClicked();
	}

	public void OnJoinClicked()
	{
		if (joinClickCallback != null)
		{
			joinClickCallback(m_HeoGameProperty);
		}
	}

	private void OnObserveClicked()
	{
		if (observeClickCallback != null)
		{
			observeClickCallback(m_HeoGameProperty);
		}
	}

	public void SetJoinClickCallback(Action<HeoGameProperty> callback)
	{
		joinClickCallback = callback;
	}

	public void SetObserveClickCallback(Action<HeoGameProperty> callback)
	{
		observeClickCallback = callback;
	}

	private Sprite GetPingType(int ping)
	{
		if (ping < 30)
		{
			return pingLow;
		}
		if (ping >= 30 && ping < 60)
		{
			return pingMiddle;
		}
		if (ping >= 60 && ping < 100)
		{
			return pingHigh;
		}
		return pingSuperHigh;
	}

	public void SetRoomInfo(HeoGameProperty roomProperty)
	{
		heoGameProperty = roomProperty;
	}

	private void UpdateRoomSettingStatus()
	{
		if ((m_RoomSettingType & RoomSettingType.NoMoreObserver) == RoomSettingType.NoMoreObserver && (m_RoomSettingType & RoomSettingType.Private) == RoomSettingType.Private)
		{
			observerAndPrivate.SetActive(value: true);
			observerIcon.SetActive(value: false);
			privateIcon.SetActive(value: false);
		}
		else
		{
			observerIcon.SetActive((m_RoomSettingType & RoomSettingType.NoMoreObserver) == RoomSettingType.NoMoreObserver);
			privateIcon.SetActive((m_RoomSettingType & RoomSettingType.Private) == RoomSettingType.Private);
		}
	}
}
