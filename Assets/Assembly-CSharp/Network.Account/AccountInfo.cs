using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Recreate.Scripts.Network.Account;
using UnityEngine;

namespace Network.Account;

public class AccountInfo
{
	public interface IInfoChangedCallbacks
	{
		void OnDisplayNameChanged(string oriName, string newName);
	}

	public enum State
	{
		Offline,
		SteamOnline,
		Idle,
		InRoom,
		Unknown
	}

	public enum Role
	{
		Consumer,
		Tester,
		Developer
	}

	public enum AddictionPreventCode
	{
		NIGHT_PREVENT,
		PRE_PREVENT,
		PREVENT,
		PERMIT
	}

	private HashSet<IInfoChangedCallbacks> m_InfoChangedCallbackses = new HashSet<IInfoChangedCallbacks>();

	private static AccountInfo s_accountInfo;

	public string id;

	public string userName;

	private string m_DisplayName;

	public string steamName;

	public State state = State.Idle;

	public string roomId = "";

	public Role role = Role.Consumer;

	public string matchingQueueName;

	public string roomQueueName;

	public string matchmakingConfigurationName;

	public string specialId = "";

	public List<string> destinationIds;

	[JsonIgnore]
	public List<Destination> destinations = new List<Destination>();

	public bool isOnline = false;

	public bool isNewPlayer = false;

	private bool m_IsDisplayNameChanged = false;

	public string idCardNumber = "";

	public bool isHoliday = false;

	public long gameTimeByDay = 0L;

	public DateTime serverTime = DateTime.Now;

	public AddictionPreventCode addictionPreventCode = AddictionPreventCode.PERMIT;

	public bool isAdult = false;

	public static AccountInfo fakeAccount
	{
		get
		{
			if (s_accountInfo == null)
			{
				DateTime dateTimeUtcNow = HelperUtil.dateTimeUtcNow;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("fake_{0:d4}-{1:d2}:{2:d2}:{3:d2}:{4:d2}:{5:d2}:{6:d3}", dateTimeUtcNow.Year, dateTimeUtcNow.Month, dateTimeUtcNow.Day, dateTimeUtcNow.Hour, dateTimeUtcNow.Minute, dateTimeUtcNow.Second, dateTimeUtcNow.Millisecond);
				string text = stringBuilder.ToString();
				s_accountInfo = new AccountInfo
				{
					id = text,
					userName = text,
					displayName = Environment.MachineName
				};
			}
			return s_accountInfo;
		}
	}

	public string displayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (!(m_DisplayName != value))
			{
				return;
			}
			string oriName = m_DisplayName;
			m_DisplayName = value;
			foreach (IInfoChangedCallbacks infoChangedCallbackse in m_InfoChangedCallbackses)
			{
				infoChangedCallbackse.OnDisplayNameChanged(oriName, m_DisplayName);
			}
		}
	}

	public bool isDisplayNameChanged
	{
		get
		{
			return m_IsDisplayNameChanged;
		}
		set
		{
			if (m_IsDisplayNameChanged != value)
			{
				m_IsDisplayNameChanged = value;
				Debug.Log($"[AccountInfo] isDisplayNameChanged:{m_IsDisplayNameChanged}");
			}
		}
	}

	public void AddInfoChangedCallback(IInfoChangedCallbacks callbacks)
	{
		m_InfoChangedCallbackses.Add(callbacks);
	}

	public void RemoveInfoChangedCallback(IInfoChangedCallbacks callbacks)
	{
		m_InfoChangedCallbackses.Remove(callbacks);
	}

	public static State ConvertStringToState(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return State.SteamOnline;
		}
		return (State)Enum.Parse(typeof(State), s);
	}

	public static Role StringToRoleEnum(string s)
	{
		switch (s)
		{
		case "Consumer":
			return Role.Consumer;
		case "Tester":
			return Role.Tester;
		case "Developer":
			return Role.Developer;
		default:
			Debug.LogErrorFormat("AccountInfo.StringToRoleEnum: bad role string = {0}", s);
			return Role.Tester;
		}
	}

	public static string RegionToString(StaticGameInfo.Region region)
	{
		switch (region)
		{
		case StaticGameInfo.Region.Cn:
			return "cn";
		case StaticGameInfo.Region.Na:
			return "na";
		case StaticGameInfo.Region.Sa:
			return "sa";
		case StaticGameInfo.Region.As:
			return "as";
		case StaticGameInfo.Region.Eu:
			return "eu";
		default:
			Debug.LogErrorFormat("AccountInfo.RegionToString: bad region = {0}", region);
			return "unknown";
		}
	}

	public void FillDestinations(List<string> data)
	{
		destinations.Clear();
		foreach (string datum in data)
		{
			destinations.Add(new Destination(datum));
		}
		destinations.Sort(new DestinationAscByPingComparer());
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
