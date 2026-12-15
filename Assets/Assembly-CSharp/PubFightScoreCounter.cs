using Character;
using UnityEngine;

public class PubFightScoreCounter : MonoBehaviour, CharacterListManager.ICharacterAliveCallbacks
{
	public int AddScore = 1;

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterAliveCallback(this);
	}

	private void OnDestroy()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveCharacterAliveCallback(this);
	}

	public void OnCharacterDead(MainController mainController)
	{
		if (mainController.teamIndex == 1)
		{
			ProtoGameController.singleton.AddScoreToTeam(2, AddScore);
		}
		if (mainController.teamIndex == 2)
		{
			ProtoGameController.singleton.AddScoreToTeam(1, AddScore);
		}
	}

	public void OnCharacterRevive(MainController mainController)
	{
	}
}
