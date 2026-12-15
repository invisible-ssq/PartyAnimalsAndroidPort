using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class NameTagController : SingletonMonoBehaviour<NameTagController>, CharacterListManager.ICharacterCallbacks, GameStateManager.IGamePhaseChangeCallBacks
{
	public List<MainController> charWithNameTag = new List<MainController>();

	public bool isWaitingForRespawn;

	public NameTagCountDown nameTagCountDown;

	private const float kRoundTime = 120f;

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddCharacterCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	public void OnCharacterAdded(MainController mainController)
	{
		mainController.SetDizzyRecoverSpeed(2f);
		StartCoroutine(SpawnNameTag(mainController));
	}

	public void OnCharacterRemoved(MainController mainController)
	{
	}

	private IEnumerator SpawnNameTag(MainController mainController)
	{
		yield return new WaitForSeconds(1f);
		GameObject tag = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("nametag", "NameTag", "NameTag", mainController.rigidbodyChestTransform);
		tag.transform.localPosition = new Vector3(0f, 0.3f, -0.2f);
		tag.transform.localEulerAngles = new Vector3(100f, 0f, 0f);
		tag.transform.SetParent(null);
		tag.GetComponent<FixedJoint>().connectedBody = mainController.chestRigidbody;
		NameTagBehaviour tagBehaviour = tag.GetComponent<NameTagBehaviour>();
		tagBehaviour.tagOwner = mainController;
		mainController.AddPlayerCallbacks(tagBehaviour);
		mainController.physicCharacterController.AllBodyParts.Add(tag);
		charWithNameTag.Add(mainController);
	}

	public void TimeUp()
	{
		isWaitingForRespawn = true;
		foreach (MainController allPlayers in SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList)
		{
			if (charWithNameTag.Contains(allPlayers))
			{
				ProtoGameController.singleton?.AddScoreToPlayer(allPlayers, 20);
			}
			else
			{
				allPlayers.InstantKill();
			}
		}
		SingletonMonoBehaviour<BaseGameController>.singleton?.AddJob(5f, delegate
		{
			Restart();
		});
	}

	public void Restart()
	{
		isWaitingForRespawn = false;
		nameTagCountDown.timeCount = 120f;
	}

	public void TagRipped(MainController ripper)
	{
		if (!isWaitingForRespawn)
		{
			ProtoGameController.singleton?.AddScoreToPlayer(ripper, 5);
			if (charWithNameTag.Count == 0)
			{
				nameTagCountDown.timeCount = -1f;
			}
		}
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing)
		{
			List<MainController> allPlayersList = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList;
			for (int i = 0; i < allPlayersList.Count; i++)
			{
				allPlayersList[i].teamIndex = i + 1;
				allPlayersList[i].ChangeSoloSkin(allPlayersList[i].GetSkinName(), i);
			}
			nameTagCountDown.gameObject.SetActive(value: true);
			nameTagCountDown.timeCount = 120f;
		}
	}
}
