using UnityEngine;

public class SaveCountDownTimeToPlatform : MonoBehaviour
{
	private PlatformBreak[] _platformBreaks;

	public float countDownTime = 130f;

	public float countDownInterval = 13f;

	private void Start()
	{
		_platformBreaks = Object.FindObjectsOfType<PlatformBreak>();
		QuickSort(_platformBreaks, 0, _platformBreaks.Length - 1);
		FillUpCountDownNum();
	}

	private void QuickSort(PlatformBreak[] array, int start, int end)
	{
		if (start >= end)
		{
			return;
		}
		PlatformBreak platformBreak = array[start];
		int i = start;
		int num = end;
		while (i < num)
		{
			while (i < num && array[num].countDown <= platformBreak.countDown)
			{
				num--;
			}
			array[i] = array[num];
			for (; i < num && array[i].countDown >= platformBreak.countDown; i++)
			{
			}
			array[num] = array[i];
		}
		array[i] = platformBreak;
		QuickSort(array, start, i - 1);
		QuickSort(array, i + 1, end);
	}

	private void FillUpCountDownNum()
	{
		for (int i = 0; i < _platformBreaks.Length; i++)
		{
			if (i == 0)
			{
				_platformBreaks[i].countDown = countDownTime;
			}
			else
			{
				_platformBreaks[i].countDown = countDownTime - countDownInterval * (float)i;
			}
		}
	}
}
