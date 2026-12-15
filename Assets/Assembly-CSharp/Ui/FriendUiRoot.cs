using Network.Account;
using UnityEngine;

namespace Ui;

public class FriendUiRoot : SbBehaviour, AccountManager.IOnlineStatusChangedCallback, IEventHandler<ClientEventId>
{
	public Transform background;

	private Waiting m_Waiting;

	protected override void Awake()
	{
		base.Awake();
		SingletonMonoBehaviour<NotificationManager>.singleton.friendUiRoot = this;
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	protected override void Start()
	{
		UpdateOnlineState(AccountManager.singleton.accountInfo.isOnline);
		AccountManager.singleton.AddOnlineStatusChangedCallback(this);
	}

	private void OnDestroy()
	{
		AccountManager.singleton.RemoveOnlineStatusChangedCallback(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void UpdateOnlineState(bool isOnline)
	{
		if (isOnline)
		{
			if (m_Waiting != null)
			{
				m_Waiting.DestroySelf();
				m_Waiting = null;
			}
		}
		else if (m_Waiting == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "Waiting";
			createUiItemTask.parentTransform = background;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_Waiting = gameObject.GetComponent<Waiting>();
			m_Waiting.SetText("Reconnecting...");
		}
	}

	void AccountManager.IOnlineStatusChangedCallback.OnOnlineStatusChanged(bool isOnline)
	{
		UpdateOnlineState(isOnline);
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}
}
