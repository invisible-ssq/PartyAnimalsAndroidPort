using Character;

public class KillNumberDataForSort
{
	public MainController mainController;

	public int currentIndex;

	public int gamerInfoIndex;

	public override string ToString()
	{
		return $"mainController:{mainController}, currentIndex:{currentIndex}, gamerInfoIndex:{gamerInfoIndex}";
	}
}
