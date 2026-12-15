using System;
using System.Collections.Generic;
using Network.OrchestratorAgent;

namespace Network.Account;

public class NoPlatformFriendsManager : PlayerFriendsManager
{
	public override void Init()
	{
	}

	public override FriendInfo GetFriendInfoById(string id)
	{
		return null;
	}

	public override void Refresh()
	{
	}

	protected override void ClearData()
	{
	}

	public override void RequestFriend(string id)
	{
	}

	public override void AcceptFriend(string id)
	{
	}

	public override void DeclineFriend(string id)
	{
	}

	public override void DeleteFriend(string id)
	{
	}

	public override void SearchPlayers(string id, string specialId, string userName, string displayName, Action<List<FriendInfo>> callback)
	{
	}

	public override void InviteFriend(string id, HeoGameProperty property, int seatNumber, string invitationToken)
	{
	}

	public override void ResponseJoinFriendRoom(string id, HeoGameProperty property)
	{
	}

	public override void RequestJoinFriendRoom(string id, Action<string> callback)
	{
	}

	public override bool CheckInvitation()
	{
		return false;
	}

	public override void ClearPlayerInfoOnPlatform()
	{
	}

	public override void SetPlayerInfoOnPlatform(string key, string value)
	{
	}
}
