using UnityEngine;

public class KillAliens : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (other != null && other.name.StartsWith("OrangeLaser"))
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 5);
				other.transform.position = new Vector3(50f, 50f, 50f);
				base.gameObject.SetActive(value: false);
				SingletonMonoBehaviour<AlienBogie>.singleton.OnAlienKilled();
			}
			if (other != null && other.name.StartsWith("BlueLaser"))
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 5);
				other.transform.position = new Vector3(50f, 50f, 50f);
				base.gameObject.SetActive(value: false);
				SingletonMonoBehaviour<AlienBogie>.singleton.OnAlienKilled();
			}
		}
	}
}
