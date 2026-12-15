using Character;

public class CharacterScoreDataForSort
{
	public MainController mainController;

	public int currentIndex;

	public int gamerInfoIndex;

	public override string ToString()
	{
		return $"mainController:{mainController}, currentIndex:{currentIndex}, gamerInfoIndex:{gamerInfoIndex}";
	}
}
