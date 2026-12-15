using System;
using System.Timers;
using Recreate.Scripts.Network;

public class GetSteamSessionTicketTask : SteamScript.IGetAuthSessionTicketCallback
{
	private Action<string> m_Callback;

	private bool m_Processed = false;

	private Timer m_GetAuthSessionTicketTimer;

	public GetSteamSessionTicketTask(Action<string> callback)
	{
		m_Callback = callback;
		m_GetAuthSessionTicketTimer = new Timer();
		m_GetAuthSessionTicketTimer.Interval = 30000.0;
		m_GetAuthSessionTicketTimer.Elapsed += OnGetAuthSessionTicketTimerEnd;
		m_GetAuthSessionTicketTimer.AutoReset = false;
		AutoCreateSingleton<SteamScript>.singleton.AddGetAuthSessionTicketCallback(this);
	}

	~GetSteamSessionTicketTask()
	{
		AutoCreateSingleton<SteamScript>.singleton.RemoveGetAuthSessionTicketCallback(this);
	}

	public void OnGetAuthSessionTicket(string ticket)
	{
		m_GetAuthSessionTicketTimer.Stop();
		if (!m_Processed)
		{
			m_Processed = true;
			m_Callback?.Invoke(ticket);
		}
	}

	private void OnGetAuthSessionTicketTimerEnd(object resource, ElapsedEventArgs e)
	{
		m_Processed = true;
		m_Callback?.Invoke(null);
	}

	public void Start()
	{
		m_GetAuthSessionTicketTimer.Start();
		AutoCreateSingleton<SteamScript>.singleton.GetAuthSessionTicket();
	}
}
