using System;

namespace Network;

public class ServerCreatePlayerSessionRequest
{
	public string accountId;

	public int joystickId;

	public Action<string> callback;

	public bool isDone;

	public ServerCreatePlayerSessionRequest(string accountId, int joystickId, Action<string> callback)
	{
		this.accountId = accountId;
		this.joystickId = joystickId;
		this.callback = callback;
		isDone = false;
	}

	public ServerCreatePlayerSessionRequest(string accountId, Action<string> callback)
	{
		this.accountId = accountId;
		this.callback = callback;
		joystickId = 0;
		isDone = false;
	}
}
