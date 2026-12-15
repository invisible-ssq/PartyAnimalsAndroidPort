using Character;

namespace RecreateMLAgents;

public class CharacterDeadUtil : MainController.ICharacterHealthCallbacks
{
	public delegate void OnCharacterDeadDelegate(MainController mainController);

	public OnCharacterDeadDelegate onCharacterDeadDelegate { get; set; }

	public MainController selfMainController { get; set; }

	public void AddCallback()
	{
		selfMainController.AddPlayerCallbacks(this);
	}

	public void RemoveCallback()
	{
		if (selfMainController != null)
		{
			selfMainController.RemovePlayerCallback(this);
		}
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerDead(MainController mainController)
	{
		onCharacterDeadDelegate?.Invoke(mainController);
	}

	void MainController.ICharacterHealthCallbacks.OnPlayerRevived(MainController mainController)
	{
	}
}
