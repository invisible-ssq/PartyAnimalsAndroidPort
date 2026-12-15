using System.Collections.Generic;

public class CharacterScoreDataComparer : IComparer<CharacterScoreDataForSort>
{
	int IComparer<CharacterScoreDataForSort>.Compare(CharacterScoreDataForSort x, CharacterScoreDataForSort y)
	{
		int num = 0;
		if (x.mainController != null)
		{
			num = x.mainController.score;
		}
		int value = 0;
		if (y.mainController != null)
		{
			value = y.mainController.score;
		}
		int num2 = -1 * num.CompareTo(value);
		if (num2 == 0)
		{
			return x.currentIndex.CompareTo(y.currentIndex);
		}
		return num2;
	}
}
