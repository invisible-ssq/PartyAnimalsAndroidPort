namespace Ui;

public class WindowUiBase : UiBase, IEventHandler<ClientEventId>, NotificationManager.IFriendInvitationAcceptCallbacks
{
	protected override UiType selfUiType => UiType.Popup;

	protected override void Awake()
	{
		base.Awake();
		SingletonMonoBehaviour<RootCanvas>.singleton.InvokeWindowShowCallback(show: true, this);
		SingletonMonoBehaviour<NotificationManager>.singleton.AddFriendInvitationAcceptCallback(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<RootCanvas>.singleton != null)
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.InvokeWindowShowCallback(show: false, this);
		}
		if (SingletonMonoBehaviour<NotificationManager>.singleton != null)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.RemoveFriendInvitationAcceptCallback(this);
		}
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	protected virtual void FriendInvitationAcceptHandler()
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}

	void NotificationManager.IFriendInvitationAcceptCallbacks.OnFriendInvitationAccept()
	{
		FriendInvitationAcceptHandler();
	}
}
