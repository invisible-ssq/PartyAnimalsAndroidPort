using System.Collections.Generic;
using UnityEngine.Analytics;

public class AnalyticsUtility
{
	public static void Custom(string eventName, IDictionary<string, object> eventData = null)
	{
		AnalyticsEvent.Custom(eventName, eventData);
	}

	public static void CustomEvent(string eventName, Dictionary<string, object> eventData)
	{
		Analytics.CustomEvent(eventName, eventData);
	}

	public static void CustomEvent(string eventName)
	{
		Analytics.CustomEvent(eventName);
	}
}
