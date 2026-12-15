using Character;

public class LobbyCharacterInfo
{
	public MainController mainController;

	public int currentIndex;

	public override string ToString()
	{
		return $"MainController:{mainController}, currentIndex:{currentIndex}";
	}
}
