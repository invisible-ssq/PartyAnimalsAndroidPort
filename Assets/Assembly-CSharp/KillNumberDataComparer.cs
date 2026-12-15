using System.Collections.Generic;

public class KillNumberDataComparer : IComparer<KillNumberDataForSort>
{
	int IComparer<KillNumberDataForSort>.Compare(KillNumberDataForSort x, KillNumberDataForSort y)
	{
		int num = 0;
		if (x.mainController != null)
		{
			num = x.mainController.killNumber;
		}
		int value = 0;
		if (y.mainController != null)
		{
			value = y.mainController.killNumber;
		}
		int num2 = -1 * num.CompareTo(value);
		if (num2 == 0)
		{
			return x.currentIndex.CompareTo(y.currentIndex);
		}
		return num2;
	}
}
