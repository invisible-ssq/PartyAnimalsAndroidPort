using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Suyi;

public class CheckPointManager : SingletonMonoBehaviour<CheckPointManager>
{
	public float RespawnTime = 2f;

	private Dictionary<MainController, Transform> RespawnDict = new Dictionary<MainController, Transform>();

	private List<MainController> RespawningCharacters = new List<MainController>();

	public void OnCharacterDead(MainController mainController)
	{
		if (!RespawnDict.ContainsKey(mainController))
		{
			RespawnDict[mainController] = base.transform.GetChild(0);
		}
		if (!RespawningCharacters.Contains(mainController))
		{
			RespawningCharacters.Add(mainController);
			StartCoroutine(comeBackToLife(RespawnTime, mainController));
		}
	}

	private IEnumerator comeBackToLife(float time, MainController mainController)
	{
		yield return new WaitForSeconds(time);
		RespawningCharacters.Remove(mainController);
		mainController.ComeBackToLife();
		mainController.ResetPosition(RespawnDict[mainController].position);
	}

	public void OnRegisterCheckPoint(MainController mainController, Transform spawnPoint)
	{
		RespawnDict[mainController] = spawnPoint;
	}
}
