using UnityEngine;

namespace SystemConfig;

public class PlayerConfig : AutoCreateSingleton<PlayerConfig>
{
	public const string kPlayerSection = "Player";

	private const string kLaunchNumber = "LaunchNumber";

	private const string kLaunchTime = "LaunchTime";

	public const string kHasShowed = "HasShowed";

	private int m_LaunchNumber = 0;

	private int m_LaunchTime = 0;

	private bool m_HasShowed = false;

	public int launchNumber
	{
		get
		{
			return m_LaunchNumber;
		}
		set
		{
			if (m_LaunchNumber != value)
			{
				m_LaunchNumber = value;
			}
		}
	}

	public int launchTime
	{
		get
		{
			return m_LaunchTime;
		}
		set
		{
			if (m_LaunchTime != value)
			{
				m_LaunchTime = value;
			}
		}
	}

	public bool hasShowed
	{
		get
		{
			return m_HasShowed;
		}
		set
		{
			if (m_HasShowed != value)
			{
				m_HasShowed = value;
			}
		}
	}

	public void Init()
	{
		launchNumber = SystemConfig.GetInt("Player", "LaunchNumber", 0);
		launchTime = SystemConfig.GetInt("Player", "LaunchTime", 0);
		hasShowed = SystemConfig.GetBoolean("Player", "HasShowed", defaultValue: false);
		launchNumber++;
	}

	public void UpdateValue()
	{
		launchTime += Mathf.RoundToInt(Time.realtimeSinceStartup / 60f);
		SystemConfig.SetInt("Player", "LaunchNumber", launchNumber);
		SystemConfig.SetInt("Player", "LaunchTime", launchTime);
	}
}
