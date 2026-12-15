using UnityEngine;

public class ScrambleVarController : ScrambleGameController
{
	private float scoreCountDown = 7f;

	private GameObject cube;

	protected override void Start()
	{
		base.Start();
		cube = GameObject.Find("GoldBlock");
	}

	protected new void FixedUpdate()
	{
		if (turnInPoint1.cubes.Count != 0)
		{
			scoreCountDown -= Time.deltaTime;
			if (scoreCountDown < 0f)
			{
				TeamScore(1);
			}
		}
		else if (turnInPoint2.cubes.Count != 0)
		{
			scoreCountDown -= Time.deltaTime;
			if (scoreCountDown < 0f)
			{
				TeamScore(2);
			}
		}
		else
		{
			scoreCountDown = 7f;
		}
	}

	private void TeamScore(int index)
	{
		if (!isScoreAdded)
		{
			isScoreAdded = true;
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(index, 1);
			AddJob(1f, delegate
			{
				cube.transform.position = cube.GetComponent<ShoppingBag>().respawnPosition;
				cube.transform.rotation = cube.GetComponent<ShoppingBag>().respawnRotation;
			});
			AddJob(2f, delegate
			{
				isScoreAdded = false;
			});
			if ((float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= 3f)
			{
				TeamWin(1);
			}
			else if ((float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= 3f)
			{
				TeamWin(2);
			}
		}
	}
}
