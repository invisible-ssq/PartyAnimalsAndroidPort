using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnalyticsHelper
{
	private static readonly Dictionary<string, int> Counter = new Dictionary<string, int>();

	private static readonly int ReportThreshold = 1;

	private static readonly string WeaponGrabbedEventName = "WeapsonGrabbed";

	private static readonly string KilledByEventName = "KilledBy";

	private static readonly Dictionary<string, object> WeaponGrabbedEventData = new Dictionary<string, object>();

	private static readonly Dictionary<string, object> KilledByEventData = new Dictionary<string, object>();

	public static void WeaponIsGrabbed(string weaponName)
	{
		if (!Debug.isDebugBuild)
		{
			return;
		}
		if (Counter.ContainsKey(weaponName))
		{
			Counter[weaponName] += 1;
			if (Counter[weaponName] == ReportThreshold)
			{
				WeaponGrabbedEventData.Clear();
				WeaponGrabbedEventData.Add("weapon", weaponName);
				AnalyticsUtility.Custom(WeaponGrabbedEventName, WeaponGrabbedEventData);
				Counter[weaponName] = 0;
			}
		}
		else
		{
			Counter.Add(weaponName, 1);
		}
	}

	public static void OnKilled(CharacterStates.KilledBy killedBy)
	{
		if (Debug.isDebugBuild)
		{
			KilledByEventData.Clear();
			KilledByEventData.Add("killed_by", killedBy.ToString("G"));
			KilledByEventData.Add("scene", SceneManager.GetActiveScene().name);
			AnalyticsUtility.Custom(KilledByEventName, KilledByEventData);
		}
	}
}
