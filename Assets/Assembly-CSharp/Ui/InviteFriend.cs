using Network;
using Network.OrchestratorAgent;
using UnityEngine;

namespace Ui;

public class InviteFriend : FriendMenuBase
{
	public GameObject friendState;

	public void OnButtonSubmit(bool isSelected)
	{
		if (base.isActiveAndEnabled)
		{
			OnButtonClicked(isSelected);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		Debug.LogFormat("[InviteFriend] OnButtonClicked id:{0}", base.friendInfo.id);
		base.OnButtonClicked(isSelected);
		NetworkAccountInfo currentNetworkAccountInfo = SingletonMonoBehaviour<NetworkAccountInfoManager>.singleton.currentNetworkAccountInfo;
		if (currentNetworkAccountInfo != null)
		{
			ClientAgent.singleton.InviteFriend(base.friendInfo.id, SingletonMonoBehaviour<RoomInfoManager>.singleton.currentSelectIndexInRoom, currentNetworkAccountInfo.invitationToken);
		}
		else
		{
			Debug.LogError("[InviteFriend] OnButtonClicked networkAccountInfo is null}");
		}
		base.gameObject.SetActive(value: false);
		friendState.SetActive(value: true);
	}
}
