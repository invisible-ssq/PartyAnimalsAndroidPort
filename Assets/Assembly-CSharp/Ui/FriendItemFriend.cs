using Ui.GamepadIcon;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class FriendItemFriend : FriendItemBase, IGamerMenuHandler, IEventSystemHandler, GamepadIconHintSetting.IValidateChecker
{
	public CanvasGroup friendUiRootMask { get; set; }

	protected override void OnRightButtonClicked(bool isSelected)
	{
		base.OnRightButtonClicked(isSelected);
		ShowFriendMenu(KMInput.mousePosition);
	}

	bool IGamerMenuHandler.OnGamerMenu()
	{
		ShowFriendMenu(base.transform.position);
		return true;
	}

	private void ShowFriendMenu(Vector3 position)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "friendui",
			assetName = "FriendMenu"
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		gameObject.transform.position = position;
		FriendMenu component = gameObject.GetComponent<FriendMenu>();
		component.friendInfo = base.friendInfo;
		component.friendUiRootMask = friendUiRootMask;
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (EventSystem.current == null)
		{
			return false;
		}
		return EventSystem.current.currentSelectedGameObject == base.gameObject;
	}
}
