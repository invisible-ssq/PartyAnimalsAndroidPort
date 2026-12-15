using System.Text;

public class ScoreData
{
	public int teamIndex;

	public int score;

	public int currentIndex;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[teamIndex:{0}", teamIndex);
		stringBuilder.AppendFormat(", score:{0}", score);
		stringBuilder.AppendFormat(", currentIndex:{0}.]", currentIndex);
		return stringBuilder.ToString();
	}
}
