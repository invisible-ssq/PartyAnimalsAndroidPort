using System;
using Newtonsoft.Json;

namespace Network.Account;

public class FriendInfo
{
	public enum Type
	{
		Normal,
		Steam
	}

	public string id;

	public string steamId = "";

	public string specialId = string.Empty;

	public string displayName;

	public string steamName;

	public DateTime requestDate = default(DateTime);

	public AccountInfo.State state = AccountInfo.State.Offline;

	public string roomId = "";

	public Type type = Type.Normal;

	public string avatar;

	public string userName
	{
		get
		{
			if (string.IsNullOrEmpty(displayName))
			{
				return steamName;
			}
			return displayName;
		}
	}

	public bool isOnline => state == AccountInfo.State.Idle || state == AccountInfo.State.InRoom || state == AccountInfo.State.SteamOnline;

	public bool isPartyAnimalsOnline => state == AccountInfo.State.Idle || state == AccountInfo.State.InRoom;

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
