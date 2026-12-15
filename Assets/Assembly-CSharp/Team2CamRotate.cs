using System.Collections.Generic;
using Character;
using UnityEngine;

public class Team2CamRotate : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		MainController component = other.transform.parent.GetComponent<MainController>();
		List<MainController> allControlledCharacters = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters;
		for (int i = 0; i < allControlledCharacters.Count; i++)
		{
			MainController mainController = allControlledCharacters[i];
			if (component == mainController)
			{
				Camera.main.transform.parent.rotation = Quaternion.Euler(0f, 90f, 0f);
			}
		}
	}
}
