using System.Collections.Generic;

public class ScoreDataComparer : IComparer<ScoreData>
{
	int IComparer<ScoreData>.Compare(ScoreData x, ScoreData y)
	{
		int num = -1 * x.score.CompareTo(y.score);
		if (num == 0)
		{
			return x.currentIndex.CompareTo(y.currentIndex);
		}
		return num;
	}
}
