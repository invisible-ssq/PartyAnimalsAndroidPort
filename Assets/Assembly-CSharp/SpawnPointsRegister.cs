using UnityEngine;

public class SpawnPointsRegister : MonoBehaviour
{
	public Transform soloModeRoot;

	public Transform teamModeRoot;

	public float spawnHeight = 10f;

	private void Start()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.characterSpawnHeight = spawnHeight;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			Object.FindObjectOfType<LocalTest>().spawnPoint = soloModeRoot.GetChild(0).gameObject;
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<BaseGameController>.singleton == null)
		{
			return;
		}
		if (soloModeRoot != null)
		{
			for (int i = 0; i < 8; i++)
			{
				Transform child = soloModeRoot.GetChild(i);
				SingletonMonoBehaviour<BaseGameController>.singleton.soloModeSpawnPoints[i] = child.gameObject;
				Debug.LogFormat("[SpawnPointsRegister] solo, index:{0}, pos:{1}", i, child.position);
			}
		}
		BaseSceneLoader baseSceneLoader = Object.FindObjectOfType<BaseSceneLoader>();
		if (baseSceneLoader == null)
		{
			Object.Destroy(this);
			return;
		}
		if (teamModeRoot != null)
		{
			baseSceneLoader.CollectTeamSpawnPoint(teamModeRoot, "Team1");
			baseSceneLoader.CollectTeamSpawnPoint(teamModeRoot, "Team2");
		}
		baseSceneLoader.ShuffleSpawnPoints();
		Object.Destroy(this);
	}
}
