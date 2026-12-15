using System.Collections.Generic;
using UnityEngine;

public class WeaponPenetrationDetectorUpdater : MonoBehaviour
{
	private int fixedUpdateCount = 0;

	private int detectorIndex = 0;

	private Dictionary<WeaponPenetrationDetector, int> detectorToIndexDic = new Dictionary<WeaponPenetrationDetector, int>();

	private void FixedUpdate()
	{
		fixedUpdateCount++;
		if (fixedUpdateCount > 99)
		{
			fixedUpdateCount = 0;
		}
		foreach (KeyValuePair<WeaponPenetrationDetector, int> item in detectorToIndexDic)
		{
			if (item.Value == fixedUpdateCount)
			{
				item.Key.CustomUpdate();
			}
		}
	}

	private void OnDestroy()
	{
		WeaponPenetrationDetectorManager.RemoveWeaponPenetrationDetectorUpdater();
	}

	public void AddDetectorToList(WeaponPenetrationDetector detector)
	{
		detectorToIndexDic.Add(detector, detectorIndex);
		detectorIndex++;
		if (detectorIndex > 99)
		{
			detectorIndex = 0;
		}
	}

	public void RemoveDetectorFromList(WeaponPenetrationDetector detector)
	{
		if (detectorToIndexDic.ContainsKey(detector))
		{
			detectorToIndexDic.Remove(detector);
		}
	}
}
