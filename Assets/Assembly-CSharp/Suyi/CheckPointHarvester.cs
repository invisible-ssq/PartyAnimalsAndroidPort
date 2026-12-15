using Character;
using UnityEngine;

namespace Suyi;

public class CheckPointHarvester : MonoBehaviour
{
	public int ScoreOnDeath = 0;

	private void OnTriggerEnter(Collider collider)
	{
		if (collider.transform.name.ToLower().Contains("green"))
		{
			SingletonMonoBehaviour<CheckPointManager>.singleton.OnCharacterDead(collider.transform.GetComponentInParent<MainController>());
		}
	}
}
