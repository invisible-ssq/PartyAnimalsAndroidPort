using Network.Account;
using UnityEngine;

namespace Ui;

public class CustomGame : SbBehaviour
{
	private bool m_IsCustomGameDisabled;

	private MainMenuButton3D m_CustomGameMenu3D;

	private bool m_FakeData;

	public bool isCustomGameDisabled
	{
		get
		{
			return m_IsCustomGameDisabled;
		}
		set
		{
			if (m_IsCustomGameDisabled != value)
			{
				m_IsCustomGameDisabled = value;
				Debug.LogFormat("[CustomGame] new isCustomGameDisabled:{0}", m_IsCustomGameDisabled);
				m_SpriteButton.TweenToDisabled(m_IsCustomGameDisabled);
				if (m_IsCustomGameDisabled)
				{
					m_CustomGameMenu3D.TweenNormalMesh(0.5f);
				}
				else
				{
					m_CustomGameMenu3D.TweenNormalMesh(1f);
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_CustomGameMenu3D = GetComponent<MainMenuButton3D>();
		m_FakeData = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("RoomListFakeData", defaultValue: false);
	}

	private void Update()
	{
		if (m_FakeData && (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode))
		{
			isCustomGameDisabled = false;
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode || !AccountManager.singleton.isAuthenticated || !AccountManager.singleton.accountInfo.isOnline)
		{
			isCustomGameDisabled = true;
		}
		else
		{
			isCustomGameDisabled = false;
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (m_CustomGameMenu3D.isInInterval)
		{
			return;
		}
		m_CustomGameMenu3D.isInInterval = true;
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(m_CustomGameMenu3D.ButtonClickInterval());
		if (m_FakeData && (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode || SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode))
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.needExtraDelay = true;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuToOnlineMenu();
			return;
		}
		MenuUiRoot.CheckAndConnect();
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.CheckSystemTime());
		if (AccountManager.singleton.isAuthenticated)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.needExtraDelay = true;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.MainMenuToOnlineMenu();
		}
		else
		{
			Debug.LogErrorFormat("CustomGame.OnButtonClicked: error--Account is not authenticated!");
		}
	}
}
