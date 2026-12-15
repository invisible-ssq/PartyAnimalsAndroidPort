using System;
using System.Collections.Generic;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent;

internal class LocationManager
{
	public static List<StaticGameInfo.Region> GetRegionListByDistance(StaticGameInfo.Region startRegion, List<KeyValuePair<StaticGameInfo.Region, Tuple<float, float>>> regionPositions)
	{
		List<KeyValuePair<StaticGameInfo.Region, double>> list = new List<KeyValuePair<StaticGameInfo.Region, double>>();
		Tuple<float, float> value = regionPositions.Find((KeyValuePair<StaticGameInfo.Region, Tuple<float, float>> item) => item.Key == startRegion).Value;
		foreach (KeyValuePair<StaticGameInfo.Region, Tuple<float, float>> regionPosition in regionPositions)
		{
			if (regionPosition.Key != startRegion)
			{
				list.Add(new KeyValuePair<StaticGameInfo.Region, double>(regionPosition.Key, CalculateDistance(value, regionPosition.Value)));
			}
		}
		list.Sort((KeyValuePair<StaticGameInfo.Region, double> a, KeyValuePair<StaticGameInfo.Region, double> b) => (int)(a.Value - b.Value));
		List<StaticGameInfo.Region> list2 = new List<StaticGameInfo.Region>();
		foreach (KeyValuePair<StaticGameInfo.Region, double> item in list)
		{
			list2.Add(item.Key);
		}
		return list2;
	}

	public static double CalculateDistance(Tuple<float, float> start, Tuple<float, float> end, char unit = 'K')
	{
		double num = Math.PI * (double)start.Item1 / 180.0;
		double num2 = Math.PI * (double)end.Item1 / 180.0;
		double num3 = start.Item2 - end.Item2;
		double d = Math.PI * num3 / 180.0;
		double d2 = Math.Sin(num) * Math.Sin(num2) + Math.Cos(num) * Math.Cos(num2) * Math.Cos(d);
		d2 = Math.Acos(d2);
		d2 = d2 * 180.0 / Math.PI;
		d2 = d2 * 60.0 * 1.1515;
		return unit switch
		{
			'K' => d2 * 1.609344, 
			'N' => d2 * 0.8684, 
			'M' => d2, 
			_ => d2, 
		};
	}
}
