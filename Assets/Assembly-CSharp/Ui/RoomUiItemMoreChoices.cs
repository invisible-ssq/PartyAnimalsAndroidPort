using System;
using Network.OrchestratorAgent;
using UnityEngine;

namespace Ui;

public class RoomUiItemMoreChoices : SbBehaviour
{
	public ViewRoomInfo viewRoomInfo;

	public JoinGameAsCharacter joinGameAsCharacter;

	public JoinGameAsObserver joinGameAsObserver;

	public OnlineMenu onlineMenu { get; set; }

	public HeoGameProperty heoGameProperty { get; set; }

	protected override void Awake()
	{
		base.Awake();
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDown = (Action)Delegate.Combine(backEventListener.onBackButtonDown, new Action(DestroyGameObject));
	}

	protected override void Start()
	{
		base.Start();
		if (heoGameProperty.curCharacterNum >= heoGameProperty.maxCharacterNum)
		{
			joinGameAsCharacter.Disable(disabled: true);
		}
		if (heoGameProperty.observerNum >= heoGameProperty.maxObserverNum)
		{
			joinGameAsObserver.Disable(disabled: true);
		}
		viewRoomInfo.AddButtonClickedAction(ShowRoomInfo);
		joinGameAsCharacter.AddButtonClickedAction(JoinGameAsCharacterImpl);
		joinGameAsObserver.AddButtonClickedAction(JoinGameAsObserverImpl);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		DestroyGameObject();
	}

	private void DestroyGameObject()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ShowRoomInfo(bool isSelected)
	{
		Debug.LogFormat("ShowRoomInfo");
		DestroyGameObject();
	}

	public void JoinGameAsCharacterImpl(bool isSelected)
	{
		Debug.LogFormat("JoinGameAsCharacterImpl");
		onlineMenu.ConnectRoom(heoGameProperty, isOberver: false);
		DestroyGameObject();
	}

	public void JoinGameAsObserverImpl(bool isSelected)
	{
		Debug.LogFormat("JoinGameAsObserverImpl");
		onlineMenu.ConnectRoom(heoGameProperty, isOberver: true);
		DestroyGameObject();
	}
}
